/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package hiloscooperantesnosincr;

/**
 *
 * @author ez3n0n
 */
public class Hilo implements Runnable {
    private final Contador cont;
    int numHilo, miParte, miCuenta=0;
    
    public int getMiCuenta(){
        return miCuenta;
    }
    
    Hilo(int numHilo, int miParte, Contador c) {
        this.numHilo = numHilo;
        this.miParte = miParte;
        this.cont = c;
    }
    @Override
    public void run() {
        for (int i=0;i<miParte;i++){
            this.cont.incrementa();
            miCuenta++;
        }
        System.out.printf("Hilo: %d terminado, cuenta: %d \n",numHilo,getMiCuenta());
    }
    
}
