
package actividad2_6;

/**
 *
 * @author ez3n0n
 */
public class Hilo implements Runnable {
    Contadores cont;
    int numHilo, miParte, miCuenta=0;
    
    public int getMiCuenta(){
        return miCuenta;
    }
    
    Hilo(int numHilo, int miParte, Contadores c) {
        this.numHilo = numHilo;
        this.miParte = miParte;
        this.cont = c;
    }
    @Override
    public void run() {
        for (int i=0;i<miParte;i++){
            this.cont.incrementar1();
            miCuenta++;
        }
        for (int i=0;i<miParte;i++){
            this.cont.incrementar2();
            miCuenta++;
        }

        System.out.printf("Hilo: %d terminado, cuenta: %d \n",numHilo,getMiCuenta());
    }
    
}
