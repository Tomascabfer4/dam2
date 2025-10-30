/* Actividad 2.10 (pág. 63 Libro Síntesis) 
* Implementa el mecanismo sugerido anteriormente para la clase Cuenta. Debe 
* asignarse a cada nueva instancia un valor distinto para un miembro de datos 
* de tipo long. Su valor se debe asignar utilizando un miembro estático de datos 
* de tipo AtomicLong, que se incremente en el constructor de la clase.
* Utiliza este identificador, en lugar del número de cuenta, para establecer el
* orden en que se bloquean las cuentas implicadas en una transferencia. Prueba
* la aplicación para verificar que no se producen interbloqueos.
* 06.11.24
*/ 
package actividad2_10;

/**
 *
 * @author ez3n0n
 */

// Exactamente igual que en el ejericio 2.7 (pág. 62)
class Hilo implements Runnable {

  Cuenta c1, c2;
  String nomHilo;

  Hilo(Cuenta c1, Cuenta c2, String nomHilo) {
    this.c1 = c1;
    this.c2 = c2;
    this.nomHilo = nomHilo;
  }

  @Override
  public void run() {
    int cantidad = 10;
    int numTransf = 0;
    for (int i = 0; i < 10000; i++) {
      if (GestorTransferencias.transferencia(c1, c2, cantidad)) {
        numTransf++;
      }
    }
    System.out.printf("**** FIN de %s, %d transferencias hechas de %s a %s.\n",
            this.getNomHilo(), numTransf, c1.getNumCuenta(), c2.getNumCuenta());
  }

  public String getNomHilo() {
    return nomHilo;
  }

}
// Exactamente igual que en el ejericio 2.7 (pág. 62), con la salvedad de que 
// también se imprime el id del recurso que se ha añadido.
public class TransferenciaSinBloqueo {

  public static void main(String[] args) {

    Cuenta c1 = new Cuenta("ES1512345678901234567890", 12500);
    Cuenta c2 = new Cuenta("ES4578901234567890123456", 23400);
    
    System.out.printf("Saldo inicial de %s (Id. recurso: %d): %d\n", c1.getNumCuenta(), c1.getIdRecurso(), c1.getSaldo());
    System.out.printf("Saldo inicial de %s (Id. recurso: %d): %d\n", c2.getNumCuenta(), c2.getIdRecurso(), c2.getSaldo());
    System.out.println("---------------------------------------");

    // Dos hilos, uno que hace transferencias de c1 a c2, y otro que hace transferencias de c2 a c1.
    Thread h1 = new Thread(new Hilo(c1, c2, "H1"));
    Thread h2 = new Thread(new Hilo(c2, c1, "H2"));

    h1.start();
    h2.start();

    try {
      h1.join();
      h2.join();
    } catch (InterruptedException ex) {
      ex.printStackTrace();
    }

    System.out.println("---------------------------------------");
    System.out.printf("Saldo final en %s : %d\n", c1.getNumCuenta(), c1.getSaldo());
    System.out.printf("Saldo final en %s : %d\n", c2.getNumCuenta(), c2.getSaldo());
  }
}