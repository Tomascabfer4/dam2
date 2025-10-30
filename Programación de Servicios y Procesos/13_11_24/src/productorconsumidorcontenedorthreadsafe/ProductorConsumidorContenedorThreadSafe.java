/* PSPRO. Ejemplo pág. 75 Libro Síntesis 
* CLASES THREAD-SAFE
* En el programa de productores-consumidores (pág. 71 del libro), las operaciones
* de sincronización complican los hilos. Un planteamiento alternativo es realizarlas
* en los métodos de la clase Contenedor. La complejidad de la sincronización 
* entre hilos queda entonces encapsulada en la propia clase, y los hilos pueden
* llamar a sus métodos sin más. Se dice entonces que la clase es thread-safe,
* es decir, segura para su uso con hilos. En la definición de una clase thread-
* safe, en general, debe utilizarse la opción throws para propagar las 
* excepciones. El programa queda entonces de la siguiente forma. Para mayor
* variabilidad en los tiempos, se añaden pausas de duración aleatoria entre
* 10 y 50 ms entre sucesivas operaciones. Dado que, en ocasiones, la información
* que se muestra con System.out.printf puede no aparecer en el orden en que se
* genera, se muestra un número de secuencia obtenido de una clase Secuencia.
* Como objeto de bloqueo se utiliza el propio objeto (this).
* 13.11.24
*/
package productorconsumidorcontenedorthreadsafe;

import java.util.Random;

// Clase Contenedor, que define el objeto a compartir por los distintos hilos.
class Contenedor<T> {

    private T dato;
    // Ahora, en lugar de sincronizar los métodos de esta clase y que los hilos
    // sean los que piden el bloqueo del contenedor, se sincroniza directamente
    // el acceso al objeto desde aquí. Como el wait() genera excepciones Checked, 
    // las propagamos en el método.
    public T get() throws InterruptedException {
        T result;
        synchronized (this) {
            while (!this.datoDisponible()) {
                this.wait();
            }
            result = this.dato;
            this.dato = null;
            this.notifyAll();
        }
        return result;
    }
    // Mismas consideraciones para el método que escribe en el contenedor.
    public void put(T valor) throws InterruptedException {
        synchronized (this) {
            while (this.datoDisponible()) {
                this.wait();
            }
            this.dato = valor;
            this.notifyAll();
        }
    }
    // En este caso, donde no se tiene que escribir o poner a null cuando
    // se obtiene el dato del contenedor (y no hay que esperar según el estado
    // y notificar posteriormente), sí es necesario un método sincronizado
    // para garantizar la exclusión mutua en la lectura del valor de dato.
    
    synchronized boolean datoDisponible() {
        return (this.dato != null);
    }
}

class HiloProductor implements Runnable {

    final Contenedor<Integer> cont;
    String miNombre;

    HiloProductor(Contenedor<Integer> cont, String miNombre) {
        this.cont = cont;
        this.miNombre = miNombre;
    }

    @Override
    public void run() {
        Random r = new Random();
        for (int i = 1;; i++) {
            try {
                // Esperamos un tiempo aleatorio entre 10 y 50 mseg para poner
                // el valor en el contenedor
                Thread.sleep(10 + r.nextInt(50-10+1));
                this.cont.put(i);
                // Generamos un número de secuencia para podamos ver el orden
                // en el que se producen las diferentes operaciones por consola
                // ya que printf no siempre lo muestra en el orden en que se dan.
                long numSec=Secuencia.getNumSec();
                System.out.printf("%d-Hilo %s produce valor %s.\n", numSec, this.miNombre, i);
            } catch (InterruptedException ex) {
            }
        }
    }
}

class HiloConsumidor implements Runnable {

    final Contenedor<Integer> cont;
    String miNombre;

    HiloConsumidor(Contenedor<Integer> cont, String miNombre) {
        this.cont = cont;
        this.miNombre = miNombre;
    }

    @Override
    public void run() {
        Random r = new Random();
        while (true) {
            try {
                // Esperamos un tiempo aleatorio entre 10 y 50 mseg para sacar
                // el valor del contenedor
                Thread.sleep(10 + r.nextInt(50 - 10 + 1));
                Integer dato = this.cont.get();
                // Generamos un número de secuencia para podamos ver el orden
                // en el que se producen las diferentes operaciones por consola
                // ya que printf no siempre lo muestra en el orden en que se dan.
                long numSec = Secuencia.getNumSec();
                System.out.printf("%d-Hilo %s consume valor %d.\n", numSec, this.miNombre, dato);
            } catch (InterruptedException ex) {
            }
        }
    }
}
// La clase Secuencia sirve únicamente para generar un número de secuencia 
// correlativo para cada una de las operaciones que se dan. Como el acceso
// a numSec también será compartido por todos los hilos, el método que obtiene
// el número de secuencia debe ser también synchronized.
class Secuencia {

    static private long numSec = 0;

    synchronized static public long getNumSec() {
        return numSec++;
    }
}
// Clase que contiene el main lanzando dos hilos productores y dos consumidores.
public class ProductorConsumidorContenedorThreadSafe {
    public static void main(String[] args) {
        Contenedor<Integer> almacen = new Contenedor<Integer>();
        Thread hprod1 = new Thread(new HiloProductor(almacen, "P1"));
        Thread hprod2 = new Thread(new HiloProductor(almacen, "P2"));
        Thread hcons1 = new Thread(new HiloConsumidor(almacen, "C1"));
        Thread hcons2 = new Thread(new HiloConsumidor(almacen, "C2"));
        hprod1.start();
        hprod2.start();
        hcons1.start();
        hcons2.start();
        
    }
}
