/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package Ejercicio02;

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
            int partidaId = juego.getIdPartida();
            int intento = numAleatorio.nextInt(101);
            int resultado = juego.propuestaNumero(intento,partidaId);
            System.out.println("Hilo " + numHilo + " propone número " + intento + " para partida " + partidaId);
            if (resultado == 1) {
                System.out.println("¡¡¡ Hilo " + numHilo + " acierta con el número: " + intento + " en partida: " + partidaId +" !!!");
                break;
            }else if(resultado == -1){
                if (partidaId == 5) {
                    System.out.println("Hilo " + numHilo + ": otro hilo ha acertado en partida " + partidaId + ". No hay mas partidas.");
                }else{
                    System.out.println("Hilo " + numHilo + ": otro hilo ha acertado en partida " + partidaId + ", nueva partida: " + (partidaId+1));
                }
                break;
            }else if(resultado == -2){
                //No hace nada porque ya es otra partida.
            }
        }
    }
    
}
