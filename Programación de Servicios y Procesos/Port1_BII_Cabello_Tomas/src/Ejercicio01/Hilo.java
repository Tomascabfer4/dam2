/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package Ejercicio01;

/**
 *
 * @author tomas
 */

import java.util.Random;
public class Hilo implements Runnable{
    int numHilo = 0;
    private NumeroOculto juego;
    
    public Hilo(int numHilo, NumeroOculto juego) {
        this.numHilo = numHilo;
        this.juego = juego;
    }
    
    @Override
    public void run() {
        Random numAleatorio = new Random();
        while (true) {
            System.out.println(">> Hilo " + numHilo + " comienza");
            int intento = numAleatorio.nextInt(101);
            int resultado = juego.propuestaNumero(intento);
            System.out.println("Hilo " + numHilo + " propone numero " + intento);
            if (resultado == 1) {
                System.out.println("¡¡¡ Hilo " + numHilo + " acierta con el numero: " + intento + " !!!");
                break;
            }else if(resultado == -1){
                System.out.println("Hilo " + numHilo + ": otro hilo ha acertado.");
                System.out.println("## Hilo " + numHilo + " termina.");
                break;
            }
        }
    }
    
}
