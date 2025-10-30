/*
11.12.24. Actividad 3.13 página 141. Aplicación cliente.
Crea una versión TCP de los programas cliente y servidor para chats creados 
para UDP
*/

package socketstcp_clientechat;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.net.UnknownHostException;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class SocketsTCP_ClienteChat {

  private final static String COD_TEXTO = "UTF-8";
  //private final static String COD_TEXTO = "ISO-8859-1";

  public static void main(String[] args) {
    // Se deben pasar 3 parámetros: nombre del servidor (localhost), puerto 
    // (en este caso se usa 7200) y nombre (Cliente)
    if (args.length < 3) {
      System.err.println("ERROR, indicar: host_servidor puerto nombre");
      System.exit(1);
    }
    // Se guardan los parámetros en variables.
    String nomHost = args[0];
    int numPuerto = Integer.parseInt(args[1]);
    String miNombre = args[2];
    // Montamos el socket TCP con el servidor. 
    // La creación de un socket en el cliente puede generar excepciones de tipo 
    // checked (UnknownHostException,IOException), luego las capturamos con 
    // try-catch.
    // Usamos el constructor en el que especificamos el nombre del servidor y 
    // número de puerto (se liga a todas las interfaces activas)
    try (Socket socketComunicacion = new Socket(nomHost, numPuerto)) {
      System.out.println("Conectado a servidor.");
      // Todo esto no es necesario meterlo en un try (y si se mete, serí­a 
      // conveniente capturar una excepción general)
      // Básicamente: Se crean los flujos binarios de entrada (que llega desde 
      // servidor) y salida (que sale del cliente), se vuelcan en los 
      // correspondientes flujos de texto de entrada (InputStreamReader) y 
      // salida (OutputStreamWriter), que se usan para crear los buffers de 
      // entrada (BufferedReader) y salida (BufferedWriter), que permiten ya la 
      // utilización de métodos para leer y escribir línea a línea.
      // Se crea también un flujo de entrada de texto asociado al teclado para 
      // ir construyendo las respuestas que se envían al servidor.
      try (OutputStream osAServidor = socketComunicacion.getOutputStream();
              InputStream isDeServidor = socketComunicacion.getInputStream();
              InputStreamReader isrDeServidor = new InputStreamReader(isDeServidor, COD_TEXTO);
              OutputStreamWriter oswAServidor = new OutputStreamWriter(osAServidor, COD_TEXTO);
              BufferedWriter bwAServidor = new BufferedWriter(oswAServidor);
              BufferedReader brDeServidor = new BufferedReader(isrDeServidor);
              InputStreamReader isrStdIn = new InputStreamReader(System.in, COD_TEXTO);
              BufferedReader brStdIn = new BufferedReader(isrStdIn)) {       
        // El saludo que permite iniciar el chat tiene el formato @hola#nombre@  
        String lineaAEnviar = "@hola#" + miNombre + "@";
        bwAServidor.write(lineaAEnviar);
        bwAServidor.newLine();
        bwAServidor.flush();
        String suNombre = "sunombre";
        boolean fin = false;
        // En la respuesta del servidor se espera que llegue también el formato anterior.
        String lineaRecibida = brDeServidor.readLine();
        Pattern patSaludo = Pattern.compile("@hola#(.+)@");
        Matcher m = patSaludo.matcher(lineaRecibida);
        // Si la respuesta está de acuerdo al formato, se inicia la conversación.
        if (m.find()) {
          suNombre = m.group(1);
          System.out.printf("Recibida respuesta de %s, inicia conversación.\n", suNombre);
          System.out.printf("%s> ", miNombre);    // Prompt
        } else {
          System.out.printf("Formato incorrecto en presentación: %s.\n", lineaRecibida);
          fin = true;
        }
        // Mientras no se introduza un ., se siguen mandando mensajes al 
        // servidor con lo que se lea de teclado.

        while (!fin && (lineaAEnviar = brStdIn.readLine()) != null) {

          bwAServidor.write(lineaAEnviar);
          bwAServidor.newLine();
          bwAServidor.flush();
          // Si se escribe un . se modifica el semáforo fin y se sale del while.
          if (lineaAEnviar.equals(".")) {
            System.out.printf("(Terminada la conversación con %s)\n", suNombre);
            fin = true;
            continue;
          }
          // Cabecera de línea para mostrar línea enviada por servidor.
          System.out.printf("%s: ", suNombre);    
          lineaRecibida = brDeServidor.readLine();
          // Si se recibe un . del servidor, se modifica el semáforo fin y se 
          // sale del while.
          if (lineaRecibida.equals(".")) {
            System.out.printf("(%s termina la conversación)\n", suNombre);
            fin = true;
            continue;
          } else {
            System.out.println(lineaRecibida);
            System.out.printf("%s> ", miNombre);    // Prompt
          }
        }
      }
    } catch (UnknownHostException e) {
      System.err.println("Host desconocido: " + nomHost);
      System.exit(1);
    } catch (IOException ex) {
      System.err.println("Excepción de E/S");
      ex.printStackTrace();
      System.exit(1);
    }
  }
}
