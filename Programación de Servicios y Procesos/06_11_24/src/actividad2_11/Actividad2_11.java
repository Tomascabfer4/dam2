/* Actividad 2.11 (pág. 67 Libro Síntesis) 
/* Modificación del caso visto en clase para que exista también un valor máximo 
* para el contador. Verificar que nunca se sobrepasa el valor máximo.
*/
package actividad2_11;

/**
 *
 * @author ez3n0n
 */

// El objeto compartido por los hilos vuelve a ser Contador, exactamente igual 
// que antes.
class Contador {
  private int cuenta = 0;

  Contador(int valorInicial) {
    this.cuenta = valorInicial;
  }

  synchronized public int getCuenta() {
    return cuenta;
  }

  synchronized public int incrementa() {
    this.cuenta++;
    return cuenta;
  }

  synchronized public int decrementa() {
    this.cuenta--;
    return cuenta;
  }
}
// Hilo que incrementa
class HiloIncr implements Runnable {

  private final String id;
  private final Contador cont;
  // Establecemos un valor máximo para el contador de 500.
  private static final int VAL_MAX = 500;

  HiloIncr(String id, Contador c) {
    this.id = id;
    this.cont = c;
  }

  @Override
  public void run() {
    while (true) {
      synchronized (this.cont) {
        // A diferencia del caso anterior, ahora antes de ejecutar el incremento
        // sobre el objeto compartido se tiene que preguntar si ha superado el 
        // valor máximo establecido, en cuyo caso tendrá que ponerse en espera 
        // no activa.
        while (this.cont.getCuenta() >= HiloIncr.VAL_MAX) {
          System.out.printf("!!! Hilo %s no puede incrementar, valor contador: %d\n",
                  this.id, this.cont.getCuenta());
          try {
            this.cont.wait();
          } catch (InterruptedException ex) {
          }
        }
        this.cont.incrementa();
        this.cont.notifyAll();
        System.out.printf("Hilo %s incrementa, valor contador: %d\n", this.id,
                this.cont.getCuenta());
      }
    }
  }
}
// Hilo que decrementa: igual que antes
class HiloDecr implements Runnable {

  private final String id;
  private final Contador cont;

  HiloDecr(String id, Contador c) {
    this.id = id;
    this.cont = c;
  }

  @Override
  public void run() {
    while (true) {
      synchronized (this.cont) {
        while (this.cont.getCuenta() < 1) {
          System.out.printf("!!! Hilo %s no puede decrementar, valor contador: %d\n",
                  this.id, this.cont.getCuenta());
          try {
            this.cont.wait();
          } catch (InterruptedException ex) {
          }
        }
        this.cont.decrementa();
        this.cont.notifyAll();
        System.out.printf("Hilo %s decrementa, valor contador: %d\n", this.id,
                this.cont.getCuenta());
      }
    }
  }
}
// Clase principal que lanza los hilos
class Actividad2_11 {

  private static final int NUM_HILOS_INC = 10;
  private static final int NUM_HILOS_DEC = 10;

  public static void main(String[] args) {
    Contador c = new Contador(0);
    // Lanzo hilos de incremento.
    Thread[] hilosInc = new Thread[NUM_HILOS_INC];
    for (int i = 0; i < NUM_HILOS_INC; i++) {
      Thread th = new Thread(new HiloIncr("INC" + i, c));
      hilosInc[i] = th;
    }
    for (int i = 0; i < NUM_HILOS_INC; i++) {
      hilosInc[i].start();
    }
    // Lanzo hilos de decremento.
    Thread[] hilosDec = new Thread[NUM_HILOS_DEC];
    for (int i = 0; i < NUM_HILOS_DEC; i++) {
      Thread th = new Thread(new HiloDecr("DEC" + i, c));
      hilosDec[i] = th;
    }
    for (int i = 0; i < NUM_HILOS_DEC; i++) {
      hilosDec[i].start();
    }
  }

}
