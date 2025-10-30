/* PSPRO. Ejemplo pág. 77 Libro Síntesis 
* INTERRUPCIÓN DE HILOS
* Se puede interrumpir la ejecución de un hilo (Thread) con el método interrupt().
* Si el hilo se encuentra bloqueado en una llamada a sleep() de la clase Thread
* o a wait() de la clase Object, se produce una excepción de tipo 
* InterruptedException, que ya ha aparecido en programas de ejemplo anteriores.
* Pero todos los hilos deberían permitir su interrupción, aunque no usen nunca
* ninguno de los métodos anteriores y, por tanto, no se pueda producir en ellos
* una excepción de tipo InterruptedException. Un hilo puede detectar que ha sido
* interrumpido (o, mejor dicho, que se ha solicitado su interrupción) con el 
* método isInterrupted() de la clase Thread.
* El siguiente programa de ejemplo lanza dos hilos. Ambos pueden ser interrumpidos.
* Uno porque realiza llamadas al método sleep() de la clase Thread y gestinona
* la InterruptedException correspondiente, y el otro porque, periódicamente,
* comprueba si ha sido interrumpido con el método IsInterrupted() de la clase
* Thread.
* 13.11.24
*/

package interrupciondehilos;

/**
 *
 * @author ez3n0n
 */
// Clase que define un hilo susceptible de interrupción porque utiliza el 
// método sleep de la clase Thread, que puede generar una excepción de tipo 
// InterruptedException
class HiloInterrSleep implements Runnable {

    String nombre;

    public String getNombre() {
        return nombre;
    }

    HiloInterrSleep(String nombre) {
        this.nombre = nombre;
    }

    public void run() {
        try {
            // Muestra el nombre del hilo cada segundo. Solo se sale del
            // bucle infinito si se interrumpe, en cuyo caso se captura
            // la interrupción.
            while (true) {
                System.out.println(this.nombre);
                Thread.sleep(1000);
            }
        } catch (InterruptedException ex) {
            System.out.println("***INTERRUMPIDO***" + this.getNombre());
        }
    }
}
// Clase que define un hilo susceptible de interrupción porque siempre se puede
// llamar al método interrupt() del mismo. En este caso, comprueba mediante
// el método isInterrupted() si se ha solicitado su interrupción para salir
// del while que va mostrando su nombre después de contar hasta 10^9
class HiloInterrNoSleep implements Runnable {

    String nombre;

    public String getNombre() {
        return nombre;
    }

    HiloInterrNoSleep(String nombre) {
        this.nombre = nombre;
    }

    public void run() {
        // Si no se ha solicitado la interrupción, cuenta hasta 10^9 y muestra
        // el nombre del hilo. En el momento en que se solicite la interrupción,
        // se sale del bucle y termina.
        while (!Thread.currentThread().isInterrupted()) {
            for (long i = 0; i < 1000000000L; i++) {
            }
            System.out.println(this.nombre);
        }
        System.out.println("***INTERRUMPIDO***" + this.getNombre());
    }
}

public class InterrupcionDeHilos {

    public static void main(String[] args) {
        try {
            Thread hl = new Thread(new HiloInterrSleep("H1"));
            Thread h2 = new Thread(new HiloInterrNoSleep("H2"));
            // Se lanzan los hilos
            hl.start();
            h2.start();
            // Transcurridos 5 segundos, se interrumpen los hilos.
            // H1 captura la interrupción y muestra mensaje.
            // H2 saldrá del while porque isInterrupted() es true y mostrará mensaje.
            Thread.sleep(5000);
            hl.interrupt();
            h2.interrupt();
        } catch (InterruptedException ex) {
            System.out.println("Hilo principal interrumpido.");
        }
    }
}
