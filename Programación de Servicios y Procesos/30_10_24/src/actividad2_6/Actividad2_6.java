package actividad2_6;

import java.util.logging.Level;
import java.util.logging.Logger;

/**
 *
 * @author ez3n0n
 */
public class Actividad2_6 {
    private static final int NUM_HILOS=10;
    private static final int CUENTA_TOTAL=100000000;
    
    public static void main(String[] args) {
        Contadores c = new Contadores();
        Thread[] hilos = new Thread[NUM_HILOS];
        for (int i=0; i<NUM_HILOS; i++){
            Thread th = new Thread(new Hilo(i,CUENTA_TOTAL/NUM_HILOS,c));
            th.start();
            hilos[i] = th;                        
        }
        
        for (Thread h: hilos) {
            try {
                h.join();
            } catch (InterruptedException ex) {
                
            }
        }
        System.out.printf("Valor final contador1: %s\n", c.getContador1());
        System.out.printf("Valor final contador2: %s\n", c.getContador2());

    }
    
    
}
