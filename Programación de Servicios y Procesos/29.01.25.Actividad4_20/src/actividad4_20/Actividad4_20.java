/*
  Actividad 4.20 (pág. 225 Libro Síntesis)
  29.01.25. Modifica el código de la pág. 223 para utilizar métodos 
  específicos de la clase HttpURLConnection. El URLConnection obtenido 
  debe convertirse a un HttpURLConnection (mediante un casting). Debe 
  mostrarse el código de respuesta y el mensaje informativo de estado. 
  Debe cerrarse la conexión cuando ya no se necesite más.
*/
package actividad4_20;

import java.net.URL;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.BufferedReader;
import java.net.MalformedURLException;
import java.io.IOException;
import java.net.HttpURLConnection;
import java.util.List;
import java.util.Map;
import java.util.Iterator;

public class Actividad4_20 {
// Podemos probar con varios recursos.
// static String urlStr = "https://www.w3c.org";
// static String urlStr = "https://es.wikipedia.org";
// static String urlStr = "http://localhost";
// static String urlStr = "https://www.rae.es";
// static String urlStr = "http://www.google.com";
 static String urlStr = "http://www.wikipedia.org";
// static String urlStr = "http://www.oracle.com"; 

  public static void main(String[] args) {

    try {

      URL url = new URL(urlStr);
      try {
        // setFollowRedirects y setInstanceFollowRedirects no funcionan
        // correctamente. Si se habilitan, no se obtiene el código de 
        // los redireccionamientos.
        HttpURLConnection.setFollowRedirects(true);
        // Casting a HttpURLConnection
        HttpURLConnection urlConn = (HttpURLConnection) url.openConnection();
        urlConn.setInstanceFollowRedirects(true);
        // Utilizamos métodos especí­ficos de HttpURLConnection para mostrar 
        // información de estado y cabeceras.
        int codResp = urlConn.getResponseCode();
        String msgResp = urlConn.getResponseMessage();

        System.out.printf("Código de respuesta: %d\n", codResp);
        System.out.printf("Mensaje de respuesta: %s\n", msgResp);

        System.out.printf("Información de %s\n", urlStr);
        System.out.printf("-----------------------------\n");
        System.out.printf("Codificación: %s\n", urlConn.getContentEncoding());
        System.out.printf("Longitud (int): %d\n", urlConn.getContentLength());
        System.out.printf("Longitud (long): %d\n", urlConn.getContentLengthLong());
        System.out.printf("Tipo (long): %s\n", urlConn.getContentType());
        System.out.printf("Fecha (EPOCH): %d\n", urlConn.getDate());
        System.out.printf("Expira (EPOCH): %d\n", urlConn.getExpiration());

        System.out.printf("Todas las cabeceras para %s\n", urlStr);
        System.out.printf("-----------------------------\n");
        Map<String, List<String>> cabeceras = urlConn.getHeaderFields();
        Iterator<Map.Entry<String, List<String>>> itCab = cabeceras.entrySet().iterator();
        while (itCab.hasNext()) {
          Map.Entry<String, List<String>> unaCab = itCab.next();
          System.out.printf("%s: [", unaCab.getKey());
          List<String> valCab = unaCab.getValue();
          boolean primerVal = true;
          for (String unValor : valCab) {
            if (!primerVal) {
              System.out.print("|");
            }
            System.out.print(unValor);
            primerVal = false;
          }
          System.out.println("]");
        }
        // Gestionamos posibles errores
        InputStream ies = urlConn.getErrorStream();
        if (ies != null) {
          String lineaErr;
          try (BufferedReader ber = new BufferedReader(new InputStreamReader(urlConn.getErrorStream()))) {
            while ((lineaErr = ber.readLine()) != null) {
              System.out.println("ERROR: [");
              System.err.println(lineaErr);
              System.out.println("]");
            }
          }
        }
        // Leemos los contenidos. No redirige a HTTPS, por lo que sale vací­o.
        try (BufferedReader br = new BufferedReader(new InputStreamReader(urlConn.getInputStream()))) {
          System.out.printf("Contenidos de %s\n", urlStr);
          System.out.printf("-----------------------------\n");
          String linea;
          while ((linea = br.readLine()) != null) {
            System.out.println(linea);
          }
          System.out.println("-----------------------------\n");
        }
        urlConn.disconnect();
      } catch (IOException ex) {
        urlStr = null;
        System.out.printf("Error de E/S obteniendo contenidos de URL.\n");
        ex.printStackTrace();
      }
    } catch (MalformedURLException ex) {
      urlStr = null;
      System.out.printf("URL mal formada: %s.\n");
      ex.printStackTrace();
    }

  }

}
