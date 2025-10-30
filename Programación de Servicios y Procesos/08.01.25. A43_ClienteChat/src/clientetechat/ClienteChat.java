/*
  08.01.25. Actividad 4.3 Libro Síntesis (pág. 176)
  Crea un programa cliente para alguno de los programas servidores basados
  en TCP desarrollados en el capítulo anterior que utilice la clase TelnetClient
  junto con el método IOUtil.readWrite. Se trata de automatizar los diálogos con
  el servidor, conectando los streams de entrada y salida del objeto TelnetClient
  con la salida y entrada estándares.
  Podría hacerse para el servidor de eco incluido como programa de ejemplo. 
  También para el servidor, propuesto como ejercicio al final, que, dado un
  formato, proporciona la fecha y hora en ese formato. Podría hacerse también
  para el servidor de chat, para la parte final del diálogo.

  Versión 1:  
  En este caso realizaremos una modificación del cliente genérico ya visto para
  gestionar internamente la fase de presentación al servidor de chat. Esto hace 
  que no sea necesario escribir la cadena de presentación. Luego enganchamos
  los flujos locales y los remotos.
  Versión 2:  
  Incorporamos el prompt de chat al cliente y además hacemos que si se introduce
  un . se corte la conexión, de forma similar a como lo hicimos en el cliente
  de chat del bloque III. En este caso tendremos que enganchar el flujo que
  se envía al servidor con telnet.getOutputStream(), el que se recibe del 
  servidor con telnet.getInputStream() y lo que se escribe por teclado (para 
  poder controlar si es un .) con un flujo enganchado a System.in
*/

package clientetechat;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import org.apache.commons.net.telnet.TelnetClient;
import org.apache.commons.net.examples.util.IOUtil;


public class ClienteChat {

  private final static String COD_TEXTO = "UTF-8";

  public static void main(String[] args) {

    if (args.length < 3) {
      System.out.println("ERROR: indicar como parámetros: servidor, puerto, nombre_usuario");
    }
    String servidor = args[0];
    int puerto = Integer.parseInt(args[1]);
    String nomUsuario = args[2];
    // Se monta la conexión Telnet
    TelnetClient telnet = new TelnetClient();

    try {
      telnet.connect(servidor, puerto);
    } catch (IOException e) {
      System.err.printf("No se ha podido establecer conexión con servidor en %s:%d\n",
              servidor, puerto);
      e.printStackTrace();
      System.exit(1);
    }
    
    // VERSIÓN 1: Sin prompt y sin terminar la conexión el cliente con .
    /*
    try {
      // Primera parte: presentación
      // Para almacenar la presentación que llega desde el servidor 
      // (@hola#Servidor@), usamos un BufferedReader, que se llena con el stream 
      // de entrada de la conexión telnet (telnet.getInputStream()).
      // Notad que es lo mismo que se hacía en el cliente del bloque III pero 
      // usando el método de la clase TelnetClient en lugar de Socket.
      try (InputStreamReader isr = new InputStreamReader(telnet.getInputStream(), COD_TEXTO);
              BufferedReader br = new BufferedReader(isr);
              ) 
      {
        // Se monta el saludo desde el cliente  
        String presentacion = "@hola#" + nomUsuario + "@\n";  
        // Envía presentación
        // En lugar de usar un BufferedWriter como se hacía en el cliente del 
        // BloqueIII, ahora utilizamos el método getOutputStream para mandar el 
        // flujo de salida hacia el servidor.
        telnet.getOutputStream().write(presentacion.getBytes(COD_TEXTO));  
        telnet.getOutputStream().flush();

        // Comprobamos que la respuesta del servidor a la presentación que se le 
        // ha mandado es correcta (tiene el formato de presentación acordado 
        // para el protocolo)        
        String respuesta = br.readLine();
        Pattern patSaludo = Pattern.compile("@hola#(.+)@");
        Matcher m = patSaludo.matcher(respuesta);
        String suNombre;
        if (m.find()) {
          suNombre = m.group(1);
          System.out.printf("Recibida respuesta de %s, inicia conversación.\n", suNombre);
          System.out.printf("%s> ", nomUsuario);    // Prompt
          
        } else {
          System.out.printf("Formato incorrecto en respuesta a presentación: %s.\n", respuesta);
          System.exit(2);
        }        
        // Segunda parte: diálogo
        // Si la presentación ha sido correcta, lo único que queda es enganchar 
        // los flujos de entrada y salida de la parte local y la parte remota, 
        // haciendo uso de IOUtil. 
        IOUtil.readWrite(telnet.getInputStream(), telnet.getOutputStream(),
                System.in, System.out);
      }
      telnet.disconnect();      
    } catch (IOException e) {
      e.printStackTrace();
      System.exit(3);
    }
    */
    // VERSIÓN 2: Con prompt y terminando el cliente con .
    // En lugar de enganchar los flujos de entrada y salida de la parte local y
    // la remota, gestionamos la información que se manda al servidor con un
    // BufferedWriter enganchando a telnet.getOutputStream() (bw), lo que se 
    // recibe del servidor con un BufferedReader enganchado a 
    // telnet.getInputStream() (br) y lo que se escribe por teclado con un 
    // BufferedReader enganchado a System.in (userInput)
    try (InputStreamReader isr = new InputStreamReader(telnet.getInputStream(), COD_TEXTO); 
            BufferedReader br = new BufferedReader(isr); 
            BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(telnet.getOutputStream(), COD_TEXTO)); 
            BufferedReader userInput = new BufferedReader(new InputStreamReader(System.in, COD_TEXTO))) {
        // Enviamos presentación inicial
        String presentacion = "@hola#" + nomUsuario + "@\n";
        bw.write(presentacion);
        bw.flush();

        // Leemos respuesta del servidor
        String respuesta = br.readLine();
        Pattern patSaludo = Pattern.compile("@hola#(.+)@");
        Matcher m = patSaludo.matcher(respuesta);

        String suNombre;
        if (m.find()) {
            suNombre = m.group(1);
            System.out.printf("Recibida respuesta de %s, inicia conversación.\n", suNombre);
        } else {
            System.out.printf("Formato incorrecto en respuesta a presentación: %s.\n", respuesta);
            System.exit(2);
            return;
        }
        // Bucle de chat
        boolean continuar = true;
        while (continuar) {
            // Prompt del cliente
            System.out.printf("%s> ", nomUsuario);
            // Leemos lo que se ha puesto en la línea
            String mensaje = userInput.readLine();
            // Enviamos mensaje al servidor (si es un ., el servidor se dará cuenta
            // de que el cliente corta la comunicación)
            bw.write(mensaje + "\n");
            bw.flush();            
            if (".".equals(mensaje)) {
                System.out.printf("(Terminada la conversación con %s)\n", suNombre);
                continuar = false;
                break;
            }
            // Leemos respuesta del servidor
            // Cabecera de línea para mostrar línea enviada por servidor.
            System.out.printf("%s: ", suNombre);                
            String respuestaServidor = br.readLine();            
            // Si se recibe un . del servidor, se corta la conexión
            if (respuestaServidor.equals(".")) {
                System.out.printf("(%s termina la conversación)\n", suNombre);
                continuar = false;
                break;
            } else {
                System.out.println(respuestaServidor);
            }
          }
      } catch (IOException e) {
          e.printStackTrace();
          System.exit(3);
      } finally {
          try {
              telnet.disconnect();
          } catch (IOException e) {
              e.printStackTrace();
          }
      }
  }
}
