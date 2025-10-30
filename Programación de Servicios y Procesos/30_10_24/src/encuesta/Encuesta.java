
package encuesta;

import java.util.Set;
import java.util.logging.Level;
import java.util.logging.Logger;

/**
 *
 * @author ez3n0n
 */
public class Encuesta {
    private static final int NUM_ZONAS = 20;
    
    public static void main(String[] args) {
        ResultadosEncuesta resultados = new ResultadosEncuesta();
        Thread[] encuestadores = new Thread[NUM_ZONAS];
        // Creamos los 20 hilos en este caso
        for (int i=0; i<NUM_ZONAS;i++) {
            Thread encuestador = new Thread(new EncuestadorZona("zona"+(i+1),resultados));
            encuestadores[i]=encuestador;
        }
        // Lanzo los hilos
        for(Thread encuestador: encuestadores) {
            encuestador.start();
        }
        // Espero a que acaben los hilos
        for(Thread encuestador: encuestadores) {
            try {
                encuestador.join();
            } catch (InterruptedException ex) {
                Logger.getLogger(Encuesta.class.getName()).log(Level.SEVERE, null, ex);
            }
        }
        // Mostramos los resultados por zonas
        System.out.println("Encuestados por zonas");
        Set<String> zonas = resultados.obtenZonas();
        int granTotalPorZonas = 0;
        for(String zona: zonas){
            int totalParaZona = resultados.obtenNumRespuestasZona(zona);
            System.out.printf("%s: %d\n",zona,totalParaZona);
            granTotalPorZonas+=totalParaZona;
        }
        System.out.printf("TOTAL: %d\n",granTotalPorZonas);
        
        // Mostramos los resultados por respuestas
        System.out.println("Encuestados por respuesta");
        Set<String> respuestas = resultados.obtenRespuestas();
        int granTotalPorRespuestas = 0;
        for(String respuesta: respuestas){
            int totalParaRespuesta = resultados.obtenNumRespuestas(respuesta);
            System.out.printf("%s: %d\n",respuesta!=null ? respuesta : "NS/NC",totalParaRespuesta);
            granTotalPorRespuestas+=totalParaRespuesta;
        }
        System.out.printf("TOTAL: %d\n",granTotalPorRespuestas);               
    }
    
}
