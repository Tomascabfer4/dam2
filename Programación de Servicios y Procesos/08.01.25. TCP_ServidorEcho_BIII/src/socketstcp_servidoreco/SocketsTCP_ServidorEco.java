/*
  Ejemplo de creación de sockets TCP para aplicación de Eco 
  Parte del servidor (pág. 137 libro Sí­ntesis)

  El ejemplo es similar al servidor de eco desarrollado con UDP. El servidor 
  crea primero un ServerSocket y después acepta una conexión tras otra sobre él.
  Con cada conexión lee lí­nea tras lí­nea de texto, y cada vez que recibe una 
  lí­nea, enví­a como respuesta al cliente el texto de la lí­nea entre dos 
  caracteres "#". Cuando recibe una lí­nea vací­a, cierra la conexión con el 
  cliente, y queda a la espera de recibir la siguiente conexión. Se suele llamar 
  sesión al intercambio de mensajes entre cliente y servidor desde el momento en 
  que se establece una conexión hasta el momento en que se cierra. Para poder 
  escribir y leer texto línea a lí­nea, se construyen sendos BufferedWriter y 
  BufferedReader sobre los OutputStream e InputStream asociados al socket. Tras 
  cada operación de escritura, se ejecuta el método flush para que el texto se 
  enví­e inmediatamente. Aquí­ tenemos la clase principal.
  11.12.24
 */
package socketstcp_servidoreco;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;

/**
 *
 * @author chthulu
 */
public class SocketsTCP_ServidorEco {
    // Codificación por defecto UTF-8
    private final static String COD_TEXTO = "UTF-8";
    //private final static String COD_TEXTO = "ISO-8859-1";
    // Nótese que, al contrario que con los datagramas UDP, no tenemos 
    // tamaño máximo.    
    
    public static void main(String[] args) {
        // El servidor deberá escuchar al menos por un puerto (se pasa en args). 
        // En este ejemplo le paso el 8500. Si no se pasa el parámetro, salimos 
        // con código 1.
        if (args.length <1) {
            System.err.println("ERROR, indicar: puerto.");
            System.exit(1);
        }
        int numPuerto = Integer.parseInt(args[0]);
        
        // Montamos el socket TCP escuchando por el puerto que se haya pasado. 
        // La creación de un socket en el servidor puede generar excepciones de 
        // tipo checked (IOException), luego las capturamos con try-catch.
        // Usamos el constructor en el que solo especificamos el número de 
        // puerto (se liga a todas las interfaces activas)
        try (ServerSocket socketServidor = new ServerSocket(numPuerto)) {
            // Informamos de que se ha abierto el socket por el puerto 
            // correspondiente.
            System.out.printf("Creado socket de servidor en puerto %d. Esperando conexión de clientes. \n", numPuerto);
            
            // El servidor se pone a escuchar indefinidamente conexiones de los 
            // clientes por el puerto establecido.
            while (true) {
                // OJO!!. En el libro se crea el socket y todos los streams de 
                // datos entre sentencias try, ante posibles excepciones que 
                // puedan acontecer. En realidad, no es necesario dado que las 
                // excepciones que pueden generar esas clases son unchecked, 
                // por lo que el compilador permite no capturarlas como se 
                // puede ver en el código modificado que se presenta aquí­.
                Socket socketComunicacion = socketServidor.accept();
                // Mostramos la IP y el puerto desde el que se conecta el 
                // cliente
                System.out.printf("Cliente conectado desde %s:%d.\n",socketComunicacion.getInetAddress().getHostAddress(), socketComunicacion.getPort());
                //System.out.printf("Cliente conectado desde %s:%d.\n",socketComunicacion.getInetAddress(), socketComunicacion.getPort());

                // COMUNICACIÓN DESDE EL CLIENTE AL SERVIDOR: No se imprime 
                // nada por consola: solo se almacena la línea que llega para 
                // devolverla con # delante y detrás.
                // Creamos el stream de entrada binario al servidor desde el 
                // cliente
                InputStream isDeCliente = socketComunicacion.getInputStream();                
                // Manejamos el stream de entrada binario al servidor desde el 
                // cliente con un InputStreamReader para pasarlo a texto.
                // Utilizamos la cuarta sobrecarga del constructor, que le pasa 
                // el InputStream y la codificación usada.
                InputStreamReader isrDeCliente = new InputStreamReader(isDeCliente, COD_TEXTO);
                // Guardamos lo que llegue por este flujo de entrada de texto 
                // en un BufferReader (usamos la primera sobrecarga del 
                // constructor, que le pasa el InputStreamReader). Esto 
                // permitirá leer línea línea.
                BufferedReader brDeCliente = new BufferedReader(isrDeCliente);

                // COMUNICACIÓN DESDE EL SERVIDOR AL CLIENTE:                          
                // Creamos el stream de salida binario desde servidor al cliente
                OutputStream osACliente = socketComunicacion.getOutputStream();
                //Manejamos el stream de salida binario del servidor al cliente 
                // con un OutputStreamWriter (para pasar a texto).
                // Utilizamos la cuarta sobrecarga del constructor, que le pasa 
                // el OutputStream y la codificación usada.
                OutputStreamWriter oswACliente = new OutputStreamWriter(osACliente, COD_TEXTO);
                // Guardamos lo que salga por este flujo de salida de texto en 
                // un BufferWriter (usamos la primera sobrecarga del constructor,
                // que le pasa el OutputStreamReader). Permitirá escribir línea 
                // a línea con newLine().
                BufferedWriter bwACliente = new BufferedWriter(oswACliente);
                
                String lineaRecibida;
                while ((lineaRecibida = brDeCliente.readLine()) !=null && lineaRecibida.length()>0) {
                    System.out.printf("Línea recibida: %s\n",lineaRecibida);

                    bwACliente.write("#"+lineaRecibida+"#");
                    bwACliente.newLine();
                    bwACliente.flush();
                }
                /*
                // Pongo aquí­ la versión del libro con la creación de socket y 
                // de streams en sentencias try-catch.
                // Amplío un poco para que, en caso de capturarse una excepción 
                // asociada a esos procesos, se imprima la traza de llamadas.
                try (Socket socketComunicacion = socketServidor.accept()) {
                    System.out.printf("Cliente conectado desde %s:%d.\n",socketComunicacion.getInetAddress(), socketComunicacion.getPort());
                    try (InputStream isDeCliente = socketComunicacion.getInputStream();
                         InputStreamReader isrDeCliente = new InputStreamReader(isDeCliente, COD_TEXTO);
                         BufferedReader brDeCliente = new BufferedReader(isrDeCliente);
                         OutputStream osACliente = socketComunicacion.getOutputStream();
                         OutputStreamWriter oswACliente = new OutputStreamWriter(osACliente, COD_TEXTO);
                         BufferedWriter bwACliente = new BufferedWriter(oswACliente)) {
                        String lineaRecibida;
                        while ((lineaRecibida = brDeCliente.readLine()) != null && lineaRecibida.length() > 0) {
                            bwACliente.write("#" + lineaRecibida + "#");
                            bwACliente.newLine();
                            bwACliente.flush();
                        }                                              
                    } catch (Throwable ex) {
                        ex.printStackTrace();                    
                    }
                } catch (Throwable ex) {
                    ex.printStackTrace();                    
                }*/                
                System.out.println("Cliente desconectado.");
            }
        } catch (IOException ex) {
            // Si hay un error de E/S, informamos, imprimimos la traza de llamadas y salimos con cÃ³digo 1. 
            System.out.println("Excepción de E/S");
            ex.printStackTrace();
            System.exit(1);
        }        
    }    
}
