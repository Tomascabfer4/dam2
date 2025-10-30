
package actividad2_7;

/**
 *
 * @author ez3n0n
 */

// Clase que contiene el método para realizar la transferencia entre cuentas.
// Se saca de la programación del run() hilo por si se quiere usar en otras
// aplicaciones.
public class GestorTransferencias {
  // Se transfiere cantidad desde c1 a c2 
  public static boolean transferencia(Cuenta c1, Cuenta c2, int cantidad) {
   
      
    // Versión inicial, en la que el bloqueo se hace en el mismo orden en que 
    // se dan las cuentas -> Genera interbloqueo.
    boolean result = false;
    synchronized (c1) {
      synchronized (c2) {
        if (c1.getSaldo() >= cantidad) {
          c1.sacar(cantidad);
          c2.ingresar(cantidad);
          result = true;
        }
      }
    }
    
    
    /*
    // Versión en la que el bloqueo se hace siempre primero en la cuenta menor
    // Evita interbloqueo.
    Cuenta cuentaMenor, cuentaMayor;
    if (c1.getNumCuenta().compareTo(c2.getNumCuenta()) < 0) {
        cuentaMenor = c1;
        cuentaMayor = c2;
    } else {
        cuentaMenor = c2;
        cuentaMayor = c1;
    }
    boolean result = false;
    synchronized (cuentaMenor) {
      synchronized (cuentaMayor) {
        if (c1.getSaldo() >= cantidad) {
          c1.sacar(cantidad);
          c2.ingresar(cantidad);
          result = true;
        }
      }
    }
    */
    return result;
  }

}
