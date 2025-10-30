
package obtencontenidourlconnection;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.net.HttpURLConnection;
import java.net.MalformedURLException;
import java.net.URL;
import java.net.URLConnection;
import java.util.Iterator;
import java.util.List;
import java.util.Map;


public class ObtenContenidoURLConnection {
  // Almacenamos en un String la URL a visitar (static para poderla usar 
  // desde el main)
  // Si usamos http, veremos que nos informa de un redireccionamiento
  // a https. URLConnection no gestiona los redireccionamientos, por lo 
  // que no podemos acceder al contenido de la página.
  // Si usamos https, sí que saldrá dicho contenido.      
  //static String urlStr = "https://www.wikipedia.org";
  static String urlStr = "http://www.wikipedia.org";

  public static void main(String[] args) {

    // La especificación de un URL puede dar lugar a una excepción de 
    // tipo MalformedURLException, que es checked y hay que tratar.
    try {
      // Usamos el constructor en el que especificamos el URL completo  
      URL url = new URL(urlStr);
      // La simple apertura de la conexión URL obliga a gestionar las 
      // posibles excepciones de entrada salida (checked), ya que el uso 
      // de los métodos de esa conexión puede dar lugar a ese tipo de 
      // excepciones.
      
        try {
        HttpURLConnection urlConn = (HttpURLConnection)url.openConnection();          
        // Usamos los métodos del cuadro 4.28
        System.out.printf("Información de %s\n", urlStr);
        System.out.println("-----------------------------\n");
        System.out.printf("Codificación %s\n", urlConn.getContentEncoding());
        System.out.printf("Longitud (int) %d\n", urlConn.getContentLength());
        System.out.printf("Longitud (long) %d\n", urlConn.getContentLengthLong());
        System.out.printf("Tipo (String) %s\n", urlConn.getContentType());
        System.out.printf("Fecha (EPOCH) %d\n", urlConn.getDate());
        System.out.printf("Expira (EPOCH) %d\n", urlConn.getExpiration());

        System.out.printf("Todas las cabeceras para %s\n", urlStr);
        System.out.println("-----------------------------\n");
        // Almacenamos las cabeceras en un Map
        Map<String,List<String>> cabeceras = urlConn.getHeaderFields();
        // Metemos el Map en un iterator para leerlo
        Iterator<Map.Entry<String,List<String>>> itCab = cabeceras.entrySet().iterator();
        // Iteramos mientras haya valores
        while (itCab.hasNext()) {
            Map.Entry<String,List<String>> unaCab = itCab.next();
            // Mostramos primero la clave
            System.out.printf("%s: [", unaCab.getKey());
            // Y ahora los valores asociados
            List<String> valCab = unaCab.getValue();
            boolean primerVal = true;
            for (String unValor: valCab) {
                // Si no es el primer valor, separo con una barra vertical 
                // para distinguir
                if (!primerVal) {
                    System.out.print("|");
                }
                System.out.print(unValor);
                // En el momento que se ha imprimido un valor, los 
                // demás no serán el primero
                primerVal = false;
            }            
            System.out.println("]");
        }
            
        // Por útimo, imprimimos el código fuente de la página 
        // (lo mismo que vimos el ejemplo de la página 219)
        try (InputStream is = url.openConnection().getInputStream(); 
                InputStreamReader isr = new InputStreamReader(is); 
                BufferedReader br = new BufferedReader(isr)) {
            // Damos información de los contenidos que se reciben
            System.out.printf("Contenidos de %s\n", urlStr);
            System.out.println("-----------------------------\n");
            // Vamos leyendo lí­neas mientras llegue información
            String linea;
            while ((linea = br.readLine()) != null) {
                System.out.println(linea);
            }
            System.out.println("-----------------------------\n");
        } 
      } catch (IOException ex) {
        System.out.printf("Error de E/S obteniendo contenidos de URL.\n");
        ex.printStackTrace();
      }
    } catch (MalformedURLException ex) {
      System.out.printf("URL mal formada: %s.\n");
      ex.printStackTrace();
    }
  }
}
