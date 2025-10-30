/* PSPRO. Ejemplo pág. 71 Libro Síntesis 
* PROCESOS (HILOS) PRODUCTORES Y CONSUMIDORES
* Si un proceso consumidor intenta obtener un dato y no hay ninguno disponible, 
* debe esperar a que algún proceso productor introduzca alguno. Los datos se 
* suelen poner en una cola, de la que se extraen los elementos en el mismo orden 
* en que se introducen, según un planteamiento FIFO o first in, first out. Se 
* puede limitar el número de elementos que se admiten en la cola, de manera que, 
* cuando contiene el máximo número de datos, antes de introducir uno nuevo, los 
* productores deben esperar a que algún proceso consumidor retire uno.
* En este programa existe un único productor y un único consumidor, y el 
* contenedor puede almacenar un único dato. Por tanto, se alternan las operaciones 
* de introducción de un dato por parte del productor y de extracción por parte del 
* consumidor. La clase Contenedor es genérica, y en este programa se utiliza para 
* almacenar números enteros, en objetos Integer. Se crea un Contenedor<Integer> y 
* se pasa a los hilos productor y consumidor. Se puede ver que los hilos productor 
* y consumidor son prácticamente iguales. Utilizan el propio contenedor como 
* objeto de bloqueo. Cambia la operación que realizan sobre el contenedor (put 
* para introducir un valor y get para obtenerlo) y la condición previa que debe 
* cumplirse para realizarla (que el contenedor no contenga ningún objeto o que 
* contenga alguno).
* 13.11.24
*/
package productorconsumidor;

/**
 *
 * @author ez3n0n
 */

// Clase Contenedor: usa un tipo genérico. El objeto compartido por los hilos
// productores y consumidores será de esta clase.
class Contenedor<T> {

    private T dato;
    // Métodos sincronizados para garantizar exclusión mutua entre todos los hilos
    // que accedan al dato genérico que configura el contenedor, bien para obtenerlo,
    // para modificarlo o para ver si el dato está disponible.
    synchronized public T get() {
        T result = this.dato;
        this.dato = null;
        return result;
    }

    synchronized public void put(T valor) {
        this.dato = valor;
    }

    synchronized boolean datoDisponible() {
        return (this.dato != null);
    }
}
// Clase que implementa el Hilo Productor. 
class HiloProductor implements Runnable {
    // Objeto a compartir por los hilos: un contenedor de enteros (final para
    // que no se reseteen los bloqueos sobre el objeto).
    final Contenedor<Integer> cont;
    String miNombre;

    HiloProductor(Contenedor<Integer> cont, String miNombre) {
        this.cont = cont;
        this.miNombre = miNombre;
    }

    // De forma indefinida (el for es infinito), un hilo productor debe esperar
    // a que un consumidor saque el recurso del contenedor y, cuando esté vacío,
    // pone un nuevo valor.
    @Override
    public void run() {
        for (int i = 1;; i++) {
            synchronized (this.cont) {
                while (this.cont.datoDisponible()) {
                    try {
                        this.cont.wait();
                    } catch (InterruptedException ex) {
                    }
                }
                System.out.printf("Hilo %s produce valor %s.\n",
                        this.miNombre, i);
                this.cont.put(i);
                this.cont.notifyAll();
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
    // El consumidor hace lo contrario que el productor: espera a que haya 
    // un dato disponible en el contenedor y, cuando sea así, lo retira.
    @Override
    public void run() {
        while (true) {
            synchronized (this.cont) {
                while (!this.cont.datoDisponible()) {
                    try {
                        this.cont.wait();
                    } catch (InterruptedException ex) {
                    }
                }
                Integer dato = this.cont.get();
                this.cont.notifyAll();
                System.out.printf("Hilo %s consume valor %d.\n",
                        this.miNombre, dato);
            }
        }
    }
}

public class ProductorConsumidor {
    public static void main(String[] args) {
        Contenedor<Integer> almacen = new Contenedor<Integer>();
        /*
        Thread hprod = new Thread(new HiloProductor(almacen, "P"));
        Thread hcons = new Thread(new HiloConsumidor(almacen, "C"));
        hprod.start();
        hcons.start();
        */
        
        // Si en lugar de tener un solo hilo productor y otro consumidor
        // creamos dos, el programa se bloquea. No se trata de un interbloqueo.
        // El problema es que, cuando se hace this.cont.notify() en los hilos
        // Productor y Consumidor, solo se notifica a un hilo, y este podría
        // ser uno que no tiene ninguna posibilidad de continuar con su 
        // ejecución. Por ejemplo: un hilo consumidor si se acaba de obtener
        // un dato del contenedor o un hilo productor si se acaba de introducir
        // un dato en el contenedor. Este problema se puede solucionar de dos
        // formas:
        // 1) Usar notifyAll() en lugar de notify(). De esta forma, se notifica
        // a todos los hilos suspendidos que pueden continuar su ejecución, y no
        // solo a uno cualquiera. Como acceden al contenedor en un bloque 
        // synchronized, lo harán uno a uno. Los que no puedan realizar la 
        // operación quedarán bloqueados, pero al menos uno podrá realizarla.
        // 2) Utilizar un objeto de bloqueo para introducir datos y otro para 
        // extraerlos.
        
        
        Thread hprod1 = new Thread(new HiloProductor(almacen, "P1"));
        Thread hcons1 = new Thread(new HiloConsumidor(almacen, "C1"));
        Thread hprod2 = new Thread(new HiloProductor(almacen, "P2"));
        Thread hcons2 = new Thread(new HiloConsumidor(almacen, "C2"));
        hprod1.start();
        hprod2.start();
        hcons1.start();
        hcons2.start();
        
    }
}
