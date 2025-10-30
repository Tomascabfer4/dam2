/* PSPRO. Ejemplo pág. 65 Libro Síntesis 
Programa de ejemplo similar al de los hilos que incrementan un contador.
En esta ocasión existen también hilos que decrementan el contador. El contador 
no puede nunca tener un valor negativo. Si un hilo no puede decrementar el 
contador, porque su valor es meno que uno, realiza una espera no activa hasta 
que un hilo incremente el contador y notifique que se puede decrementar el 
contador.
06.11.24
*/
package hilosincdec;
class Contador {
  // Único atributo de esta clase.
  private int cuenta = 0;
  // Constructor inicializando el valor de cuenta.
  Contador(int valorInicial) {
    this.cuenta = valorInicial;
  }
  // get
  synchronized public int getCuenta() {
    return cuenta;
  }
  // incrementa
  synchronized public int incrementa() {
    this.cuenta++;
    return cuenta;
  }
  // decrementa
  synchronized public int decrementa() {
    this.cuenta--;
    return cuenta;
  }

}

// Hilo que incrementa
class HiloIncr implements Runnable {
  // Modificación por si quiero que el hilo que incrementa lo haga un máximo de veces.  
  private int numIncrementa=0;
  // Atributos de la clase: id del hilo y contador.
  private final String id;
  private final Contador cont;
  // Constructor del hilo
  HiloIncr(String id, Contador c) {
    this.id = id;
    this.cont = c;
  }
  
  @Override
  public void run() {
    // En lugar de usar un bucle infinito como aparece en el libro, incremento
    // como mucho 1000 veces por hilo
    while (numIncrementa<1000) {
    //while (true) {
      synchronized (this.cont) {
        this.cont.incrementa();
        // Con notify() se desbloquea uno de los hilos que estuvieran esperando
        // para decrementar el contador y no lo pudo hacer porque estaba a 0,
        // terminando con la espera no activa del mismo. El orden en que se 
        // desbloquean los hilos sobre un objeto de bloqueo no tiene por qué
        // ser el mismo en el que se bloquearon.        
        this.cont.notify();
        System.out.printf("Hilo %s incrementa, valor contador: %d\n", this.id,
                this.cont.getCuenta());
        numIncrementa++;
      }
    }
  }
}
// Hilo que decrementa
class HiloDecr implements Runnable {
  // Modificación por si quiero que el hilo que decrementa lo haga un máximo de veces.  
  private int numDecrementa=0;
    
  // Atributos de la clase: id del hilo y contador.
  private final String id;
  private final Contador cont;
  // Constructor del hilo
  HiloDecr(String id, Contador c) {
    this.id = id;
    this.cont = c;
  }

  @Override
  public void run() {
    while (numDecrementa<1000) {
    // En lugar de usar un bucle infinito como aparece en el libro, decremento
    // como mucho 1000 veces por hilo

    //while (true) {
      synchronized (this.cont) {
        // Si el contador es 0, necesitamos esperar la notificación de otro hilo 
        // de que ha dejado de serlo (espera no activa)
        while (this.cont.getCuenta() < 1) {
          System.out.printf("!!! Hilo %s no puede decrementar, valor contador: %d\n",
                  this.id, this.cont.getCuenta());
          try {
            this.cont.wait();
          } catch (InterruptedException ex) {
          }
        }
        this.cont.decrementa();
        System.out.printf("Hilo %s decrementa, valor contador: %d\n", this.id,
                this.cont.getCuenta());
        numDecrementa++;
      }
    }
  }
}
// Clase principal que lanza los hilos: 10 que incrementan y 10 que decrementan.
class HilosIncDec {

  private static final int NUM_HILOS_INC = 10;
  private static final int NUM_HILOS_DEC = 10;

  public static void main(String[] args) {
    Contador c = new Contador(0);
    Thread[] hilosInc = new Thread[NUM_HILOS_INC];
    for (int i = 0; i < NUM_HILOS_INC; i++) {
      Thread th = new Thread(new HiloIncr("INC" + i, c));
      hilosInc[i] = th;
    }
    Thread[] hilosDec = new Thread[NUM_HILOS_DEC];
    for (int i = 0; i < NUM_HILOS_DEC; i++) {
      Thread th = new Thread(new HiloDecr("DEC" + i, c));
      hilosDec[i] = th;
    }
    for (int i = 0; i < NUM_HILOS_INC; i++) {
      hilosInc[i].start();
    }
    for (int i = 0; i < NUM_HILOS_DEC; i++) {
      hilosDec[i].start();
    }
  }
}