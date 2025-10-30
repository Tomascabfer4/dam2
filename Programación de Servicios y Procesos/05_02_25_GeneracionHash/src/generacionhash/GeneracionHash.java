// PSPRO. Generación de hash (ejemplo pág. 261 libro Síntesis)
package generacionhash;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/**
 * Programa que realiza el hash SHA-2 de 256 bits de una cadena de caracteres 
 * introducida como parámetro 
 * @author eZ3n0n
 * @since 05.02.25
 */

public class GeneracionHash {
    public static void main(String[] args){
        if (args.length<1) {
            System.out.println("Introducir cadena de caracteres para calcular hash");
            return;
        }
        String cadena = args[0];
        // Como hemos pasado la cadena por argumentos, cogemos todas las posibles
        // palabras de la misma.
        for (int i = 1; i < args.length; i++) {
            cadena += " "+args[i];
        }
        MessageDigest md;
        try {
            // Obtenemos un array de bytes a partir de la cadena.          
            //byte[] bytes = cadena.getBytes();
            // IMPORTANTE: Estuve media hora porque los hashes no coincidían con los
            // que dan aplicacione en línea o comandos de Linux. 
            // Aplicación en línea:
            // https://es.infobyip.com/hashcalculator.php
            // SOLUCIÓN:
            // La codificación por defecto de getBytes() puede no ser la esperada.
            // Si la cadena "Prueba de función resumen SHA-256" usa caracteres 
            // especiales (ó y ñ), su representación en bytes varía según la 
            // codificación.
            // La solución es especificar explícitamente StandardCharsets.UTF_8 
            // para garantizar la misma codificación en todos los sistemas.            
            byte[] bytes = cadena.getBytes(StandardCharsets.UTF_8); // UTF-8 explícito
            // Creamos un objeto de la clase MessageDigest con el método estático
            // getInstance() de la misma clase, especificando el nombre del
            // algoritmo. Opcionalmente, se puede especificar el nombre del
            // proveedor.
            md = MessageDigest.getInstance("MD5");
            // Se añaden datos con el método update(). Se puede añadir un byte
            // o un array de tipo byte[]. Esto se puede hacer repetidamente
            // para ir añadiendo nuevos datos.
            md.update(bytes);
            // Se obtiene el valor de hash con el método digest().
            byte[] hash = md.digest();
            System.out.printf("Longitud del hash: [%d] bytes\n",hash.length);
            System.out.printf("Cadena: [%s]\nHash MD5: [%s]\n",cadena,valorHexadecimal(hash));
            // Si se quisiera calcular un nuevo hash con el mismo algoritmo, 
            // se invocaría el método reset().
            md.reset();
            cadena="Otra prueba distinta con MD5";
            //bytes = cadena.getBytes();
            bytes = cadena.getBytes(StandardCharsets.UTF_8);
            md.update(bytes);
            hash = md.digest();
            System.out.printf("Longitud del hash: [%d] bytes\n",md.getDigestLength());
            System.out.printf("Cadena: [%s]\nHash MD5: [%s]\n",cadena,valorHexadecimal(hash));
            // Creamos ahora otras instancias para usar otros algoritmos de hash
            // Con SHA-256, que realmente se corresponde con SHA-2 de 256 bits.            
            // Ahora no es necesario invocar el reset() porque la instancia
            // es nueva.
            md = MessageDigest.getInstance("SHA-256");
            cadena = "Prueba de función resumen SHA-256";
            //bytes = cadena.getBytes();
            bytes = cadena.getBytes(StandardCharsets.UTF_8);
            md.update(bytes);
            hash = md.digest();
            System.out.printf("Algoritmo: [%s]\n",md.getAlgorithm());            
            System.out.printf("Longitud del hash: [%d] bytes\n",hash.length);
            System.out.printf("Cadena: [%s]\nHash SHA-256: [%s]\n",cadena,valorHexadecimal(hash));
            // Con SHA3-256, que se corresponde con SHA-3 de 256 bits.
            md = MessageDigest.getInstance("SHA3-256");
            cadena = "Prueba de función resumen SHA-256";
            //bytes = cadena.getBytes();
            bytes = cadena.getBytes(StandardCharsets.UTF_8);
            md.update(bytes);
            hash = md.digest();            
            System.out.printf("Algoritmo: [%s]\n",md.getAlgorithm());            
            System.out.printf("Longitud del hash: [%d] bytes\n",hash.length);            
            System.out.printf("Cadena: [%s]\nHash SHA3-256: [%s]\n",cadena,valorHexadecimal(hash));                                               
        } catch (NoSuchAlgorithmException e) {
            System.out.println("No disponible algoritmo de hash");
        }
    }
    // Imprime el conjunto de bytes del hash en valor hexadecimal    
    static String valorHexadecimal(byte[] bytes){
        String result = "";
        //int contador=0;
        for (byte b: bytes) {
            //result += String.format(String.format("%02X", b));
            result += String.format(String.format("%x", b));
            //contador++;
        }
        //System.out.printf("Bytes contados: [%d]\n",contador);                    
        return result;
    }    
}
