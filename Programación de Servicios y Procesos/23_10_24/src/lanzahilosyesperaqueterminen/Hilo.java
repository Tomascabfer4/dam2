/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package lanzahilosyesperaqueterminen;

import java.util.Random;
import java.util.logging.Level;
import java.util.logging.Logger;

/**
 *
 * @author ez3n0n
 */
public class Hilo implements Runnable{
    private final String nombre;
    Hilo(String nombre){
        this.nombre=nombre;
    }

    @Override
    public void run() {
        System.out.printf("Hola, soy el hilo: %s.\n",this.nombre);
        Random r = new Random();
        for (int i=0;i<5;i++){
            int pausa = 10 + r.nextInt(500-10);
            System.out.printf("Hilo: %s hace pausa de %d ms.\n",this.nombre,pausa);
            try {
                Thread.sleep(pausa);
            } catch (InterruptedException ex) {
                System.out.printf("Hilo %s interrumpido.\n",this.nombre);
            }
        }
        System.out.printf("Hilo %s terminado.\n",this.nombre);
        
    }
    
    
}
