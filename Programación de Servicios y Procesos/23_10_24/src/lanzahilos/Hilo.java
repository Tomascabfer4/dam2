/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package lanzahilos;

/**
 *
 * @author ez3n0n
 */
public class Hilo implements Runnable {
    // Atributo de la clase: identificador del hilo
    private final String nombre;
    // Constructor de la clase, al que se le pasa el identificador del hilo
    Hilo(String nombre) {
        this.nombre = nombre;
    }

    @Override
    public void run() {
       // Muestra información sobre el hilo cuando se lanza.
        System.out.printf("Hola, soy el hilo: %s.\n", this.nombre);
        System.out.printf("Hilo %s. terminado.\n", this.nombre);        
    }
    
}
