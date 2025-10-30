package actividad2_10;

import java.util.concurrent.atomic.AtomicLong;

/**
 *
 * @author ez3n0n
 */
// Modificación de lo visto en el ejercicio 2.7 para incorporar un identificador
// a la cuenta, utilizando en este caso una clase thread-safe como AtomicLong
public class Cuenta {
  // En lugar de utilizar syncronized para tocar la variable que informará
  // del id de recurso, usamos la clase AtomicLong, que es thread-safe.
  // Al declararse estático, se comparte entre todos los objetos Cuenta que
  // se creen (tiene una posición de memoria fija).
  static AtomicLong nuevoIdRecurso = new AtomicLong(1);
  
  int saldo;
  final String numCuenta;
  final long idRecurso;

  public Cuenta(String numCuenta, int saldoInicial) {
    this.saldo = saldoInicial;
    this.numCuenta = numCuenta;
    // El método getAndIncrement() permite obtener el valor actual e
    // incrementarlo como si fuera una única operación, teniendo en cuenta
    // además que al ser thread-safe, no puede haber dos hilos al mismo tiempo
    // haciendo uso de este recurso.
    this.idRecurso = nuevoIdRecurso.getAndIncrement();
  }
  
  public long getIdRecurso() {
    return idRecurso;
  }
  
  public synchronized int getSaldo() {
    return this.saldo;
  }
  
  public synchronized void ingresar(int cantidad) {
    this.saldo += cantidad;
  }
  
  public synchronized void sacar(int cantidad) {
    this.saldo -= cantidad;
  }
  
  public String getNumCuenta() {
    return this.numCuenta;
  }    
}
