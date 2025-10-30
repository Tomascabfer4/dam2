/*
  22.01.25. Ejemplo pág. 188 del libro. 
  Por ejemplo, podemos conectarnos a un servidor FTP público:
  Servidor: ftp.rediris.es 
*/

package listaficherosftp;

import java.io.IOException;
import java.net.SocketException;
import org.apache.commons.net.ftp.FTPClient;
import org.apache.commons.net.ftp.FTPReply;
import org.apache.commons.net.ftp.FTPFile;
import org.apache.commons.net.ftp.FTP;
import org.apache.commons.net.ftp.FTPClientConfig;

public class ListaFicherosFTP {
    public static void main(String[] args) {
        // Al menos hay que especificar el servidor FTP al que conectarnos
        if (args.length < 1) {
            System.out.println("ERROR: indicar como parámetros:");
            System.out.println("servidor usuario(opcional) contraseña(opcional)");
            System.exit(1);
        }
        String servidorFTP = args[0];
        // Por defecto, el acceso será anónimo
        String usuario = "anonymous", password = "";
        // Si hay al menos dos parámetros, el segundo será el usuario
        if (args.length >= 2) {
            usuario = args[1];
        }
        // Si hay al menos 3 parámetros, el tercero será la password
        if (args.length >= 3) {
            password = args[2];
        }
        // Usamos la clase FTPClient de Apache Commons Net para gestionar la 
        // conexión.
        FTPClient clienteFTP = new FTPClient();
        // La codificación que funciona para el intercambio de tildes en los 
        // flujos con el servidor es UTF-8. La podemos establecer así.
        clienteFTP.setControlEncoding("UTF-8");
        // La conexión puede dar lugar a excepciones de tipo SocketException, 
        // que son checked, luego hay que tratarlas o propagarlas.
        try {
            // Se conecta con el servidor
            clienteFTP.connect(servidorFTP);
            // Se obtiene el código de respuesta del mismo
            int codResp = clienteFTP.getReplyCode();
            // Si es un código negativo (4xy o 5xy), se informa de conexión 
            // rechazada y se muestra el código saliendo con estado 2 (errores).
            if (!FTPReply.isPositiveCompletion(codResp)) {
                System.out.printf("ERROR: Conexión rechazada con código de respuesta %d.\n", codResp);
                System.exit(2);
            }
            // Si la respuesta es positiva, establecemos el modo de conexión 
            // como pasivo y el tipo de transferencia binario
            clienteFTP.enterLocalPassiveMode();
            clienteFTP.setFileType(FTP.BINARY_FILE_TYPE);
            // Intentamos la autenticación (por defecto anónima; si se han 
            // pasado credenciales autenticada).
            if (usuario != null && password != null) {
                boolean loginOK = clienteFTP.login(usuario, password);
                if (loginOK) {
                    System.out.printf("INFO: Login con usuario %s realizado.\n", usuario);
                } else {
                    // Si no hay conexión, salimos sin continuar.
                    System.out.printf("ERROR: Login con usuario %s rechazado.\n", usuario);
                    return;
                }
            }
            // Si se ha establecido conexión, se reproduce el mensaje de 
            // bienvenida del servidor y se informa del directorio en el que 
            // estamos
            System.out.printf("INFO: Conexión establecida, mensaje de bienvenida del servidor:\n====\n%s====\n", clienteFTP.getReplyString());
            System.out.printf("INFO: Directorio actual en servidor: %s.\n", clienteFTP.printWorkingDirectory());

            System.out.println("------ Contenidos: INICIO ------");
            // Guardamos en un array de ficheros FTP la lista que nos devuelve 
            // el método listFiles() de FTPClient
            FTPFile[] fichServ = clienteFTP.listFiles();
            // For each para ir mostrando la información de todos los ficheros 
            // que cuelgan del directorio en el que estamos. Si son directorios 
            // añadimos al final / para distinguirlos de ficheros. Si son 
            // enlaces, añadimos -> y el fichero real al que apuntan.
            for (FTPFile f : fichServ) {
                String infoAdicFich = "";
                if (f.getType() == FTPFile.DIRECTORY_TYPE) {
                    infoAdicFich = "/";
                } else if (f.getType() == FTPFile.SYMBOLIC_LINK_TYPE) {
                    infoAdicFich = " -> " + f.getLink();
                }
                System.out.printf("%s%s\n", f.getName(), infoAdicFich);
            }
            System.out.println("------ Contenidos recursivos del servidor: FIN ---------");
        } catch (IOException e) {
            System.out.println("ERROR: conectando al servidor");
            e.printStackTrace();
            return;
        } 
        finally {
            // En el bloque finally cerramos la conexión en caso de que 
            // estuviese abierta.
            if (clienteFTP != null) {
                try {
                    clienteFTP.disconnect();
                    System.out.println("INFO: conexión cerrada.");
                } catch (IOException e) {
                    System.out.println("AVISO: no se pudo cerrar la conexión.");
                }
            }
        }
    }
}
