/*
  PSPRO. Actividad propuesta 5.10 (pág. 266 Libro Síntesis)
  Crea un programa para generar una clave para el algoritmo DES. Te puedes 
  basar en el programa de ejemplo anterior para 3DES. Consulta la documentación
  para obtener los nombres de algoritmos y de clases que cambian, y verifica 
  que los algoritmos están soportados en el JDK que estás utilizando, con el
  programa realizado para una actividad anterior.
  12.02.25
*/
package actividad5_10;

import java.io.FileOutputStream;
import java.io.IOException;
import java.security.NoSuchAlgorithmException;
import java.security.SecureRandom;
import java.security.spec.InvalidKeySpecException;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import javax.crypto.SecretKeyFactory;
import javax.crypto.spec.DESKeySpec;

public class Actividad5_10 {
  /*
    Se puede comprobar que es similar al ejemplo desarrollado de la pág 265,
    con la única salvedad de que cambiamos el algoritmo de clave simétrica 
    (DES en lugar de 3DES) y el casting para la obtención del KeySpec tiene que 
    tener en cuenta esto. La clave que se genera en este caso es de 64 bits.
  */
  private static final String ALGORITMO_CLAVE_SIMETRICA = "DES";  // DES
  private static final String ALGORITMO_GEN_NUM_ALEAT = "SHA1PRNG";
  private static final String NOM_FICH_CLAVE = "claveDES.raw";
  
  public static void main(String[] args) {
    
    try {
      KeyGenerator genClaves = KeyGenerator.getInstance(ALGORITMO_CLAVE_SIMETRICA);
      
      SecureRandom srand = SecureRandom.getInstance(ALGORITMO_GEN_NUM_ALEAT);
      genClaves.init(srand);
      
      SecretKey clave = genClaves.generateKey();
      System.out.printf("Formato de clave: %s\n", clave.getFormat());
      
      SecretKeyFactory keySpecFactory = SecretKeyFactory.getInstance(ALGORITMO_CLAVE_SIMETRICA);   
      
      DESKeySpec keySpec = (DESKeySpec) keySpecFactory.getKeySpec(clave, DESKeySpec.class);

      byte[] valorClave = keySpec.getKey();
      
      System.out.printf("Longitud de clave: %d bits\n", valorClave.length*8);
      System.out.printf("Valor de la clave: [%s] en fichero %s.\n",
              valorHexadecimal(valorClave), NOM_FICH_CLAVE);
      
      try(FileOutputStream fos = new FileOutputStream(NOM_FICH_CLAVE)) {
        fos.write(valorClave);
      } catch (IOException e) {
        System.out.println("Error de E/S escribiendo clave en fichero");
        e.printStackTrace();
      }
      
    } catch (NoSuchAlgorithmException e) {
      System.out.println("Algoritmo de generación de claves no soportado");
    } catch (InvalidKeySpecException e) {
      e.printStackTrace();
    }    
  }
  
  static String valorHexadecimal(byte[] bytes) {
    String result = "";
    for (byte b : bytes) {
      result += String.format(String.format("%x", b));
    }
    return result;
  }
  
}
