/*
11.12.24. Actividad 3.13 página 141. Aplicación servidor.
*/
package socketstcp_servidorchat;

import java.net.ServerSocket;
import java.net.Socket;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class SocketsTCP_ServidorChat {
  // Codificación por defecto: UTF-8
  // Nótese que, al contrario que con los datagramas UDP, no tenemos 
  //tamaño máximo.  
  private final static String COD_TEXTO = "UTF-8";
  //private final static String COD_TEXTO = "ISO-8859-1";

  public static void main(String[] args) {
    // Se deben pasar 2 parámetros: puerto (en este caso se usa 7200) y nombre 
    // (Servidor)
    if (args.length < 2) {
      System.err.println("ERROR, indicar: puerto nombre.");
      return;
    }
    // Se guardan los parámetros en variables.
    int numPuerto = Integer.parseInt(args[0]);
    String miNombre = args[1];
    
    // Montamos el socket TCP escuchando por el puerto que se haya pasado. 
    // La creación de un socket en el servidor puede generar excepciones de tipo 
    // checked (IOException), luego las capturamos con try-catch.
    // Usamos el constructor en el que solo especificamos el número de puerto 
    // (se liga a todas las interfaces activas). Incluimos en el try la 
    // creación de un flujo de entrada de texto cogiendo directamente de 
    // teclado que se mete en un buffer para leer línea a línea (para escribir 
    // las respuestas desde el servidor).
    try (ServerSocket socketServidor = new ServerSocket(numPuerto);
            InputStreamReader isrStdIn = new InputStreamReader(System.in, COD_TEXTO);
            BufferedReader brStdIn = new BufferedReader(isrStdIn)) {
      
      System.out.printf("Creado socket de servidor en puerto %d. Esperando conexiones de clientes.\n", numPuerto);
      // El servidor estará permanentemente escuchando
      while (true) {    
        // Acepta una conexión de cliente tras otra 
        try (Socket socketComunicacion = socketServidor.accept()) {
          // Todo esto no es necesario meterlo en un try (y si se mete, sería 
          // conveniente capturar una excepción general)
          // Básicamente: Se crean los flujos binarios de entrada (que llega 
          // desde cliente) y salida (que sale del servidor), se vuelcan en los 
          // correspondientes flujos de texto de entrada (InputStreamReader) y 
          // salida (OutputStreamWriter), que se usan para crear los buffers de 
          // entrada (BufferedReader) y salida (BufferedWriter), que permiten 
          // ya la utilización de métodos para leer y escribir línea a línea.
          try (InputStream isDeCliente = socketComunicacion.getInputStream();
                  OutputStream osACliente = socketComunicacion.getOutputStream();
                  InputStreamReader isrDeCliente = new InputStreamReader(isDeCliente, COD_TEXTO);
                  BufferedReader brDeCliente = new BufferedReader(isrDeCliente);
                  OutputStreamWriter oswACliente = new OutputStreamWriter(osACliente, COD_TEXTO);
                  BufferedWriter bwACliente = new BufferedWriter(oswACliente)) {           
            // Bandera para saber si se termina por formato incorrecto
            boolean fin = false;
            String lineaRecibida;
            String suNombre = null;
            // Leemos del stream que se recibe del cliente.
            lineaRecibida = brDeCliente.readLine();
            // El cliente debe saludar con un segmento del tipo @hola#nombre@
            Pattern patSaludo = Pattern.compile("@hola#(.+)@");
            Matcher m = patSaludo.matcher(lineaRecibida);
            if (m.find()) {
              suNombre = m.group(1);
              // Si se recibe el segmento de presentación, se responde con el 
              // mismo tipo de segmento pero con el nombre que tenga el servidor.
              System.out.printf("Recibida solicitud de %s desde %s:%d.\n", suNombre,
                      socketComunicacion.getInetAddress().getHostAddress(),
                      socketComunicacion.getPort());
              String respuesta = "@hola#" + miNombre + "@";
              bwACliente.write(respuesta);
              bwACliente.newLine();
              bwACliente.flush();
              System.out.printf("%s: ", suNombre);
            } else {
              System.out.printf("Formato incorrecto en presentación: %s.\n", lineaRecibida);
              fin = true;
            }
            // Hechas las presentaciones, se entra en el diálogo
            while (!fin && (lineaRecibida = brDeCliente.readLine()) != null) {
              System.out.println(lineaRecibida);  //Línea que ha enviado cliente
              // En caso de que sea un punto se termina la conversación.
              if (lineaRecibida.equals(".")) {
                System.out.printf("(%s termina la conversación)\n", suNombre);
                fin = true;
                continue;
              }
              System.out.printf("%s> ", miNombre);    // Prompt
              //Lee línea a enviar a cliente
              String lineaAEnviar = brStdIn.readLine(); 
              bwACliente.write(lineaAEnviar); //Envía línea a cliente
              bwACliente.newLine();
              bwACliente.flush();
              if (lineaAEnviar.equals(".")) {
                System.out.printf("(Terminada la conversación con %s)\n", suNombre);
                fin = true;
                continue;
              }
              // Cabecera de línea para mostrar línea enviada por cliente.
              System.out.printf("%s: ", suNombre);    
            }
          }
        }
      }
    } catch (IOException ex) {
      System.out.println("Excepción de E/S");
      ex.printStackTrace();
      System.exit(1);
    }
  }
}
