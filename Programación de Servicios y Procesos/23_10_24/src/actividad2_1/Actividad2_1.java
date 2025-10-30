/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package actividad2_1;

/**
 *
 * @author ez3n0n
 */
public class Actividad2_1 {
    public static void main(String[] args) {
        Thread t = Thread.currentThread();
        System.out.println("Información del hilo actual");
        System.out.printf("ID: %s\n", t.getId());
        System.out.printf("Nombre: %s\n", t.getName());
        System.out.printf("Prioridad mínima: %s\n", Thread.MIN_PRIORITY);
        System.out.printf("Prioridad máxima: %s\n", Thread.MAX_PRIORITY);
        System.out.printf("Prioridad normal: %s\n", Thread.NORM_PRIORITY);
        
        System.out.printf("Prioridad: %s\n", t.getPriority());
        System.out.printf("Estado: %s\n", t.getState());
        System.out.printf("De tipo daemon: %s\n", t.isDaemon() ? "Sí":"No");        
    }
    
}
