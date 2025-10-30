/*
  08.01.25. Cliente Telnet genérico (pág. 175 libro Síntesis), que se puede 
  utilizar para establecer conexiones con cualquier tipo de servidor.
  Lo usaremos en este caso para probar los servidores de Eco y de Chat desarrollados
  en el bloque anterior.
*/
package clientetelnetgenerico;

import java.io.IOException;
// Clases de Apache Commons Net que usaremos para implementar el cliente Telnet.
// En este proyecto, se ha utilizado la librería commons-net-3.11.1.jar 
// (contiene TelnetClient) y commons-net-examples-3.11.1.jar (contiene IOUtil)
// (Ambas librerías son las más actuales en enero 2025)
import org.apache.commons.net.telnet.TelnetClient;
import org.apache.commons.net.examples.util.IOUtil;

public class ClienteTelnetGenerico {

  public static void main(String[] args) {
    // Esta parte es exactamente igual que el cliente desarrollado en BIII 
    // (se incluye para comparación)
    if (args.length < 2) {
      System.out.println("ERROR: indicar como parámetros: servidor y puerto");
      System.exit(1);
    }
    String servidor = args[0];
    int puerto = Integer.parseInt(args[1]);
    
    // Recordando lo que hacíamos en el BIII gestionando directamente los sockets:
    //   1) Se montaba el socket TCP creando un objeto de la clase Socket 
    //      (el servidor tenía que estar lanzado y esperando peticiones)
    //   2) Se gestionaban los flujos de entrada y salida que llegaban por el 
    //      socket. Para conversaciones de texto al final se utilizaba un 
    //      BufferedReader para leer lo que llegaba del servidor o desde teclado
    //      -flujos de entrada- y un BufferedWriter para enviar la información 
    //      al servidor -flujo de salida-)
    // Ahora, sin embargo, la gestión de la conexión será más fácil. Utilizamos 
    // directamente el cliente Telnet disponible en el paquete 
    // org.apache.commons.net.telnet.TelnetClient, al que únicamente hay que 
    // pasarle la IP del servidor y el puerto por el que escucha (como ya se ha 
    // dicho, como Telnet solo maneja información en texto plano, se puede usar 
    // un cliente de este tipo para comunicar con un servidor que implemente 
    // cualquier protocolo de texto sobre TCP: interpreta la información que se 
    // le manda sin tener que ser un servidor Telnet.
    TelnetClient telnet = new TelnetClient();
   try {
      telnet.connect(servidor, puerto);
    } catch (IOException e) {
      e.printStackTrace();
      System.exit(2);
    }
    // TelnetClient tiene métodos getOutputStream() y getInputStream() para 
    // obtener los streams que permiten enviar y recibir información a y desde 
    // el socket (similares los métodos de la clase Socket que usamos en el 
    // bloque anterior).
    // Sin embargo, con la utilización de la clase auxiliar IOUtil simplificamos 
    // enormemente la gestión de los flujos de entrada y salida, porque permite 
    // enganchar entrada y salida estándares System.in y System.out a los 
    // streams de entrada y salida del socket (recordad del bloque anterior que
    // los clientes que se implementaron montaban un BufferedReader a partir de 
    // lo que se leía de teclado y se utilizaba para mandar el texto con un 
    // BufferWriter)
    // En este caso, simplemente usamos el método readWrite de IOUtil para 
    // permitir enlazar los flujos de entrada y salida locales (localInput y 
    // localOutput) con los streams que se crean con el socket (remoteInput y 
    // remoteOutput)
    IOUtil.readWrite(telnet.getInputStream(), 
            telnet.getOutputStream(),
            System.in, System.out);
    try {
      telnet.disconnect();
    } catch (IOException e) {
      e.printStackTrace();
      System.exit(3);
    }
  }
}
