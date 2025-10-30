/*
 PSPRO. Ejemplo pág. 272 Libro Síntesis (Generación de claves RSA)
 Programa para crear un par de claves pública/privada RSA  y guarda cada una en 
 un fichero binario distinto.
 El siguiente programa genera un par de claves pública y privada para RSA de 
 1024 bits, y almacena ambas en ficheros binarios con formatos determinados.
 19.02.25
*/
package generacionparclavesrsa;

import java.io.FileOutputStream;
import java.io.IOException;
import java.security.KeyPair;
import java.security.KeyPairGenerator;
import java.security.NoSuchAlgorithmException;
import java.security.PrivateKey;
import java.security.PublicKey;
import java.security.SecureRandom;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.Base64;

public class GeneracionParClavesRSA {

    private static final String ALGORITMO_CLAVE_PUBLICA = "RSA";
    private static final int TAM_CLAVE  = 1024;
    private static SecureRandom algSeguroGenNumAleat;
    private static final String NOM_FICH_CLAVE_PUBLICA = "clavepublica.der";
    private static final String NOM_FICH_CLAVE_PRIVADA = "claveprivada.pkcs8";

    public static void main(String[] args) {
        try {
            /*
            Se puede mejorar la calidad de las claves generadas utilizando un 
            generador seguro de números aleatorios. Los algoritmos disponibles 
            se indican en el fichero de configuración del JDK java.security, 
            normalmente situado en un directorio conf/security, en la entrada 
            securerandom.strongAlgorithms.
            Si no se especifica ninguno en particular, como en este caso, se 
            elige automáticamente uno de los disponibles.
            */
            algSeguroGenNumAleat = SecureRandom.getInstanceStrong();
            /*
            Se puede generar un par de claves (KeyPair) para el algoritmo RSA 
            con una instancia de la clase generadora KeyPairGenerator creada 
            para ese algoritmo, y obtener las claves pública y privada con 
            getPublic y getPrivate.
            */
            KeyPairGenerator genParClaves = KeyPairGenerator.getInstance(ALGORITMO_CLAVE_PUBLICA);
            genParClaves.initialize(TAM_CLAVE, algSeguroGenNumAleat);            
            KeyPair parclaves = genParClaves.generateKeyPair();
            PublicKey clavePublica = parclaves.getPublic();
            PrivateKey clavePrivada = parclaves.getPrivate();            
            /*
            La clave pública se guarda en un fichero clavepublica.der, con el 
            formato de la estructura SubjectPublicKeyInfo en formato ASN.1, 
            definida en el estándar X.509, y con codificación DER. Para ello, 
            se utiliza la clase codificadora X509EncodedKeySpec.
            Los valores codificados en base 64 como texto se muestran en filas 
            de setenta y seis caracteres como máximo, para mejor legibilidad, 
            y siguiendo convenciones habituales. Para ello, se añade un retorno 
            de carro \n después de cada grupo de setenta y seis caracteres, 
            con replaceAll("(.{76})", "$1\n")
            Nótese el uso de try with resources, que permite el cerrado 
            automático del recurso (fichero binario en este caso).
            */
            try (FileOutputStream fosClavePublica = new FileOutputStream(NOM_FICH_CLAVE_PUBLICA)) {
                X509EncodedKeySpec x509EncodedKeySpec = new X509EncodedKeySpec(
                        clavePublica.getEncoded(), ALGORITMO_CLAVE_PUBLICA);
                fosClavePublica.write(x509EncodedKeySpec.getEncoded());
                System.out.printf(
                        "Clave pública guardada en formato %s en fichero %s:\n%s\n",
                        x509EncodedKeySpec.getFormat(), NOM_FICH_CLAVE_PUBLICA,
                        Base64.getEncoder().encodeToString(
                        x509EncodedKeySpec.getEncoded()).replaceAll("(.{76})", "$1\n"));
            } catch (IOException e) {
                System.out.println("Error de E/S escribiendo clave pública ");
                throw (e);
            }
            /*
            La clave privada se graba en un fichero claveprivada.pkcs8, en 
            formato PKCS#8.
            Para ello, se usa la clase codificadora PKCS8EncodedKeySpec.            
            */
            try (FileOutputStream fosClavePrivada = new FileOutputStream(NOM_FICH_CLAVE_PRIVADA)) {
                PKCS8EncodedKeySpec pkcs8EncodedKeySpec = new PKCS8EncodedKeySpec(
                            clavePrivada.getEncoded(), ALGORITMO_CLAVE_PUBLICA);
                fosClavePrivada.write(pkcs8EncodedKeySpec.getEncoded());
                System.out.printf("Clave privada guardada en formato %s en fichero %s: \n%s\n",
                        pkcs8EncodedKeySpec.getFormat(), NOM_FICH_CLAVE_PRIVADA, Base64.getEncoder().encodeToString(
                        pkcs8EncodedKeySpec.getEncoded()).
                        replaceAll("(.{76})", "$1\n"));
            }catch (IOException e) {
                System.out.println("Error de E/S escribiendo clave privada ");
                throw (e);
            }
            } catch (NoSuchAlgorithmException e) {
                System.out.println("Algoritmo de generación de claves no soportado");
            } catch (IOException e) {
                e.printStackTrace();
            }
        }    
}
