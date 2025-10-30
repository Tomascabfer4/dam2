/*
 PSPRO. Ejemplo pág. 265 Libro Síntesis (Generación de clave simétrica 3DES)
 El siguiente programa genera una clave para el algoritmo 3DES y la graba en un 
 fichero de nomre clave.raw. Se ha elegido la extensión .raw porque el fichero 
 solo contiene la clave como una secuencia de bits, sin más. Cualquiera que 
 tenga acceso a este fichero tendrá acceso a la clave privada y será capaz no 
 solo de cifrar, sino también de descifrar ficheros. Esto puede parecer un 
 inconveniente, pero depende del entorno en el que se ejecute este programa, y 
 de los permisos que se requieran para ejecutar este programa y para acceder al 
 fichero.
 Se ha ilustrado en este programa de ejemplo la forma de utilizar un generador 
 seguro de números aleatorios para generar los números aleatorios que utliza el 
 algoritmo de generación de claves. Se entiende que cumple unos requisitos de 
 calidad que lo hacen apropiado para su uso en criptografía. En este programa 
 de ejemplo se usa uno de ellos: el algoritmo SHA1PRNG. Este utiliza el 
 algoritmo de hash SHA-1 para aumentar la variabilidad de los números. Pero 
 hay otros, cada uno con sus características, ventajas e inconvenientes.
 Se usa el mismo método que en un programa anterior, valorHexadecimal, para 
 mostrar el valor de la clave en hexadecimal. El valor de la clave se escribe 
 en binario en un fichero clave.raw. Se puede comprobar, una vez generado, que 
 tiene un tamaño de 192/8 = 24 bytes. 3DES utiliza claves de 168 bits 
 más 24 para verificación.
 12.02.25
*/
package generacionclavesimetrica3des;

import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.security.NoSuchAlgorithmException;
import java.security.SecureRandom;
import java.security.spec.InvalidKeySpecException;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import javax.crypto.SecretKeyFactory;
import javax.crypto.spec.DESedeKeySpec;

/**
 *
 * @author chthulu
 */
public class GeneracionClaveSimetrica3DES {
    // Se especifica en constantes el algoritmo a usar para generar la clave 
    // (3DES), el algoritmo de generación de números aleatorios (SHA1PRNG) y el 
    // fichero en el que se guarda la clave. 
    private static final String ALGORITMO_CLAVE_SIMETRICA = "DESede";  //3DES
    private static final String ALGORITMO_GEN_NUM_ALEAT = "SHA1PRNG";  
    private static final String NOM_FICH_CLAVE = "clave3DES.raw";  
    
    public static void main(String[] args) {
        // Excepciones a considerar:
        // - NoSuchAlgorithmException: cuando se crea un KeyGenerator, en caso 
        //   de que el algoritmo que se especifica no se soporte, se genera esta 
        //   excepción, que es checked -> estamos obligados a tratarla o 
        //   propagarla.
        // - InvalidKeySpecException: Cuando obtenemos un keySpec a partir de 
        //   la factoría correspondiente se puede generar esta excepción 
        //   (también checked), que hay que tratar.
        try {
            // Crearemos la clave simétrica a través de un objeto KeyGenerator 
            // que se crea especificando el algoritmo que se usará (3DES en este 
            // caso)
            KeyGenerator genClaves = KeyGenerator.getInstance(ALGORITMO_CLAVE_SIMETRICA);
            // Usamos el algoritmo SHA1PRGN para generar números aleatorios:
            // Creamos un objeto SecureRamdon con el algoritmo especificado y 
            // se lo pasamos al objeto anterior KeyGenerator para que lo use en 
            // la generación de claves.
            SecureRandom srand = SecureRandom.getInstance(ALGORITMO_GEN_NUM_ALEAT);
            genClaves.init(srand);
            // Se genera la clave simétrica usando el método generateKey de la 
            // clase opaca SecretKey (no tiene métodos para acceder a los 
            // atributos de la clase)
            SecretKey clave = genClaves.generateKey();
            System.out.printf("Formato de clave: %s\n", clave.getFormat());
            // Para poder acceder al valor de la clave generada, debemos hacer 
            // uso de la clase SecretKeyFactory, que sirve como enlace entre la 
            // clase opaca SecretKey y la clase transparente KeySpec (para el 
            // tipo de algoritmo concreto), que es la que usaremos para obtener 
            // la clave.
            // Creamos una instancia de SecretKeyFactory y utilizamos el 
            // método getKeySpec de la misma para obtener el KeySpec del 
            // algoritmo (en este caso DESede). Es necesario hacer un casting
            // a la clase concreta de KeySpec.
            SecretKeyFactory keySpecFactory = SecretKeyFactory.getInstance(ALGORITMO_CLAVE_SIMETRICA);
            DESedeKeySpec keySpec = (DESedeKeySpec) keySpecFactory.getKeySpec(clave, DESedeKeySpec.class);
            // Usamos métodos del KeySpec obtenido para datos de la clave 
            // (longitud y valor)
            byte[] valorClave = keySpec.getKey();
            System.out.printf("Longitud de la clave: %d bits\n", valorClave.length*8);
            System.out.printf("Valor de la clave: [%s] en fichero %s", 
                              valorHexadecimal(valorClave), NOM_FICH_CLAVE);
            // Volcamos  la clave generada al fichero binario clave.raw, 
            // gestionando la posible excepción de FileNotFoundExcepcion 
            // (checked). Como también usaremos el método write de un 
            // FileOutputStream que puede generar una excepción IOException, 
            // padre de la anterior, capturamos solo esta.
            // Lo hacemos usando un try with resources, que asegura que al 
            // final el fichero se cierra.
            try(FileOutputStream fos = new FileOutputStream(NOM_FICH_CLAVE)) {
               fos.write(valorClave);
            } catch (IOException e) {
                e.printStackTrace();
            }                
        } catch (NoSuchAlgorithmException e) {
            System.out.println("Algoritmo de generación de claves no soportado");
        } catch (InvalidKeySpecException e) {
            e.printStackTrace();
        }
                
    }
    static String valorHexadecimal(byte[] bytes){
        String result = "";
        for (byte b: bytes) {
            result += String.format(String.format("%x", b));
        }
        return result;
    }
    
    
}
