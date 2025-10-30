/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package Ejercicio02;

/**
 *
 * @author tomas
 */

public class NumeroOculto {

    private int idPartida = 0;
    private int numeroSecreto;
    private boolean juegoTerminado = false;
    
    public NumeroOculto(int numeroSecreto) {
        this.numeroSecreto = numeroSecreto;
        
    }
    
    public synchronized int propuestaNumero(int num, int partidaId) {
        if (partidaId != idPartida) {
            return -2; // La partida que el hilo intenta jugar no es la actual
        }
        if (juegoTerminado) {
            return -1; // El juego ya ha terminado
        }
        if (num == numeroSecreto) {
            juegoTerminado = true;
            return 1; // El número propuesto es el correcto
        }
        return 0; // Número incorrecto, pero el juego continúa
    }
    
    public synchronized int getIdPartida() {
        return idPartida;
    }

    public synchronized void nuevaPartida(int nuevoNumeroSecreto) {
        numeroSecreto = nuevoNumeroSecreto;
        juegoTerminado = false;
        idPartida++; // Avanza al siguiente identificador de partida
    }
}
