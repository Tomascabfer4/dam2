/*
  Ejemplo de conformación de Socket UDP. Servidor de ECO
  Parte del servidor (pág. 116 libro Síntesis)
  
  En el siguiente ejemplo, el cliente envÃ­a una cadena de caracteres al 
  servidor, y este enví­a como respuesta al cliente la misma lí­nea, pero 
  anteponiendo un carácter #. Se da primero el programa servidor y después
  el programa cliente.
  En ambos programas se obtiene un array de byte con la codificación UTF-8 
  de un String y, a la inversa, para crear un String a partir de su codificación
  en UTF-8 dada en un array de byte.closeable.
  El puerto para el que se crea el DatagramSocket se pasa al programa servidor
  por línea de comandos. Al programa cliente se le pasa, además, el host 
  servidor. Se le puede pasar, por ejemplo, "localhost" si ambos se ejecutan
  en la misma máquina.
  Una vez creado el DatagramSocket, se usa para recibir un datagrama 
  (DatagramPacket) del proceso cliente con el método receive. Para recibir los
  datos, se debe crear un array de tipo byte[] datosRecibidos lo bastante grande
  como para recibir todos los datos que vaya a enviar el proceso cliente. Del
  datagrama recibido se obtiene la dirección IP y el puerto de procedencia del
  datagrama. Con ellos se crea un DatagramPacket de respuesta, que se envía por
  el mismo DatagramSocket con el método send.
  04.12.24
*/
package udp_echoserver;

import java.io.IOException;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;
import java.net.SocketException;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class UDP_EchoServer {
  // Defino tamaño máximo del datagrama y codificación que se usará.
  // El tamaño máximo evita las limitaciones de MTU en la mayor parte de 
  // interfaces (ver reseña pág. 112)
  private final static int MAX_BYTES = 1400;
  // El servidor usará la misma codificación que el cliente (UTF-8 en este caso)
  private final static String COD_TEXTO = "UTF-8";

  public static void main(String[] args) {
    // Se debe pasar como parámetro el puerto del servidor que escucha las conexiones
    // En este caso: Project->Properties->Run->Arguments se declara: 8100
    // Si lo ejecutamos por comando:
    // java -jar UDP_EchoServer.jar 8100
    if (args.length < 1) {
      System.err.println("ERROR, indicar: puerto nombre.");
      System.exit(1);
    }
    // Almaceno el puerto utilizado por el servidor.
    int numPuerto = Integer.parseInt(args[0]);
    // Monto un Socket para recibir datagramas en el puerto especificado
    // Utilizo una de las sobrecargas del constructor definidas en el cuadro 3.10
    // de la pág. 113, en la que solo se especifica el número de puerto, como 
    // correponde a un servidor. Al no especificar IP, el socket no se liga a 
    // una interfaz concreta, sino a todas las que tenga activas (wildcard 
    // address).   
    // Nótese que se usa un try with resources, dado que la clase DatagramSocket
    // implementa la interfaz Closeable, que hace que no tenga que cerrar el
    // socket una vez se haya utilizado (se cierra automáticamente).
    try (DatagramSocket serverSocket = new DatagramSocket(numPuerto)) {
      System.out.printf("Creado socket de datagramas para puerto %s.\n", numPuerto);
      // Escucho indefinidamente para capturar los datagramas que lleguen por el
      // puerto especificado
      while (true) {
        System.out.println("Esperando datagramas.");
        // Creo un array de bytes para almacenar los datos recibidos (de como 
        // mucho MAX_BYTES)
        byte[] datosRecibidos = new byte[MAX_BYTES];
        // Asocio el array a un DatagramPacket usando una de las sobrecargas 
        // del constructor que aparecen en el cuadro 3.11 de la pág. 114
        DatagramPacket paqueteRecibido
                = new DatagramPacket(datosRecibidos, datosRecibidos.length);
        // Meto los datos recibidos en el datagrama anterior a través del 
        // socket establecido.
        serverSocket.receive(paqueteRecibido);
        // Almaceno el texto recibido en un String, siguiendo las indicaciones
        // de la nota de la pág. 115. Utilizo una de las sobrecargas del 
        // constructor de la clase String dada por:
        // public String(byte[] bytes, int offset, int length, Charset charset)
        // Con getData de DatagramPacket obtenemos el datagrama recibido en
        // un array de bytes.
        String lineaRecibida = new String(paqueteRecibido.getData(),
                0, paqueteRecibido.getLength(), COD_TEXTO);
        // A partir del datagrama recibido, identifico la IP y el puerto 
        // dinámico abierto en el cliente para mandar la respuesta.
        InetAddress IPCliente = paqueteRecibido.getAddress();
        int puertoCliente = paqueteRecibido.getPort();
        // Doy mensaje de acuse de recibo, identificando la IP y el puerto del 
        // que viene el datagrama, junto con el contenido del mismo entre 
        // paréntesis.
        System.out.printf("Recibido datagrama de %s:%d (%s)\n",
                IPCliente.getHostAddress(), puertoCliente, lineaRecibida);
        // Conformo la respuesta del servidor: un eco con el mensaje recibido 
        // entre # 
        String respuesta = "#" + lineaRecibida + "#";
        // Almaceno los bytes de la respuesta en un array de bytes, utilizando
        // la misma codificación en que los recibí­.
        byte[] b = respuesta.getBytes(COD_TEXTO);
        // Uso el array de bytes para conformar el datagrama de respuesta, 
        // usando la 4ª sobrecarga del constructor que se especifica en el 
        // cuadro 3.11 de la pág. 114.
        DatagramPacket paqueteEnviado = new DatagramPacket(b, b.length,
                  IPCliente, puertoCliente);
        // Envío la respuesta a través del socket.
        serverSocket.send(paqueteEnviado);
      }
    // Gestiono las posibles excepciones checked que se puedan producir como 
    // consecuencia del uso de la clase DatagramSocket.
    } catch (SocketException ex) {
      System.out.println("Excepción de sockets");
      ex.printStackTrace();
    } catch (IOException ex) {
      System.out.println("Excepción de E/S");
      ex.printStackTrace();
    }
  }

}
