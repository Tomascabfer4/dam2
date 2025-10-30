package PORT1BIII_C_Tomas_Cabello;

// Importaremos varias clases para controlar datagramas a partir de la red,
// poder manejar texto que introduce el usuario
// manejo de excepcion de entrada/salida y
// obtención de la ip del equipo
import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;

public class PORT1BIII_C_Tomas_Cabello {
    // Establecemos una constante para el tamaño maximo maximo del datagrama de envio.
    private final static int MAX_BYTES = 1400;
    // Establecemos que la codificacion de el cliente sea (UTF-8)
    private final static String COD_TEXTO = "UTF-8";

    public static void main(String[] args) {
        // Para establecer la conexión con el servidor se le pasará como argumentos al programa
        // la ip de la maquina servidor y el host de la misma, sino se introduce indicara un mensaje y finaliza el programa
        if (args.length < 2) {
            System.err.println("ERROR, indicar: host_servidor puerto");
            System.exit(1);
        }
        
        // Le asignamos a la variable la ip del servidor
        String nomHost = args[0];
        // Le asignamos a la variable el puerto del servidor
        int numPuerto = Integer.parseInt(args[1]);

        // Utilizamos un try with resources con los siguientes parametros:
        // DatagramSocket para crear un conector UDP para enviar y recibir paquete por un puerto
        // InputStreamReader para leer datos por teclado, en este caso en codificacion UTF-8
        // BufferedReader para el almacenar el stream de datos por teclado.
        try (DatagramSocket clientSocket = new DatagramSocket();
             BufferedReader brStdIn = new BufferedReader(new InputStreamReader(System.in, COD_TEXTO))) {
            
            // Asignamos la ip del servidor a la variable IPServidor
            InetAddress IPServidor = InetAddress.getByName(nomHost);

            // Establecemos el nombre de el cliente
            // Utilizamos el metodo enviarMensaje para enviarle el nombre al servidor
            String nombre = "Cliente";
            enviarMensaje(nombre, IPServidor, numPuerto, clientSocket);

            // Guardamos en una variable un array de bytes con los datos del servidor con un tamaño maximo de 1400
            byte[] datosRecibidos = new byte[MAX_BYTES];
            // Creamos un datagrama para los datos recibidos del servidor con el array anterior y con el tamaño del mismo
            DatagramPacket paqueteRecibido = new DatagramPacket(datosRecibidos, datosRecibidos.length);
            // Este metodo de la clase DatagramSocket detiene el programa hasta que recibe un datagrama del servidor
            // recibe la variable la variable anteriormente declarada.
            clientSocket.receive(paqueteRecibido);

            // Obtenemos los bytes de la respuesta del servidor con .getData, se empieza a leer el array desde el indice 0,
            // Obtenemos tambien el tamaño de bytes del datagrama del servidor e indicamos la codifcación.
            String respuesta = new String(paqueteRecibido.getData(), 0, paqueteRecibido.getLength(), COD_TEXTO);
            // Primer mensaje para cuando recibamos la respuesta del servidor
            System.out.println("Recibida respuesta de Servidor, inicia conversación.");
            // Para escribir el mensaje enviado del servidor por pantalla
            System.out.printf("Servidor: %s\n", respuesta);

            // Variable para leer el mensaje que introduce el usuario
            String mensajeLeido;
            // Se muestra el prompt del cliente por pantalla
            System.out.print("Cliente> ");
            // Entramos en un bucle comprobando que el mensaje de el usuario no sea nulo y no es solo un .
            // Si el usuario introduce un . finaliza el programa.
            while ((mensajeLeido = brStdIn.readLine()) != null && !mensajeLeido.equals(".")) {
                // Se comprueba que el mensaje de el usuario no este vacio, si no termina la conversacion
                if (!mensajeLeido.isEmpty()) {
                    // Llamamos al metodo que envia el mensaje y le pasamos el mensaje, la ip del servidor,
                    // el puerto del servidor y el conector UDP para enviar paquetes
                    enviarMensaje(mensajeLeido, IPServidor, numPuerto, clientSocket);

                    // Se pausa el programa hasta recibir un datagrama del servidor
                    clientSocket.receive(paqueteRecibido);
                    // Obtenemos los bytes de la respuesta del servidor con .getData, se empieza a leer el array desde el indice 0,
                    // Obtenemos tambien el tamaño de bytes del datagrama del servidor e indicamos la codifcación.
                    respuesta = new String(paqueteRecibido.getData(), 0, paqueteRecibido.getLength(), COD_TEXTO);
                    // Escribimos el mensaje del servidor indicando que proviene del mismo
                    System.out.printf("Servidor: %s\n", respuesta);
                }
                // Volvemos a escribir el prompt del cliente para que despues el usuario escriba un mensaje
                System.out.print("Cliente> ");
            }
            
            // Mensaje por pantalla indicando el cierre del programa.
            System.out.println("(Terminada la conversación con Servidor)");

        // Recogemos cualquier excepcion de entrada salida (tambien recogerá la que propaga el metodo)
        } catch (IOException ex) {
            ex.printStackTrace();
        }
    }
    
    // Propagamos la excepcion de tipo IOException para mas tarde controlarla en el main en un unico catch
    private static void enviarMensaje(String mensaje, InetAddress IPServidor, int numPuerto, DatagramSocket clientSocket) throws IOException {
        // Convertimos el mensaje del usuario en un array de bytes para el envio al servidor
        byte[] b = mensaje.getBytes(COD_TEXTO);
        // Creamos un datagrama con el array de bytes, el tamaño, la ip del servidor y el puerto del mismo
        DatagramPacket paqueteEnviado = new DatagramPacket(b, b.length, IPServidor, numPuerto);
        // Utilizamos el metodo send de datagramSocket para enviar el datagrama al servidor.
        clientSocket.send(paqueteEnviado);
    }
}