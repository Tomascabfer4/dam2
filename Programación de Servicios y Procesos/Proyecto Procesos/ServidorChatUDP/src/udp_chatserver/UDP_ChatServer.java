/*
 * Cliente chat mediante socket UDP (Actividad 3.8, pág. 119 libro Sí­ntesis)
 */
package udp_chatserver;
import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;
import java.net.SocketException;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
/**
 *
 * @author eZ3n0n
 */
public class UDP_ChatServer {
  private final static int MAX_BYTES = 1400;
  private final static String COD_TEXTO = "UTF-8";

  public static void main(String[] args) {

    if (args.length < 2) {
      System.err.println("ERROR, indicar: puerto nombre.");
      System.exit(1);
    }
    int numPuerto = Integer.parseInt(args[0]);
    String miNombre = args[1];
    try (DatagramSocket serverSocket = new DatagramSocket(numPuerto);
            InputStreamReader isrStdIn = new InputStreamReader(System.in, COD_TEXTO);
            BufferedReader brStdIn = new BufferedReader(isrStdIn)) {
      System.out.println("Esperando solicitudes para hablar.");
      while (true) {
        byte[] datosRecibidos = new byte[MAX_BYTES];
        DatagramPacket paqueteRecibido
                = new DatagramPacket(datosRecibidos, datosRecibidos.length);
        serverSocket.receive(paqueteRecibido);
        String lineaRecibida = new String(paqueteRecibido.getData(),
                0, paqueteRecibido.getLength(), COD_TEXTO);
        InetAddress IPCliente = paqueteRecibido.getAddress();
        int puertoCliente = paqueteRecibido.getPort();
        Pattern patSaludo = Pattern.compile("@hola#(.+)@");
        Matcher m = patSaludo.matcher(lineaRecibida);
        if (m.find()) {
          String suNombre = m.group(1);
          System.out.printf("Recibida solicitud de %s.\n", suNombre);
          String respuesta = "@hola#" + miNombre + "@";
          byte[] b = respuesta.getBytes(COD_TEXTO);
          DatagramPacket paqueteEnviado = new DatagramPacket(b, b.length,
                  IPCliente, puertoCliente);
          serverSocket.send(paqueteEnviado);
          serverSocket.connect(IPCliente, puertoCliente);  
          boolean fin = false;
          while (!fin) {
            System.out.printf("%s: ", suNombre);
            serverSocket.receive(paqueteRecibido);
            lineaRecibida = new String(paqueteRecibido.getData(),
                    0, paqueteRecibido.getLength(), COD_TEXTO);
            if (lineaRecibida.equals(".")) {
              System.out.printf("(%s termina la conversación)\n", suNombre);
              fin = true;
            } else {
              System.out.printf("%s\n", lineaRecibida);
              System.out.printf("%s> ", miNombre);
              respuesta = brStdIn.readLine();
              b = respuesta.getBytes(COD_TEXTO);
              paqueteEnviado = new DatagramPacket(b, b.length,
                      IPCliente, puertoCliente);
              serverSocket.send(paqueteEnviado);
              if (respuesta.equals(".")) {
                fin = true;
                System.out.printf("(Terminada la conversación con %s)\n", suNombre);
              }
            }
          }
          serverSocket.disconnect();
        } else {
          System.out.printf("Formato incorrecto en texto: %s.\n", lineaRecibida);
        }
      }
    } catch (SocketException ex) {
      System.out.println("Excepción de sockets");
      ex.printStackTrace();
    } catch (IOException ex) {
      System.out.println("Excepción de E/S");
      ex.printStackTrace();
    }
  }    
}
