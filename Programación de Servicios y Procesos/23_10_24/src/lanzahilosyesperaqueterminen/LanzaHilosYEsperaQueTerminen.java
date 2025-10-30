/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package lanzahilosyesperaqueterminen;

import java.util.logging.Level;
import java.util.logging.Logger;

/**
 *
 * @author ez3n0n
 */
public class LanzaHilosYEsperaQueTerminen {
    public static void main(String[] args) {
        Thread h1 = new Thread(new Hilo("H1"));
        Thread h2 = new Thread(new Hilo("H2"));
        h1.start();
        h2.start();
        /*
        try {
            h1.join();
            h2.join();
        } catch (InterruptedException ex) {
            System.out.println("Hilo principal interrumpido.");            
        }
*/
        System.out.println("Hilo principal terminado.");
    }
}
