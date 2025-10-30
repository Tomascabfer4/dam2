package servidorcharudpseguro;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.security.KeyFactory;
import java.security.PrivateKey;
import java.security.spec.PKCS8EncodedKeySpec;
import java.util.Base64;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import javax.crypto.Cipher;
import javax.crypto.SecretKey;
import javax.crypto.spec.SecretKeySpec;

public class ServidorCharUDPSeguro {

    private final static int MAX_BYTES = 2048;
    private final static int PORT = 8400;
    private static SecretKey sessionKey;
    private static boolean secureMode = false;
    // Nombre que se usará en el handshake seguro o normal
    private final static String SERVER_NAME = "ServidorEncriptado";

    public static void main(String[] args) throws Exception {
        System.out.println("Escuchando por el puerto: " + PORT + ". Esperando solicitudes para hablar.");

        // Cargar la clave privada RSA (formato PKCS#8 DER)
        PrivateKey privateKey = loadPrivateKey("claveprivada.pkcs8");

        // Preparar consola para leer mensajes del servidor
        BufferedReader brStdIn = new BufferedReader(new InputStreamReader(System.in, "UTF-8"));

        while (true) {
            try (DatagramSocket serverSocket = new DatagramSocket(PORT)) {
                byte[] buffer = new byte[MAX_BYTES];
                DatagramPacket packet = new DatagramPacket(buffer, buffer.length);

                // Esperar el primer mensaje del cliente (handshake)
                serverSocket.receive(packet);
                InetAddress clientAddress = packet.getAddress();
                int clientPort = packet.getPort();

                String handshake = new String(packet.getData(), 0, packet.getLength(), "UTF-8");
                System.out.println("Mensaje recibido: " + handshake);
                Pattern patSaludo = Pattern.compile("@hola#(.+)#([01])@");
                Matcher m = patSaludo.matcher(handshake);

                if (m.find()) {
                    String suNombre = m.group(1);
                    String seguro = m.group(2);
                    // Si el handshake indica [1], activamos modo seguro
                    if (seguro.equals("1")) {
                        secureMode = true;
                        System.out.printf("Recibida solicitud de %s para chat seguro.\n", suNombre);

                        // Leer la "clave pública" en formato DER (clave pública del servidor)
                        byte[] certData = Files.readAllBytes(Paths.get("clavepublica.der"));
                        System.out.println("Tamaño del certificado a enviar: " + certData.length + " bytes");

                        // Convertir los bytes de la clave pública a Base64
                        String publicKeyBase64 = Base64.getEncoder().encodeToString(certData);
                        // Construir el handshake seguro
                        String secureHandshakeResponse = "@hola#" + SERVER_NAME + "#RSA#" + publicKeyBase64 + "@";
                        byte[] secureResponseBytes = secureHandshakeResponse.getBytes("UTF-8");
                        DatagramPacket secureResponsePacket = new DatagramPacket(secureResponseBytes, secureResponseBytes.length, clientAddress, clientPort);
                        serverSocket.send(secureResponsePacket);
                        System.out.printf("::Enviada respuesta a presentación de cliente: %s\n", secureHandshakeResponse);

                        // Recibir la clave de sesión 3DES cifrada
                        serverSocket.receive(packet);
                        int keyLen = packet.getLength();
                        byte[] encryptedSessionKey = new byte[keyLen];
                        System.arraycopy(packet.getData(), 0, encryptedSessionKey, 0, keyLen);

                        System.out.println("::Recibida de cliente especificación de cifrado de sesión: @sesion#DESede#" + encryptedSessionKey + "@");
                        sessionKey = decryptSessionKey(encryptedSessionKey, privateKey);

                    } else {
                        // Si el handshake no indica modo seguro, se envía handshake normal
                        String normalHandshakeResponse = "@hola#" + SERVER_NAME + "@";
                        byte[] normalResponseBytes = normalHandshakeResponse.getBytes("UTF-8");
                        DatagramPacket normalResponsePacket = new DatagramPacket(normalResponseBytes, normalResponseBytes.length, clientAddress, clientPort);
                        serverSocket.send(normalResponsePacket);
                        System.out.println("Enviado handshake normal: " + normalHandshakeResponse);
                    }

                    // Conectar el socket al cliente para enviar y recibir de la misma dirección
                    serverSocket.connect(clientAddress, clientPort);

                    // Bucle de conversación
                    boolean fin = false;
                    while (!fin) {
                        // 1) Recibir mensaje del cliente
                        serverSocket.receive(packet);
                        int msgLen = packet.getLength();
                        byte[] msgData = new byte[msgLen];
                        System.arraycopy(packet.getData(), 0, msgData, 0, msgLen);

                        String mensajeCliente;
                        if (secureMode) {
                            mensajeCliente = decrypt3DES(msgData, sessionKey);
                        } else {
                            mensajeCliente = new String(msgData, 0, msgLen, "UTF-8");
                        }
                        System.out.println("Cliente: " + mensajeCliente);

                        if (mensajeCliente.equals(".")) {
                            System.out.printf("(%s termina la conversación)", suNombre);
                            fin = true;
                        } else {
                            // 2) Pedir mensaje al servidor (por consola)
                            System.out.print("Servidor> ");
                            String respuesta = brStdIn.readLine();
                            if (respuesta == null) {
                                respuesta = "";
                            }

                            // 3) Cifrar la respuesta si estamos en modo seguro
                            byte[] respBytes;
                            if (secureMode) {
                                respBytes = encrypt3DES(respuesta.getBytes("UTF-8"), sessionKey);
                            } else {
                                respBytes = respuesta.getBytes("UTF-8");
                            }

                            // 4) Enviar la respuesta al cliente
                            DatagramPacket respPacket = new DatagramPacket(respBytes, respBytes.length, clientAddress, clientPort);
                            serverSocket.send(respPacket);

                            if (respuesta.equals(".")) {
                                System.out.println("(Terminada la conversación con " + suNombre + ")");
                                fin = true;
                            }
                        }
                    }

                    serverSocket.disconnect();
                }
            }
        }
    }
    // Método para cargar la clave privada RSA (PKCS#8 DER)

    private static PrivateKey loadPrivateKey(String filename) throws Exception {
        byte[] keyBytes = Files.readAllBytes(Paths.get(filename));
        PKCS8EncodedKeySpec spec = new PKCS8EncodedKeySpec(keyBytes);
        KeyFactory kf = KeyFactory.getInstance("RSA");
        return kf.generatePrivate(spec);
    }

    // Método para descifrar la clave de sesión 3DES con RSA
    private static SecretKey decryptSessionKey(byte[] encryptedData, PrivateKey key) throws Exception {
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(Cipher.DECRYPT_MODE, key);
        byte[] decryptedKey = cipher.doFinal(encryptedData);
        return new SecretKeySpec(decryptedKey, "DESede");
    }

    // Método para cifrar datos con 3DES (DESede/ECB/PKCS5Padding)
    private static byte[] encrypt3DES(byte[] data, SecretKey key) throws Exception {
        Cipher cipher = Cipher.getInstance("DESede/ECB/PKCS5Padding");
        cipher.init(Cipher.ENCRYPT_MODE, key);
        return cipher.doFinal(data);
    }

    // Método para descifrar datos con 3DES
    private static String decrypt3DES(byte[] encryptedData, SecretKey key) throws Exception {
        Cipher cipher = Cipher.getInstance("DESede/ECB/PKCS5Padding");
        cipher.init(Cipher.DECRYPT_MODE, key);
        byte[] decrypted = cipher.doFinal(encryptedData);
        return new String(decrypted, "UTF-8");
    }
}
