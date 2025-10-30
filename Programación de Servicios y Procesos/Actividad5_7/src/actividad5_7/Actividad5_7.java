
package actividad5_7;

import java.security.Provider;
import java.security.Security;

/**
 *
 * @author ez3n0n
 */
public class Actividad5_7 {

    /**
     * @param args the command line arguments
     */
    public static void main(String[] args) {

        for (Provider p: Security.getProviders()){
            for(Provider.Service serv: p.getServices()){
                /*
                String cadena1, cadena2;
                cadena1=serv.getType();
                cadena2="MessageDigest";
                //if (serv.getType()=="MessageDigest") {
                if (cadena1==cadena2) {
                */
                if (serv.getType().equals("MessageDigest")) {
                    System.out.printf("Proveedor: %s, Algoritmo: %s\n", p.getName(),serv.getAlgorithm());
                }
              
            }
                               
        }
    }
}
