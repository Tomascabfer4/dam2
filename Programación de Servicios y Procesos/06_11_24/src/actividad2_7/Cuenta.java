
package actividad2_7;

/**
 *
 * @author ez3n0n
 */
// Clase que caracteriza una cuenta bancaria. Los métodos que modifican o 
// consultan el estado de la cuenta son synchronized.
public class Cuenta {
  
  int saldo;
  // No es necesaria la sincronización para numCuenta, dado que nunca se
  // modifica su valor una vez asignado.
  final String numCuenta;

  public Cuenta(String numCuenta, int saldoInicial) {
    this.saldo = saldoInicial;
    this.numCuenta = numCuenta;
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