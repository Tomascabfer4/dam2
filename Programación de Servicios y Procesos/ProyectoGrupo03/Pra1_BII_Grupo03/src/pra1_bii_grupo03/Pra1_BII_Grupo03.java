



/* PSPRO. Ejemplo pág. 68 Libro Síntesis 
* Programa que simula un sistema que controla el paso de personas por un puente, 
* siempre en la misma dirección, cumpliendo las siguientes restricciones:
* - No pueden pasar más de tres personas a la vez
* - No puede haber más de 200 kg. de peso en ningún momento.
* Para realizar la simulación, se modelan las personas como los hilos. El tiempo 
* entre la llegada de dos personas es aleatorio entre 1 y 30 seg, y para 
* atravesar el puente se tarda un tiempo aleatorio entre 10 y 50 seg. Las 
* personas tienen un peso aleatorio
* entre 40 y 120 kg.
*/
package pra1_bii_grupo03;

import java.util.Random;

// En un objeto de la clase Puente se guarda el estado compartido por todos 
// los hilos: el número de personas que están cruzando y su peso total. Este
// objeto se pasa a todos los hilos de la clase Persona en su constructor, que
// lo usan como un objeto de bloqueo.
// Todos los métodos de esta clase que consultan o modifican su estado son
// synchronized.
// Para simplificar la programación, tiene un método autorizacionPaso que 
// verifica si se complen las condiciones para que una persona entre en el 
// puente y, si es así, actualiza su estado. 
class Puente {  // Estado, objeto compartido entre los hilos

  private static final int PESO_MAXIMO = 200;
  private static final int MAX_PERSONAS = 4;
  private static final int MAX_PersonasDireccion = 3;
  
  private int peso = 0;
  private int numPersonas = 0;
  private int personaDireccionDer = 0;
  private int personaDireccionIzq = 0;
  private boolean direccionActual = true;

  synchronized public int getPeso() {
    return peso;
  }

  synchronized public int getNumPersonas() {
    return numPersonas;
  }

  synchronized public boolean autorizacionPaso(Persona persona, boolean direccion) {

    boolean result = false; // Inicializa el resultado como "no autorizado"
    
    // Verifica que se cumplan las condiciones: peso máximo, límite de personas en el puente y por dirección
    if (this.peso + persona.getPeso() <= PESO_MAXIMO &&
        this.numPersonas < MAX_PERSONAS &&
        ((direccion && personaDireccionDer < MAX_PersonasDireccion) || 
        (!direccion && personaDireccionIzq < MAX_PersonasDireccion))) {
        
        // Si no hay personas en el puente, se establece la dirección actual a la nueva dirección
        if (numPersonas == 0) {
          direccionActual = direccion;
        }
        
        // Verifica que la persona esté en la dirección permitida para cruzar
        if (direccion == direccionActual) {
          this.numPersonas++;               // Incrementa el número de personas en el puente
          this.peso += persona.getPeso();   // Agrega el peso de la persona al peso total en el puente
          
          // Incrementa el contador de personas en la dirección correspondiente
          if (direccion) {
            personaDireccionDer++;
          } else {
            personaDireccionIzq++;
          }
          result = true; // Autorización concedida
        }
    }
    
    return result; // Devuelve el resultado de la autorización
  }

  synchronized public void terminaPaso(Persona persona, boolean direccion) {
    this.peso -= persona.getPeso();
    this.numPersonas--;
    
 if (direccion) {
            personaDireccionDer--;
          } else {
            personaDireccionIzq--;
          }
 // Si el puente está vacío, permite cambiar la dirección para el próximo cruce
    if (numPersonas == 0) {
      direccionActual = !direccionActual;
    }
    notifyAll(); // Despierta a los hilos en espera, permitiendo que intenten cruzar el puente
  }
}

// Clase que implementa el hilo: persona que quiere transitar por el puente
// Nótese que el objeto compartido, de la clase Puente, se almacena en una
// variable de instancia de tipo final. RECUERDA: un objeto de bloqueo debería
// ser de tipo final, porque si se le asigna un nuevo valor, quedarían sin 
// efecto todos los bloqueos que existan sobre dicho objeto. A un objeto de tipo
// final, una vez que se ha creado y se le ha asignado un valor, no se le puede
// asignar un nuevo valor.
class Persona implements Runnable {
  private final Puente puente;
  private final String idPersona;
  private final int peso;
  private final int tMinPaso, tMaxPaso;
  private final boolean direccion;

  public int getPeso() {
    return peso;
  }


  Persona(Puente puente, int peso, int tMinPaso, int tMaxPaso, String idP, boolean direc) {
    this.puente = puente;
    this.peso = peso;
    this.tMinPaso = tMinPaso;
    this.tMaxPaso = tMaxPaso;
    this.idPersona = idP;
    this.direccion = direc;
  }

  @Override
  public void run() {

    System.out.printf("- %s de %d kg quiere cruzar en dirección %s, en puente %d kg, %d persona%s.\n",
            this.idPersona, this.peso,(direccion ? "Derecha" : "Izquierda"), puente.getPeso(), puente.getNumPersonas(), puente.getNumPersonas() != 1 ? "s" : "");

    // Espera para conseguir autorización
    boolean autorizado = false;
    while (!autorizado) {
      // Se invoca al método autorizacionPaso en un bloque sincronizado sobre el 
      // propio objeto.
      synchronized (this.puente) {
        autorizado = this.puente.autorizacionPaso(this, direccion);
        if (!autorizado) {
          try {
            System.out.printf("# %s debe esperar.\n", this.idPersona);
            this.puente.wait();
          } catch (InterruptedException ex) {
            System.out.printf("Interrupción mientras %s espera.\n", this.idPersona);
          }
        }
      }
    }

     System.out.printf("> %s con peso %d puede cruzar en dirección %s, peso en puente %d con %d persona%s.\n",
            this.idPersona, this.getPeso(),(direccion ? "Derecha" : "Izquierda"), this.puente.getPeso(), this.puente.getNumPersonas(), this.puente.getNumPersonas() != 1 ? "s" : "");

    // Pasa al puente, y tarda un tiempo en cruzar
    Random r = new Random();
    int tiempoPaso = this.tMinPaso + r.nextInt(this.tMaxPaso - this.tMinPaso + 1);
    try {
      System.out.printf("%s va a tardar tiempo %d en cruzar.\n", this.idPersona, tiempoPaso);
      Thread.sleep(tiempoPaso);
    } catch (InterruptedException ex) {
      System.out.printf("Interrupción mientras %s pasa.\n", this.idPersona);
    }

    // Sale del puente. El método terminaPaso también se invoca en un bloque
    // sincronizado sobre el propio objeto, y después se llama a notifyAll, para
    // dar la opción de entrar al puente a personas que estén esperando. Con 
    // notify se daría opción a una como máximo, lo que sería demasiado 
    // restrictivo, porque la salida de una persona podría permitir el paso de
    // más de una.
    synchronized (this.puente) {
      this.puente.terminaPaso(this, direccion);
    System.out.printf("< %s sale del puente, en dirección %s, puente soporta peso %d, %d persona%s.\n",
              this.idPersona, (direccion ? "Derecha" : "Izquierda"),
              this.puente.getPeso(), this.puente.getNumPersonas(), this.puente.getNumPersonas() != 1 ? "s" : "");
      puente.notifyAll();
    }
  }
}

// Clase principal que lanza los hilos. La simulación se hace en tiempo real, 
// pero no tiene por qué ser así. Es decir, las esperas en la simulación no
// tienen por qué ser iguales a las esperas en la realidad. Pero sí hay que
// guardar la proporocionalidad. Por ejemplo, podrían no multiplicarse los 
// tiempos en milisegundos por mil, o multiplicarse por un factor distinto,
// pero hay que hacerlo siempre por el mismo.
public class Pra1_BII_Grupo03 {

  public static void main(String[] args) {

    final Puente puente = new Puente();

    int tMinParaLlegadaPersona = 1;
    int tMaxParaLlegadaPersona = 30;
    int tMinPaso = 10;
    int tMaxPaso = 50;
    int minPesoPersona = 40;
    int maxPesoPersona = 120;
    
    // Número máximo de personas que cruzarán
    final int NUM_MAX_PERSONAS = 200;

    System.out.println(">>>>>>>>>>>> Comienza simulación.");
    Random r = new Random();
    int idPersona = 1;

    while (true) {

      int tParaLlegadaPersona = tMinParaLlegadaPersona + r.nextInt(
              tMaxParaLlegadaPersona - tMinParaLlegadaPersona + 1);
      int pesoPersona = minPesoPersona + r.nextInt(
              maxPesoPersona - minPesoPersona + 1);
        boolean direccion = r.nextBoolean();
        
      System.out.printf("Siguiente persona llega en %d milisegundos.\n", tParaLlegadaPersona);

      try {
        Thread.sleep(tParaLlegadaPersona);
      } catch (InterruptedException ex) {
        System.out.printf("Interrumpido proceso principal");
      }

      Thread hiloPersona = new Thread(new Persona(puente, pesoPersona, tMinPaso, tMaxPaso, "P"+idPersona, direccion));
      hiloPersona.start();

      idPersona++;
      
      // Si han cruzado NUM_MAX_PERSONAS, se acaba.
      if (idPersona==NUM_MAX_PERSONAS+1) {
          break;
      }

    }
    System.out.printf("Con esta ya han cruzado "+NUM_MAX_PERSONAS+" personas. Se acabó por hoy.");
  }
}
