/*
  PSPRO. Ejemplo pág. 267 Libro Síntesis (Cifrado 3DES)
  El siguiente programa cifra un fichero utilizando el algoritmo 3DES. La clave 
  la obtiene de un fichero clave.raw, cuyo contenido es la clave como una 
  secuencia de bits (se puede usar el generado en el ejemplo 02: generación de 
  clave 3DES)
  El nombre del fichero a cifrar se pasa por parámetro de línea de comandos.
  Se genera un nuevo archivo encriptado, cuyo nombre es igual al del fichero que
  se pasa como parámetro con la extensión .encript.
  12.02.25
*/
package cifrado;

import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.BufferedInputStream;
import java.io.BufferedOutputStream;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.security.InvalidKeyException;
import java.security.spec.InvalidKeySpecException;
import java.security.NoSuchAlgorithmException;
import javax.crypto.SecretKey;
import javax.crypto.SecretKeyFactory;
import javax.crypto.spec.SecretKeySpec;
import javax.crypto.Cipher;
import javax.crypto.BadPaddingException;
import javax.crypto.IllegalBlockSizeException;
import javax.crypto.NoSuchPaddingException;

public class Cifrado3DES {

  private static final String ALGORITMO_CLAVE_SIMETRICA = "DESede";  // 3DES
  private static final String NOM_FICH_CLAVE = "clave3DES.raw";

  public static void main(String[] args) {

    if (args.length < 1) {
      System.out.println("ERROR: Indicar nombre de fichero para cifrar");
      return;
    }

    String nomFich = args[0];

    byte valorClave[];
    // Leo los bytes del fichero que contiene la clave simétrica (uso try with
    // resources para que el fichero se cierre automáticamente cuando no se use)    
    try (FileInputStream fisClave = new FileInputStream(NOM_FICH_CLAVE)) {
      valorClave = fisClave.readAllBytes();
    } catch (FileNotFoundException e) {
      System.out.printf("ERROR: no existe fichero de clave %s\n.", NOM_FICH_CLAVE);
      return;
    } catch (IOException e) {
      System.out.printf("ERROR: de E/S leyendo clave de fichero %s\n.", NOM_FICH_CLAVE);
      return;
    }
    /*Dado que se quiere utilizar como clave un valor binario ya existente, el 
      que se ha leí­do en fisClave, habrá que generar un objeto de clave 
      transparente de clase SecretKeySpec y, a partir de este, uno de clave 
      opaca de clase SecretKey.
      Se utiliza para relacionar ambos la clase SecretKeyFactory.
      Se gestionan las posibles excepciones checked que se pueden generar con 
      el uso de estas clases.
    */
    try {
      SecretKeySpec keySpec = new SecretKeySpec(valorClave, ALGORITMO_CLAVE_SIMETRICA);
      SecretKeyFactory keyFactory = SecretKeyFactory.getInstance(ALGORITMO_CLAVE_SIMETRICA);
      SecretKey clave = keyFactory.generateSecret(keySpec);
      // Se crea un objeto de la clase Cipher para el algoritmo en cuestión. 
      // Para cifrar, se usa el método init con el parámetro Cipher.ENCRYPT_MODE 
      // y con la clave opaca.          
      Cipher cifrado = Cipher.getInstance(ALGORITMO_CLAVE_SIMETRICA);
      cifrado.init(Cipher.ENCRYPT_MODE, clave);
      // Leemos el fichero a encriptar en un FileInputStream que luego metemos 
      // en un BufferedInputStream para utilizar los métodos de lectura de esta 
      // clase.
      // El fichero encriptado lo gestionamos a través  de un FileOutputStream 
      // que se mete en un BufferedOutputStream para utilizar los métodos de 
      // escritura de esta clase.
      // Todo ello capturando las posibles excepciones checked que se generan 
      // con el tratamiento de ficheros binarios.
      try (FileInputStream fis = new FileInputStream(nomFich);
              FileOutputStream fos = new FileOutputStream(nomFich + ".encript");
              BufferedInputStream is = new BufferedInputStream(fis);
              BufferedOutputStream os = new BufferedOutputStream(fos)) {
        // Se puede hacer el cifrado del fichero entero de una vez pasando al 
        // método doFinal todos los bytes del fichero. Pero esto no es 
        // recomendable para ficheros muy grandes.
        // En su lugar, se hace un cifrado por bloques, y el tamño del bloque 
        // se obtiene con el método getBlockSize. Los algoritmos de cifrado 
        // simétricos cifran por bloques, y se cifra cada bloque de manera 
        // independiente. Cada bloque se cifra con el método update, y se 
        // termina con una llamada el método doFinal. 
        // No es necesario pasar a update un número de bytes igual al tamaño 
        // del bloque, ni siquiera siempre el mismo número de bytes. En 
        // cualquier caso, internamente, el algoritmo cifra bloque a bloque. 
        // El fichero cifrado siempre contendrá un número entero de bloques. 
        // Si es necesario, se añaden bytes al final hasta completar el tamaño 
        // de un bloque. Esto se conoce como padding (relleno).           
        byte[] buff = new byte[cifrado.getBlockSize()];
        while (is.read(buff) != -1) {
          os.write(cifrado.update(buff));
        }
        os.write(cifrado.doFinal());
        System.out.printf("Cifrado 3DES del fichero %s en el fichero %s.encript completado\n",nomFich,nomFich);        
      }
    } catch (NoSuchAlgorithmException e) {
      System.out.printf("No existe algoritmo de cifrado %s.\n", ALGORITMO_CLAVE_SIMETRICA);
    } catch (NoSuchPaddingException e) {
      e.printStackTrace();
    } catch (InvalidKeySpecException e) {
      System.out.println("Especificación de clave no válida.");
      e.printStackTrace();
    } catch (InvalidKeyException e) {
      System.out.println("Clave no válida.");
      e.printStackTrace();
    } catch (IllegalBlockSizeException e) {
      System.out.println("Tamaño de bloque no válido.");
      e.printStackTrace();
    } catch (BadPaddingException e) {
      System.out.println("Excepción con relleno.");
      e.printStackTrace();
    } catch (IOException e) {
      System.out.println("ERROR: de E/S encriptando fichero");
      e.printStackTrace();
    }
  }
}
