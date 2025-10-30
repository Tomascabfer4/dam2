/*
 * 05.03.25. Modificación Cliente ECO para incorporar SSL (Libro Síntesis pág. 288)
 */
package jsse_clienteeco;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.net.UnknownHostException;
import javax.net.ssl.SSLSocketFactory;

/**
 *
 * @author eZ3n0n
 */
public class JSSE_ClienteEco {
    // Codificación por defecto UTF-8
    private final static String COD_TEXTO = "UTF-8";
    //private final static String COD_TEXTO = "ISO-8859-1";
    
    
    public static void main(String[] args) {                        
        // Para el cliente se deben especificar el nombre del servidor 
        // (localhost) y el puerto por el que escucha(8500)
        // Si no se pasan esos parámetros, salimos con código 1.
        if (args.length <2) {
            System.err.println("ERROR, indicar: host_servidor puerto.");
            System.exit(1);
        }
        // Guardamos los parámetros de nombre del servidor y el puerto
        String nomHost = args[0];
        int numPuerto = Integer.parseInt(args[1]);
        // Configuramos a nivel de sistema la propiedad que apunta al keystore 
        // que contiene el certificado de confianza del servidor con el que nos 
        // comunicamos (básicamente, la clave pública de ese servidor firmada 
        // por el cliente)
        // En la carpeta del proyecto debe estar el keystoreClienteCertConf, que
        // contiene el certificado del servidor en el que se ha confiado
        // (la password es la que configuramos en su creación:inca2025)
        System.setProperty("javax.net.ssl.trustStore", "keystoreClienteCertConf");
        System.setProperty("javax.net.ssl.trustStorePassword", "inca.2025");
        
        // Montamos el socket TCP con el servidor usando SSL. 
        // La creación de un socket en el cliente puede generar excepciones de 
        // tipo checked (UnknownHostException, IOException), luego las capturamos 
        // con try-catch.
        // Generamos el socket SSL a través del uso de una factoría.
        SSLSocketFactory sfactSSL = (SSLSocketFactory) SSLSocketFactory.getDefault();
        
        try (Socket socketComunicacion = sfactSSL.createSocket(nomHost,numPuerto)) {            
            System.out.println("Conectado a servidor.");

            // Meto la creación de los streams en un try-catch (aunque no es 
            // necesario) para capturar posibles excepciones
            try (OutputStream osAServidor = socketComunicacion.getOutputStream();
                 InputStream isDeServidor = socketComunicacion.getInputStream();
                 InputStreamReader isrDeServidor = new InputStreamReader(isDeServidor, COD_TEXTO);   
                 OutputStreamWriter oswAServidor = new OutputStreamWriter(osAServidor, COD_TEXTO);   
                 BufferedWriter bwAServidor = new BufferedWriter(oswAServidor);
                 BufferedReader brDeServidor = new BufferedReader(isrDeServidor);   
                 InputStreamReader isrStdIn = new InputStreamReader(System.in,COD_TEXTO);
                 BufferedReader brStdIn = new BufferedReader(isrStdIn)) {
                
                String lineaLeida;
                System.out.println("Introducir líneas. Línea vacía para terminar.");
                System.out.println("Línea>");              
                while ((lineaLeida = brStdIn.readLine()) !=null && lineaLeida.length()>0) {
                    bwAServidor.write(lineaLeida);
                    bwAServidor.newLine();
                    bwAServidor.flush();
                    System.out.println("respuesta: "+brDeServidor.readLine());
                    System.out.println("Línea>");              
                }
            } catch (Throwable ex) {
                ex.printStackTrace();                                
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
