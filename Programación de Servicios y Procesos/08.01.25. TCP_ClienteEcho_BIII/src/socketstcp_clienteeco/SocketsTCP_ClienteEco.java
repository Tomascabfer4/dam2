/*
  Ejemplo de creación de sockets TCP para aplicación de Eco 
  Parte del cliente (pág. 138 libro Sí­ntesis)
 */
package socketstcp_clienteeco;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;
import java.net.UnknownHostException;

public class SocketsTCP_ClienteEco {
    // Codificación por defecto UTF-8
    private final static String COD_TEXTO = "UTF-8";
    //private final static String COD_TEXTO = "ISO-8859-1";
    
    
    public static void main(String[] args) {
        // Para el cliente se deben especificar el nombre del servidor 
        // (localhost si se ejecuta en la misma máquina) y el puerto por 
        // el que escucha(8500)
        // Si no se pasan esos parámetros, salimos con código 1.
        if (args.length <2) {
            System.err.println("ERROR, indicar: host_servidor puerto.");
            System.exit(1);
        }
        // Guardamos los parámetros de nombre del servidor y el puerto
        String nomHost = args[0];
        int numPuerto = Integer.parseInt(args[1]);
        
        // Montamos el socket TCP con el servidor. 
        // La creación de un socket en el cliente puede generar excepciones de 
        // tipo checked (UnknownHostException, IOException), luego las 
        // capturamos con try-catch.
        // Usamos la quinta sobrecarga del constructor en el que especificamos 
        // el nombre del servidor y el puerto
        try (Socket socketComunicacion = new Socket(nomHost, numPuerto)) {
            // OJO!!. En el libro se crean todos los streams de datos entre una 
            // sentencia try, ante posibles excepciones que puedan acontecer. 
            // En realidad, no es necesario dado que las excepciones que pueden 
            // generar esas clases son unchecked, por lo que el compilador 
            // permite no capturarlas como se puede ver en el código modificado 
            // que se presenta aquí­.
            // COMUNICACIÓN DESDE EL CLIENTE AL SERVIDOR:                
            // Creamos el stream de salida binario desde cliente al servidor
            OutputStream osAServidor = socketComunicacion.getOutputStream();
            //Manejamos el stream de salida binario del cliente al servidor con 
            // un OutputStreamWriter (para pasar a texto).
            // Utilizamos la cuarta sobrecarga del constructor, que le pasa el 
            // OutputStream y la codificación usada.
            OutputStreamWriter oswAServidor = new OutputStreamWriter(osAServidor, COD_TEXTO);
            // Guardamos lo que salga por este flujo de salida de texto en un 
            // BufferWriter (usamos la primera sobrecarga del constructor, que 
            // le pasa el OutputStreamReader). Permitirá escribir línea a lí­nea 
            // con newLine().
            BufferedWriter bwAServidor = new BufferedWriter(oswAServidor);
            
            // Además, las nuevas lí­neas que queramos mandar al servidor las 
            // leemos directamente del teclado.
            // Generamos un stream de texto usando la primera sobrecarga, que 
            // le pasa directamente lo que se lee de teclado.            
            InputStreamReader isrStdIn = new InputStreamReader(System.in, COD_TEXTO);
            // Lo metemos en un BufferedReader para poder leer las lí­neas que 
            // se introduzcan
            BufferedReader brStdIn = new BufferedReader(isrStdIn);
            
            // COMUNICACIÓN DESDE EL SERVIDOR AL CLIENTE:                
            // Creamos el stream de entrada binario desde servidor al cliente
            InputStream isDeServidor = socketComunicacion.getInputStream();
            //Manejamos el stream de entrada binario del servidor al cliente 
            // con un InputStreamReader (para pasar a texto).
            // Utilizamos la cuarta sobrecarga del constructor, que le pasa el 
            // InputStream y la codificación usada.
            InputStreamReader isrDeServidor = new InputStreamReader(isDeServidor, COD_TEXTO);
            // Guardamos lo que salga por este flujo de entrada de texto en un 
            // BufferReader (usamos la primera sobrecarga del constructor, que 
            // le pasa el InputStreamReader). Permitirá escribir lí­nea a lí­nea 
            // con newLine().
            BufferedReader brDeServidor = new BufferedReader(isrDeServidor);
            
            // Vamos leyendo líneas y mandándolas hacia el servidor hasta que 
            // se meta una lí­nea vacía.
            String lineaLeida;
            System.out.println("Introducir líneas. Línea vacía para terminar.");
            System.out.println("Línea>");
            while ((lineaLeida = brStdIn.readLine()) != null && lineaLeida.length() > 0) {
                bwAServidor.write(lineaLeida);
                bwAServidor.newLine();
                bwAServidor.flush();
                // En este caso sí­ que mostramos por consola la línea que 
                // devuelve el servidor.
                System.out.println("respuesta: " + brDeServidor.readLine());
                System.out.println("Línea>");
            }            
            
            /* 
            //Versión del libro con captura de excepciones en la creación de 
            //streams.
            
            // Meto la creación de los streams en un try-catch (aunque no es 
            // necesario) para capturar posibles excepciones
            try (OutputStream osAServidor = socketComunicacion.getOutputStream();
                 InputStream isDeServidor = socketComunicacion.getInputStream();
                 InputStreamReader isrDeServidor = new InputStreamReader(isDeServidor, COD_TEXTO);   
                 OutputStreamWriter oswAServidor = new OutputStreamWriter(osAServidor, COD_TEXTO);   
                 BufferedWriter bwAServidor = new BufferedWriter(oswAServidor);
                 BufferedReader brDeServidor = new BufferedReader(isrDeServidor);   
                 InputStreamReader isrStdIn = new InputStreamReader(System.in, COD_TEXTO);
                 BufferedReader brStdIn = new BufferedReader(isrStdIn)) {
                
                String lineaLeida;
                System.out.println("Introducir líneas. Lí­nea vací­a para terminar.");
                System.out.println("Lí­nea>");              
                while ((lineaLeida = brStdIn.readLine()) !=null && lineaLeida.length()>0) {
                    bwAServidor.write(lineaLeida);
                    bwAServidor.newLine();
                    bwAServidor.flush();
                    System.out.println("respuesta: "+brDeServidor.readLine());
                    System.out.println("Lí­nea>");              
                }

            } catch (Throwable ex) {
                ex.printStackTrace();                                
            }*/            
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
