package PORT1BIII_S_Tomas_Cabello;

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

public class PORT1BIII_S_Tomas_Cabello {
     // Establecemos una constante para el tamaño maximo maximo del datagrama de envio.
    private final static int MAX_BYTES = 1400;
    // Establecemos que la codificacion de el cliente sea (UTF-8)
    private final static String COD_TEXTO = "UTF-8";

    public static void main(String[] args) {
        // Para que el cliente pued establecer conexion con el servidor el mismo tiene que tener un puerto asignado
        // este puerto se le asigna al programa como argumento, si no se introduce no arranca el programa
        if (args.length < 1) {
            System.err.println("ERROR, indicar: puerto");
            System.exit(1);
        }
        //Variable booleana para escribir el primer mensaje del programa
        boolean primerMensaje = true;
        //Se guarda el puerto utilizado por el servidor
        int numPuerto = Integer.parseInt(args[0]);

        // Utilizamos un try with resources con los siguientes parametros:
        // DatagramSocket para crear un conector UDP para enviar y recibir paquete por un puerto
        // InputStreamReader para leer datos por teclado, en este caso en codificacion UTF-8
        // BufferedReader para el almacenar el stream de datos por teclado.
        try (DatagramSocket serverSocket = new DatagramSocket(numPuerto);
             BufferedReader brStdIn = new BufferedReader(new InputStreamReader(System.in))) {
             
            //Primer mensaje esperando solicitudes del cliente para iniciar la conversacion
             System.out.println("Esperando solicitudes para hablar.");

            while (true) {
                // Guardamos en una variable un array de bytes con los datos del servidor con un tamaño maximo de 1400
                byte[] datosRecibidos = new byte[MAX_BYTES];
                // Creamos un datagrama para los datos recibidos del cliente con el array anterior y con el tamaño del mismo
                DatagramPacket paqueteRecibido = new DatagramPacket(datosRecibidos, datosRecibidos.length);
                // Este metodo de la clase DatagramSocket detiene el programa hasta que recibe un datagrama del servidor
                // recibe la variable la variable anteriormente declarada.
                serverSocket.receive(paqueteRecibido);

                // Obtenemos los bytes de la respuesta del servidor con .getData, se empieza a leer el array desde el indice 0,
                // Obtenemos tambien el tamaño de bytes del datagrama del servidor e indicamos la codifcación.
                String mensajeRecibido = new String(paqueteRecibido.getData(), 0, paqueteRecibido.getLength(), COD_TEXTO);
                // Obtenemos la direccion IP del cliente
                InetAddress IPCliente = paqueteRecibido.getAddress();
                // Obtenemos el puerto de cliente
                int puertoCliente = paqueteRecibido.getPort();
                
                // Si el usuario escribe " ." se acaba la conversacion
                if (mensajeRecibido.equals(".")) {
                    System.out.println("(Cliente termina la conversación)");
                    break;
                } else {
                    //Esta condicion se crea para que escriba en la primera interaccion con el cliente
                    //el mensaje del println y  el nombre del cliente que se lo pasa el mismo
                    if (primerMensaje == true){
                        System.out.println("Recibida solicitud de " + mensajeRecibido);
                        primerMensaje = false;
                    }else{
                        // Cuando se ha escrito el mensaje, empezaría la conversación
                        System.out.printf("Cliente: %s\n", mensajeRecibido);
                    }

                    // Se muestra el prompt del cliente por pantalla
                    System.out.print("Servidor> ");
                    // Leemos la entrada por teclado del usuario y lo almacenamos en una variable
                    String respuesta = brStdIn.readLine();

                    // Llamamos al metodo que envia el mensaje y le pasamos el mensaje, la ip del servidor,
                    // el puerto del cliente y el conector UDP para enviar datagrama
                    enviarRespuesta(respuesta, IPCliente, puertoCliente, serverSocket);
                }
            }
        // Recogemos cualquier excepcion de entrada salida (tambien recogerá la que propaga el metodo)
        } catch (IOException ex) {
            ex.printStackTrace();
        }
    }
    
    // Propagamos la excepcion de tipo IOException para mas tarde controlarla en el main en un unico catch
    private static void enviarRespuesta(String mensaje, InetAddress IPCliente, int puertoCliente, DatagramSocket serverSocket) throws IOException {
        // Convertimos el mensaje del usuario en un array de bytes para el envio al cliente
        byte[] respuestaBytes = mensaje.getBytes(COD_TEXTO);
        // Creamos un datagrama con el array de bytes, el tamaño, la ip del cliente y el puerto del mismo
        DatagramPacket paqueteEnviado = new DatagramPacket(respuestaBytes, respuestaBytes.length, IPCliente, puertoCliente);
        // Utilizamos el metodo send de datagramSocket para enviar el datagrama al cliente.
        serverSocket.send(paqueteEnviado);
    }
}