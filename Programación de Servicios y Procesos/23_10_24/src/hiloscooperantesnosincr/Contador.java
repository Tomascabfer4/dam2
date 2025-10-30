/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package hiloscooperantesnosincr;

/**
 *
 * @author ez3n0n
 */
public class Contador {
    private int cuenta=0;
    //public int getCuenta(){
    synchronized public int getCuenta(){

        return cuenta;
    }
    //public int incrementa(){
    synchronized public int incrementa(){

        this.cuenta++;
        return cuenta;
    }
}
