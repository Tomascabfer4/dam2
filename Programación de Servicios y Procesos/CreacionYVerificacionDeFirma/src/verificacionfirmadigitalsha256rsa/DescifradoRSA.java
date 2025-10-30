package verificacionfirmadigitalsha256rsa;

import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.security.InvalidKeyException;
import java.security.KeyFactory;
import java.security.NoSuchAlgorithmException;
import java.security.PublicKey;
import java.security.Signature;
import java.security.spec.InvalidKeySpecException;
import java.security.spec.X509EncodedKeySpec;
import java.util.Base64;

/**
 *
 * @author tomas
 */
public class DescifradoRSA {

    private static final String ALGORITMO_CLAVE_PUB = "RSA";
    private static final String FICH_CLAVE_PUB = "clavepublica.der";

    public static void main(String[] args){
        // Pasamos por parámetro el mensaje original y la firma para verificar
        if (args.length < 2) {
            System.out.println("ERROR: Indicar el mensaje y la firma.");
            return;
        }

        String mensajeOriginal = args[0];  // El mensaje original
        String firmaBase64 = args[1];      // La firma en Base64

        // Obtenemos la clave pública en un array de bytes
        byte[] clavePubCodif;
        try (FileInputStream fisClavePub = new FileInputStream(FICH_CLAVE_PUB)) {
            clavePubCodif = fisClavePub.readAllBytes();
        } catch (FileNotFoundException e) {
            System.out.printf("ERROR: no existe fichero de clave pública %s\n.", FICH_CLAVE_PUB);
            return;
        } catch (IOException e) {
            System.out.printf("ERROR: de E/S leyendo clave de fichero %s\n.", FICH_CLAVE_PUB);
            return;
        }

        try {
            // Cargar la clave pública desde el archivo
            KeyFactory keyFactory = KeyFactory.getInstance(ALGORITMO_CLAVE_PUB);
            X509EncodedKeySpec publicKeySpec = new X509EncodedKeySpec(clavePubCodif);
            PublicKey clavePublica = keyFactory.generatePublic(publicKeySpec);

            // Decodificar la firma de Base64
            byte[] firma = Base64.getDecoder().decode(firmaBase64);

            // Crear un objeto Signature para la verificación
            Signature signature = Signature.getInstance("SHA256withRSA");
            signature.initVerify(clavePublica);
            signature.update(mensajeOriginal.getBytes());

            // Verificar la firma
            boolean esFirmaValida = signature.verify(firma);

            if (esFirmaValida) {
                System.out.println("La firma es válida.");
            } else {
                System.out.println("La firma no es válida.");
            }

        } catch (NoSuchAlgorithmException e) {
            System.out.printf("ERROR: no existe algoritmo de verificación %s.\n", "SHA256withRSA");
        } catch (InvalidKeySpecException e) {
            System.out.printf("ERROR: especificación de clave no válida.\n");
        } catch (InvalidKeyException e) {
            System.out.printf("ERROR: clave pública no válida.\n");
        } catch (Exception e) {
            System.out.printf("ERROR: ocurrió un error en la verificación de la firma.\n");
            e.printStackTrace();
        }
    }
}