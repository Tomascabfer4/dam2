/*
 * 05.03.25. Modificación Servidor ECO para incorporar SSL (Libro Síntesis pág. 288)
 */
package jsee_servidoreco;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;
import javax.net.ssl.SSLServerSocketFactory;

/**
 *
 * @author eZ3n0n
 */
public class JSSE_ServidorEco {
    // Codificación por defecto UTF-8
    private final static String COD_TEXTO = "UTF-8";
    // Nótese que, al contrario que con los datagramas UDP, no tenemos 
    // tamaño máximo.    
    
    public static void main(String[] args) {
                        
        // El servidor deberá escuchar al menos por un puerto (se pasa en args).
        // En este ejemplo le paso el 8500 Si no se pasa el parámetro, salimos 
        // con código 1.
        if (args.length <1) {
            System.err.println("ERROR, indicar: puerto.");
            System.exit(1);
        }
        int numPuerto = Integer.parseInt(args[0]);
        // Configuramos a nivel de sistema la propiedad que apunta al keystore 
        // que contiene el certificado del servidor.
        // En la carpeta del proyecto debe estar el keystoreServidor (la password 
        // es la que configuramos en su creación: inca2025)
        
        System.setProperty("javax.net.ssl.keyStore", "keystoreServidor");
        System.setProperty("javax.net.ssl.keyStorePassword", "inca.2025");

        // Montamos el socket TCP escuchando por el puerto que se haya pasado. 
        // La creación de un socket en el servidor puede generar excepciones de 
        // tipo checked (IOException), 
        // luego las capturamos con try-catch.
        // Generamos el socket SSL a través del uso de una factorí­a.
        SSLServerSocketFactory sfactSSL = (SSLServerSocketFactory) SSLServerSocketFactory.getDefault();
        try (ServerSocket socketServidor = sfactSSL.createServerSocket(numPuerto)) {

            // Informamos de que se ha abierto el socket por el puerto correspondiente.
            System.out.printf("Creado socket de servidor en puerto %d. Esperando conexión de clientes. \n", numPuerto);
            
            // El servidor se pone a escuchar indefinidamente conexiones de los clientes por el puerto establecido.
            while (true) {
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
                }
                
                System.out.println("Cliente desconectado.");
            }            
        } catch (IOException ex) {
            // Si hay un error de E/S, informamos, imprimimos la traza de 
            // llamadas y salimos con código 1. 
            System.out.println("Excepción de E/S");
            ex.printStackTrace();
            System.exit(1);
        }        
    }    
}
