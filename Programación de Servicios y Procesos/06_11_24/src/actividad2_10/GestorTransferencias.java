package actividad2_10;

/**
 *
 * @author ez3n0n
 */
// Igual que el ejercicio 2.7 (pág 62) pero utilizando el idRecurso para
// establecer el orden en que se acceden a las cuentas, en lugar de 
// el orden alfabético que se trabajó en ese ejercicio.
public class GestorTransferencias {
  public static boolean transferencia(Cuenta c1, Cuenta c2, int cantidad) {
    Cuenta cuentaMenor, cuentaMayor;
    // Para el caso de que no existiera un identificador para establecer una ordenación
    // entre c1 y c2, el método getIdRecurso() soluciona el problema.
    if(c1.getIdRecurso() < c2.getIdRecurso()) {
      cuentaMenor = c1;
      cuentaMayor = c2;
    }
    else {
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
    return result;
  }    
}
