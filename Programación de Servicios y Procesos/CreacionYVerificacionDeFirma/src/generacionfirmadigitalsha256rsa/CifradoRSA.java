package generacionfirmadigitalsha256rsa;

import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.security.*;
import java.security.spec.InvalidKeySpecException;
import java.security.spec.PKCS8EncodedKeySpec;
import java.util.Base64;
import javax.crypto.*;

public class CifradoRSA {
    private static final String ALGORITMO_CLAVE_PRIV = "RSA";
    private static final String FICH_CLAVE_PRIV = "claveprivada.pkcs8";
    private static final String FICHERO_FIRMA = "prueba.txt.firma";

    public static void main(String[] args) {
        if (args.length < 1) {
            System.out.println("ERROR: indicar texto a firmar");
            return;
        }
        
        // Unir argumentos en una sola cadena
        StringBuilder cadena = new StringBuilder(args[0]);
        for (int i = 1; i < args.length; i++) {
            cadena.append(" ").append(args[i]);
        }

        try {
            // Calcular hash SHA-256
            MessageDigest md = MessageDigest.getInstance("SHA-256");
            byte[] hash = md.digest(cadena.toString().getBytes(StandardCharsets.UTF_8));
            System.out.printf("Cadena: [%s]\nHash SHA-256: [%s]\n", cadena, valorHexadecimal(hash));

            // Leer clave privada desde archivo
            byte[] clavePrivCodif;
            try (FileInputStream fisClavePriv = new FileInputStream(FICH_CLAVE_PRIV)) {
                clavePrivCodif = fisClavePriv.readAllBytes();
            }

            // Cargar clave privada
            KeyFactory keyFactory = KeyFactory.getInstance(ALGORITMO_CLAVE_PRIV);
            PKCS8EncodedKeySpec privateKeySpec = new PKCS8EncodedKeySpec(clavePrivCodif);
            PrivateKey clavePrivada = keyFactory.generatePrivate(privateKeySpec);

            // Cifrar el hash con la clave privada
            Cipher cifrado = Cipher.getInstance(ALGORITMO_CLAVE_PRIV);
            cifrado.init(Cipher.ENCRYPT_MODE, clavePrivada);
            byte[] hashCifrado = cifrado.doFinal(hash);
            String hashCifradoBase64 = Base64.getEncoder().encodeToString(hashCifrado);
            
            System.out.printf("Texto cifrado en Base64:\n%s\n", hashCifradoBase64);
            
            // Guardar la firma en un archivo
            try (FileOutputStream fos = new FileOutputStream(FICHERO_FIRMA)) {
                fos.write(hashCifradoBase64.getBytes(StandardCharsets.UTF_8));
            }
            System.out.println("Firma guardada en " + FICHERO_FIRMA);
            
        } catch (NoSuchAlgorithmException | InvalidKeySpecException |
                 NoSuchPaddingException | InvalidKeyException |
                 IllegalBlockSizeException | BadPaddingException |
                 IOException e) {
            System.err.println("ERROR: " + e.getMessage());
        }
    }

    static String valorHexadecimal(byte[] bytes) {
        StringBuilder result = new StringBuilder();
        for (byte b : bytes) {
            result.append(String.format("%02x", b));
        }
        return result.toString();
    }
}
