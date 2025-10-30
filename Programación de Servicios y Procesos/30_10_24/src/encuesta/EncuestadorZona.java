
package encuesta;

import java.util.Random;

/**
 *
 * @author ez3n0n
 */
public class EncuestadorZona implements Runnable {
    private final String idZona;
    private final ResultadosEncuesta resultados;
    
    // Constructor
    EncuestadorZona(String idZona, ResultadosEncuesta resultados){
        this.idZona=idZona;
        this.resultados = resultados;
    }

    @Override
    public void run() {
        System.out.printf(">>Encuestador para zona %s comienza.\n",this.idZona);
        Random r = new Random();
        int numRespuestas = 100+r.nextInt(101);
        for (int i =0; i<=numRespuestas; i++) {
            int numRespuesta = r.nextInt(10); // 0 NS/NC
            String respuesta = null;
            if (numRespuesta>0) {
                respuesta = "respuesta_"+numRespuesta;
            }
            this.resultados.anotaRespuesta(this.idZona, respuesta);            
        }
        System.out.printf("##Encuestador zona %s termina.\n",this.idZona);
        
                
   
    }
    
}
