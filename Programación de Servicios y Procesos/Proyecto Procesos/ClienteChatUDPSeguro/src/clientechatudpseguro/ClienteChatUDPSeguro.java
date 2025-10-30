package clientechatudpseguro;

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;
import java.security.KeyFactory;
import java.security.PublicKey;
import java.security.SecureRandom;
import java.security.spec.X509EncodedKeySpec;
import javax.crypto.Cipher;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import java.util.Base64;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class ClienteChatUDPSeguro {

    private final static int MAX_BYTES = 2048;
    private static SecretKey sessionKey;
    private static boolean secureMode = false;
    private final static String COD_TEXTO = "UTF-8";
    private static String nombreServidor;

    public static void main(String[] args) throws Exception {
        if (args.length < 4) {
            System.err.println("ERROR, indicar: host_servidor puerto nombre seguridad(0/1)");
            System.exit(1);
        }
        String serverHost = args[0];
        int serverPort = Integer.parseInt(args[1]);
        String clientName = args[2];
        // El parámetro de seguridad se usa para forzar el modo seguro, pero la decisión se toma según el formato del handshake recibido.
        secureMode = args[3].equals("1");

        System.out.println("Cliente UDP seguro iniciado...");

        // Preparar consola para leer mensajes (UTF-8)
        BufferedReader brStdIn = new BufferedReader(new InputStreamReader(System.in, COD_TEXTO));

        try (DatagramSocket clientSocket = new DatagramSocket()) {
            InetAddress serverAddress = InetAddress.getByName(serverHost);

            // Enviar handshake al servidor (en modo seguro se espera la respuesta con el patrón seguro)
            String handshake = "@hola#" + clientName + "#" + (secureMode ? "1" : "0") + "@";
            byte[] handshakeData = handshake.getBytes(COD_TEXTO);
            DatagramPacket handshakePacket = new DatagramPacket(handshakeData, handshakeData.length, serverAddress, serverPort);
            clientSocket.send(handshakePacket);

            // Esperar respuesta del servidor (handshake)
            byte[] buffer = new byte[MAX_BYTES];
            DatagramPacket paqueteRecibido = new DatagramPacket(buffer, buffer.length);
            clientSocket.receive(paqueteRecibido);
            String respuesta = new String(paqueteRecibido.getData(), 0, paqueteRecibido.getLength(), COD_TEXTO);

            // Definir patrón para handshake seguro
            Pattern patSaludoSeguro = Pattern.compile("@hola#([^#]+)#RSA#([^@]+)@");
            Matcher mSeguro = patSaludoSeguro.matcher(respuesta);

            if (mSeguro.find()) {
                // Se cumple el patrón seguro
                nombreServidor= mSeguro.group(1);
                String clavePublicaBase64 = mSeguro.group(2);
                String respuestaASaltos = insertarSaltosDeLinea(respuesta, 123);
                String clavePublicaSaltos = insertarSaltosDeLinea(clavePublicaBase64, 120);
                System.out.println("::Recibida respuesta de servidor a presentación:");
                System.out.println(respuestaASaltos);
                System.out.println("::Algoritmo RSA, clave pública de servidor:");
                System.out.println(clavePublicaSaltos);
                secureMode = true;

                // Convertir la clave pública de Base64 a PublicKey
                byte[] publicKeyBytes = Base64.getDecoder().decode(clavePublicaBase64);
                PublicKey publicKey = loadPublicKey(publicKeyBytes);

                // Generar clave de sesión 3DES
                sessionKey = generateSessionKey();
                byte[] sessionKeyBytes = sessionKey.getEncoded();
                String keyBase64 = Base64.getEncoder().encodeToString(sessionKeyBytes);
                // Insertar salto de línea solo después de los primeros 8 caracteres
                String claveSesionSaltos = insertarSaltosDeLinea(keyBase64, 8);
                System.out.println("::Enviada especificación de cifrado de sesión, cifrada con algoritmo RSA y clave pública del servidor");
                System.out.println(clavePublicaSaltos + ":" + " @sesion#DESede#" + claveSesionSaltos + "@");
                System.out.println("::Cliente acepta cifrado con clave pública [OK: cifrado con clave pública]");

                // Cifrar la clave de sesión con RSA y enviarla
                byte[] encryptedSessionKey = encryptRSA(sessionKeyBytes, publicKey);
                DatagramPacket keyPacket = new DatagramPacket(encryptedSessionKey, encryptedSessionKey.length, serverAddress, serverPort);
                clientSocket.send(keyPacket);
            } else {
                // Si no se cumple el patrón seguro, se intenta con el formato normal
                Pattern patSaludoNormal = Pattern.compile("@hola#(.+)@");
                Matcher mNormal = patSaludoNormal.matcher(respuesta);
                if (mNormal.find()) {
                    nombreServidor = mNormal.group(1);
                    System.out.printf("::Recibida respuesta de servidor a presentación: @hola#%s@.\n", nombreServidor );
                    System.out.printf("Recibida respuesta de %s, inicia conversación.\n", nombreServidor );
                    secureMode = false;
                } else {
                    System.out.printf("Formato incorrecto en respuesta: %s.\n", respuesta);
                    return;
                }
            }

            // Conectar el socket para enviar y recibir de la misma dirección
            clientSocket.connect(serverAddress, serverPort);

            // Bucle de conversación
            boolean fin = false;
            while (!fin) {
                // Leer mensaje del usuario por consola
                System.out.print(clientName + "> ");
                String mensaje = brStdIn.readLine();
                if (mensaje == null) {
                    mensaje = "";
                }

                // Cifrar mensaje si se está en modo seguro
                byte[] msgBytes;
                if (secureMode) {
                    msgBytes = encrypt3DES(mensaje.getBytes(COD_TEXTO), sessionKey);
                } else {
                    msgBytes = mensaje.getBytes(COD_TEXTO);
                }

                // Enviar mensaje al servidor
                DatagramPacket messagePacket = new DatagramPacket(msgBytes, msgBytes.length, serverAddress, serverPort);
                clientSocket.send(messagePacket);

                if (mensaje.equals(".")) {
                    System.out.println("(Terminada la conversación con " + nombreServidor + ")");
                    fin = true;
                } else {
                    // Recibir respuesta del servidor
                    byte[] bufferResp = new byte[MAX_BYTES];
                    DatagramPacket respPacket = new DatagramPacket(bufferResp, bufferResp.length);
                    clientSocket.receive(respPacket);
                    int respLen = respPacket.getLength();
                    byte[] respData = new byte[respLen];
                    System.arraycopy(respPacket.getData(), 0, respData, 0, respLen);

                    String respuestaMsg;
                    if (secureMode) {
                        respuestaMsg = decrypt3DES(respData, sessionKey);
                    } else {
                        respuestaMsg = new String(respData, 0, respLen, COD_TEXTO);
                    }
                    System.out.println(nombreServidor + ":" + respuestaMsg);

                    if (respuestaMsg.equals(".")) {
                        System.out.println("(" + nombreServidor + " termina la conversación)");
                        fin = true;
                    }
                }
            }

            clientSocket.disconnect();
        }
    }

    // Carga la clave pública RSA en formato DER a partir de un arreglo de bytes
    private static PublicKey loadPublicKey(byte[] data) throws Exception {
        KeyFactory keyFactory = KeyFactory.getInstance("RSA");
        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(data);
        return keyFactory.generatePublic(keySpec);
    }

    // Genera una clave de sesión 3DES (168 bits = 24 bytes)
    private static SecretKey generateSessionKey() throws Exception {
        KeyGenerator keyGen = KeyGenerator.getInstance("DESede");
        keyGen.init(168, new SecureRandom());
        return keyGen.generateKey();
    }

    // Cifrar datos con RSA (máximo 117 bytes para RSA 1024 bits con PKCS1Padding)
    private static byte[] encryptRSA(byte[] data, PublicKey key) throws Exception {
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(Cipher.ENCRYPT_MODE, key);
        if (data.length > 117) {
            throw new IllegalArgumentException("ERROR: La clave de sesión excede el tamaño permitido por RSA (" + data.length + " bytes).");
        }
        return cipher.doFinal(data);
    }

    // Cifrar datos con 3DES (DESede/ECB/PKCS5Padding)
    private static byte[] encrypt3DES(byte[] data, SecretKey key) throws Exception {
        Cipher cipher = Cipher.getInstance("DESede/ECB/PKCS5Padding");
        cipher.init(Cipher.ENCRYPT_MODE, key);
        return cipher.doFinal(data);
    }

    // Descifrar datos con 3DES
    private static String decrypt3DES(byte[] encryptedData, SecretKey key) throws Exception {
        Cipher cipher = Cipher.getInstance("DESede/ECB/PKCS5Padding");
        cipher.init(Cipher.DECRYPT_MODE, key);
        byte[] decrypted = cipher.doFinal(encryptedData);
        return new String(decrypted, COD_TEXTO);
    }

    // Inserta un salto de línea después de los primeros n caracteres, dejando el resto sin partir
    public static String insertarSaltosDeLinea(String texto, int n) {
        if (texto.length() <= n) {
            return texto;
        }
        return texto.substring(0, n) + "\n" + texto.substring(n);
    }
}
