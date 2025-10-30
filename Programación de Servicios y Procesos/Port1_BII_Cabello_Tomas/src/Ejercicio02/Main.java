/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package Ejercicio02;

import java.util.Random;

/**
 *
 * @author tomas
 */
public class Main{
    private static final int NUM_HILOS = 11;
    private static final int MAX_PARTIDAS = 5;
    /**
     * @param args the command line arguments
     */
    public static void main(String[] args) {
        // TODO code application logic here
        Random numAleatorio = new Random();
        int numSecreto = numAleatorio.nextInt(101);
        NumeroOculto juego = new NumeroOculto(numSecreto);
        for (int partida = 1; partida <= MAX_PARTIDAS; partida++) {
            System.out.println("[[Partida: " + partida + ", creado número oculto: " + numSecreto + "]]");
            for (int i = 1; i < NUM_HILOS; i++) {
            Thread th = new Thread(new Hilo(i,juego));
            th.start();
            }
        numSecreto = numAleatorio.nextInt(101);
        juego.nuevaPartida(numSecreto);
        }
    }
}
