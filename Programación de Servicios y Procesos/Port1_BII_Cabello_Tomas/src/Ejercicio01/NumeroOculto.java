/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package Ejercicio01;

/**
 *
 * @author tomas
 */


public class NumeroOculto {

    private final int numeroSecreto;
    private boolean juegoTerminado = false;
    
    public NumeroOculto(int numeroSecreto) {
        this.numeroSecreto = numeroSecreto;
        
    }
    
    public synchronized int propuestaNumero(int num) {
        if (juegoTerminado) {
            return -1; // El juego ya ha terminado
        }
        if (num == numeroSecreto) {
            juegoTerminado = true;
            return 1; // El número propuesto es el correcto
        }
        return 0; // Número incorrecto, pero el juego continúa
    }
}
