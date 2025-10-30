/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package lanzahilos;

/**
 *
 * @author ez3n0n
 */
public class LanzaHilos {
    public static void main(String[] args) {
        //Lanzamos los hilos H1 y H2
        Thread h1 = new Thread(new Hilo("H1"));
        Thread h2 = new Thread(new Hilo("H2"));
        h1.start();
        h2.start();
        System.out.println("Hilo principal terminado.");        
    }
    
}
