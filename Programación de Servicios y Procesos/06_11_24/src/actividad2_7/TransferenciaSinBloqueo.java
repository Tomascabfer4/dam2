/* Actividad 2.7 (pág. 62 Libro Síntesis) 
* Prueba el programa anterior para transferencia entre cuentas. 
* Ejecútalo varias veces para verificar que no se produce interbloqueo. De todas
* formas, como ya se ha explicado, unas pocas ejecuciones no son suficiente 
* garantía, porque los interbloqueos, si se dan, podrían suceder de manera 
* esporádica.
* Modifica la clase Gestor de Transferencias para que el bloqueo de las cuentas
* se haga en el mismo orden en que se dan las cuentas, y no siempre primero la
* menor y después la mayor. Verifica que se produce interbloqueo y no termina
* la ejecución del programa.
* Introduce, para cada hilo, una espera aleatoria de pocos milisegundos entre 
* transferencia y transferencia. Observa cómo es mucho más difícil que se produzca
* el interbloqueo.
* 06.11.24
*/
package actividad2_7;

/**
 *
 * @author ez3n0n
 */

import java.util.Random;

// Clase que implementa el hilo para realizar una transferencia entre dos cuentas.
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
    
    /*
    // Versión esperando un tiempo aleatorio entre 0 y 10 mseg. antes de bloquear 
    // la segunda cuenta -> Puede evitar interbloqueo, pero no es seguro. 
    Random r = new Random();
    int cantidad = 10;
    int numTransf = 0;
    for (int i = 0; i < 10000; i++) {
      // Cada 100 transferencias se muestra por pantalla un mensaje, para comprobar
      // que no existe interbloqueo.
      if(numTransf > 0 && numTransf % 100 == 0) {
        System.out.printf("%s: %d transferencias realizadas.\n", this.nomHilo, numTransf);
      }
      
      try {
        Thread.sleep(r.nextInt(10));
      } catch (InterruptedException ex) {
      }

      if (GestorTransferencias.transferencia(c1, c2, cantidad)) {
        numTransf++;
      }
    }
    System.out.printf("**** FIN de %s, %d transferencias hechas de %s a %s.\n",
            this.getNomHilo(), numTransf, c1.getNumCuenta(), c2.getNumCuenta());
    */
    
    // Versión inicial sin espera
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
// Clase que contiene el main: crea las cuentas con un saldo inicial y lanza dos
// hilos, uno realizando transferencia de c1 a c2 y otro de c2 a c1
public class TransferenciaSinBloqueo {

  public static void main(String[] args) {

    Cuenta c1 = new Cuenta("ES1512345678901234567890", 12500);
    Cuenta c2 = new Cuenta("ES4578901234567890123456", 23400);
    
    System.out.printf("Saldo inicial de %s: %d\n", c1.getNumCuenta(), c1.getSaldo());
    System.out.printf("Saldo inicial de %s: %d\n", c2.getNumCuenta(), c2.getSaldo());
    System.out.println("---------------------------------------");

    // Dos hilos, uno que hace transferencias de c1 a c2, y otro que hace transferencias de c2 a c1.
    // Concretamente, se hacen 10000 transferencias con cantidades de 10 en 10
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
