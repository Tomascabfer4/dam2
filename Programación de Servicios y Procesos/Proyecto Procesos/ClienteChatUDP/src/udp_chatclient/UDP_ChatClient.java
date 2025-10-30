/*
 * Cliente chat mediante socket UDP (Actividad 3.8, pág. 119 libro Sí­ntesis)
 */
package udp_chatclient;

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
public class UDP_ChatClient {
  private final static int MAX_BYTES = 1400;
  private final static String COD_TEXTO = "UTF-8";
  public static void main(String[] args) {
    if (args.length < 3) {
      System.err.println("ERROR, indicar: host_servidor puerto nombre");
      System.exit(1);
    }
    String nomHost = args[0];
    int numPuerto = Integer.parseInt(args[1]);
    String miNombre = args[2];
    try (DatagramSocket clientSocket = new DatagramSocket();
            InputStreamReader isrStdIn = new InputStreamReader(System.in, COD_TEXTO);
            BufferedReader brStdIn = new BufferedReader(isrStdIn)) {
      InetAddress IPServidor = InetAddress.getByName(nomHost);
      String mensaje = "@hola#" + miNombre + "@";
      byte[] b = mensaje.getBytes(COD_TEXTO);
      DatagramPacket paqueteEnviado = new DatagramPacket(b, b.length,
              IPServidor, numPuerto);
      clientSocket.connect(IPServidor, numPuerto);
      clientSocket.send(paqueteEnviado);
      byte[] datosRecibidos = new byte[MAX_BYTES];
      DatagramPacket paqueteRecibido
              = new DatagramPacket(datosRecibidos, datosRecibidos.length);
      clientSocket.receive(paqueteRecibido);
      String respuesta
              = new String(paqueteRecibido.getData(),
                      0, paqueteRecibido.getLength(), COD_TEXTO);
      Pattern patSaludo = Pattern.compile("@hola#(.+)@");
      Matcher m = patSaludo.matcher(respuesta);
      if (m.find()) {
        String suNombre = m.group(1);
        System.out.printf("Recibida respuesta de %s, inicia conversación.\n", suNombre);
        boolean fin = false;
        while (!fin) {
          System.out.printf("%s> ", miNombre);
          mensaje = brStdIn.readLine();
          b = mensaje.getBytes(COD_TEXTO);
          paqueteEnviado = new DatagramPacket(b, b.length,
                  IPServidor, numPuerto);
          clientSocket.send(paqueteEnviado);
          if (mensaje.equals(".")) {
            System.out.printf("(Terminada la conversación con %s)\n", suNombre);
            fin = true;
          } else {
            System.out.printf("%s: ", suNombre);
            clientSocket.receive(paqueteRecibido);
            respuesta = new String(paqueteRecibido.getData(),
                    0, paqueteRecibido.getLength(), COD_TEXTO);
            System.out.printf("%s\n", respuesta);
            if (respuesta.equals(".")) {
              fin = true;
              System.out.printf("(%s termina la conversación)\n", suNombre);
            }
          }
        }
      } else {
        System.out.printf("Formato incorrecto en respuesta: %s.\n", respuesta);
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
