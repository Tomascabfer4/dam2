/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package descifradorsa;

import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.io.UnsupportedEncodingException;
import java.security.InvalidKeyException;
import java.security.KeyFactory;
import java.security.NoSuchAlgorithmException;
import java.security.PrivateKey;
import java.security.spec.InvalidKeySpecException;
import java.security.spec.PKCS8EncodedKeySpec;
import java.util.Base64;
import javax.crypto.BadPaddingException;
import javax.crypto.Cipher;
import javax.crypto.IllegalBlockSizeException;
import javax.crypto.NoSuchPaddingException;

/**
 *
 * @author tomas
 */
public class DescifradoRSA {

    /**
     * @param args the command line arguments
     */
    private static final String ALGORITMO_CLAVE_PRIV = "RSA";
    private static final String FICH_CLAVE_PRIV = "claveprivada.pkcs8";
    
    public static void main(String[] args){
        // Pasamos por parámetro el texto a cifrar. Lo almacenamos en un String.
        if (args.length <1) {
            System.out.println("ERROR: indicar texto cifrado");
            return;
        }
        String textoCifrado = args[0];   
        
        // Obtenemos la clave pública en un array de bytes.
        // Usamos try catch with resources para que se cierre el fichero.
        byte clavePrivCodif[];
        try (FileInputStream fisClavePriv = new FileInputStream(FICH_CLAVE_PRIV)) {
            clavePrivCodif = fisClavePriv.readAllBytes();
        } catch (FileNotFoundException e) {
            System.out.printf("ERROR: no existe fichero de clave privada %s\n.", FICH_CLAVE_PRIV);
            return;
        } catch (IOException e) {
            System.out.printf("ERROR: de E/S leyendo clave de fichero %s\n.", FICH_CLAVE_PRIV);
            return;
        }    
        
        // Ciframos con la clave pública
        // Usamos KeyFactory como clase que enlaza la clase opaca PublicKey 
        // con la clase transparente KeySpec
        KeyFactory keyFactory;
        try {
            keyFactory = KeyFactory.getInstance(ALGORITMO_CLAVE_PRIV);
            PKCS8EncodedKeySpec privateKeySpec = new PKCS8EncodedKeySpec(clavePrivCodif);
            PrivateKey clavePrivada = keyFactory.generatePrivate(privateKeySpec);
            // Obtenemos la codificación UTF-8 del texto a encriptar pasado 
            // como parámetro.
            byte[] mensajeCifrado = Base64.getDecoder().decode(textoCifrado);
            // Ciframos usando la clave pública. El resultado cifrado se 
            // codifica en base 64 para mejor legibilidad. Nótese que la forma 
            // de cifrar es similar a la que usamos con clave privada.
            Cipher cifrado = Cipher.getInstance(ALGORITMO_CLAVE_PRIV);
            cifrado.init(Cipher.DECRYPT_MODE, clavePrivada);
            // En este caso ciframos directamente todo el bloque de bytes, en 
            // lugar de ir cogiendo de bloque en bloque como hacíamos en la 
            // criptografí­a simétrica.
            // La criptografía de clave pública no se suele utilizar para 
            // cifrar mensajes o secuencias de bytes muy largas (para eso se 
            // usa la simétrica, que es más eficiente). De ahí­ que este ejemplo 
            // pasemos una cadena corta a través de la lí­nea de comandos, y no 
            // un fichero. Y de ahí­ que podamos llamar a doFinal para pasarle 
            // enteramente el bloque a cifrar (en la criptografí­a simétrica
            // lo hací­amos bloque a bloque con el método getBlockSize y 
            // finalmente con doFinal)
            byte[] mensajeDescifrado = cifrado.doFinal(mensajeCifrado);
            // Codificamos ahora el resultado en Base64 para mayor legibilidad,
            // añadiendo un retorno de carro cada bloque de 76 caracteres. El
            // resultado lo usaremos luego como parámetro para descifrar.
            System.out.printf("Texto cifrado codificado en base 64 como texto:\n%s\n",
                    new String(mensajeDescifrado,"UTF-8"));    

            // OJO!! Al cifrar no debemos presentar la información cifrada 
            // separando bloques de 76 caracteres Base64, porque al pasarlo 
            // así como parámetro para el descifrado da una excepción de relleno.
            // Dejarlo tal y como viene en el libro a ver si se dan cuenta de 
            // esto. La solución sería: No meter retorno cada 76 caracteres 
            // porque luego da un problema de relleno al descifrar.            
            //System.out.printf("Texto cifrado codificado en base 64 como texto:\n%s\n",
            //        Base64.getEncoder().encodeToString(mensajeCifrado));                                    
           
        } catch (NoSuchAlgorithmException e) {
            System.out.printf("ERROR: no existe algoritmo de cifrado %s.\n", ALGORITMO_CLAVE_PRIV);            
        } catch (InvalidKeySpecException e) {
            System.out.printf("ERROR: especificación de clave no válida.", FICH_CLAVE_PRIV);            
        } catch (UnsupportedEncodingException ex) {
            System.out.printf("ERROR: codificación de caracteres UTF-8 no soportada.");            
        } catch (NoSuchPaddingException ex) {
            System.out.printf("Excepción con relleno.");            
        } catch (InvalidKeyException ex) {
            System.out.printf("Clave no válida.");            
        } catch (IllegalBlockSizeException ex) {
            System.out.printf("Tamaño de bloque no válido.");            
        } catch (BadPaddingException ex) {
            System.out.printf("Excepción con relleno.");            
        }                
    }
}
