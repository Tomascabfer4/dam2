/* PSPRO. Ejemplo pág. 79 Libro Síntesis 
* PRIORIDADES DE HILOS
* Cada hilo se crea con una prioridad determinada. Por defecto, se crea con la
* prioridad del hilo que lo crea. Se puede cambiar con setPriority() y se puede
* consultar con getPriority(). La prioridad normal es NORM_PRIORITY, la máxima
* es MAX_PRIORITY, y la mínima es MIN_PRIORITY.
* Cuando el planificador a corto plazo tiene que elegir el siguiente hilo que
* ejecutar, elige uno de los que tienen la máxima prioridad de entre todos los
* que están en estado listos para ejecución.
* El siguiente programa lanza un hilo con cada uno de los posibles valores para
* la prioridad, de Thread.MIN_PRIORITY a Thread.MAX_PRIORITY. Son todos iguales,
* aparte de la distinta prioridad que tiene cada uno. Cada uno de ellos 
* incrementa repetidamente su propio contador. Al cabo de unos segundos, se
* interrumpen todos los hilos y se muestra la cuenta a la que ha llegado cada
* uno.
* 13.11.24
*/

package prioridaddehilos;

/**
 *
 * @author ez3n0n
 */
import java.util.ArrayList;

class HiloConPrioridad extends Thread {

    long contador = 0;

    public long getContador() {
        return contador;
    }

    private void incContador() {
        contador++;
    }
    // El hilo se ejecutará mientras que no se interrumpa, incrementando
    // su propio contador (no hay objetos compartidos por los hilos)
    public void run() {
        while (!Thread.currentThread().isInterrupted()) {
            this.incContador();
        }
    }
}

public class PrioridadDeHilos {

    public static void main(String[] args) {
        // La prioridades van del 1 al 10. Las metemos en un ArrayList de enteros.
        ArrayList<Integer> prioridades = new ArrayList<Integer>();
        for (int i = Thread.MIN_PRIORITY; i <= Thread.MAX_PRIORITY; i++) {
            prioridades.add(i);
        }
        try {
            // Añadimos en un ArrayList de hilos cada hilo que creemos con su 
            // correspondiente prioridad.
            ArrayList<HiloConPrioridad> hilos = new ArrayList<HiloConPrioridad>();
            for (Integer prior : prioridades) { // Crea hilos 
                HiloConPrioridad hilo = new HiloConPrioridad();
                hilo.setPriority(prior);
                hilos.add(hilo);
            }
            for (Thread hilo : hilos) { // Arranca hilos
                hilo.start();
            }
            int duracionSegundos = 5;
            System.out.printf("Se deja correr los hilos durante %d segundos.\n", duracionSegundos);
            Thread.sleep(1000 * duracionSegundos); // Deja correr hilos un tiempo.
            for (Thread hilo : hilos) { // Interrumpe hilos
                hilo.interrupt();
            }
            // Al mostrar la cuenta que ha realizado cada hilo, lo que cabe esperar
            // es que los de mayor prioridad hayan contando más, como consecuencia de
            // que el planificador a corto plazo les ha dado entrada antes, aunque no
            // tiene por qué ser siempre así, ya que puede que hilos más prioritarios
            // no estén esperando tiempo de procesador y, en consecuencia, los de menos
            // prioridad siguen contando mientras los de más prioridad no.
            for (HiloConPrioridad hilo : hilos) { // Muestra cuenta para cada hilo 
                System.out.printf("Contador para proceso con prioridad %d: %d\n", hilo.getPriority(), hilo.getContador());
            }
        } catch (InterruptedException ex) {
            System.out.println("Hilo principal interrumpido.");
        }
    }
}
