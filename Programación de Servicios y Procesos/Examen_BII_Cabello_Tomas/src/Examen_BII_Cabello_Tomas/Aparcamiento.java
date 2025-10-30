package Examen_BII_Cabello_Tomas;

public class Aparcamiento {

    private static final int NUM_MAX_PLAZAS = 20;
    private int plazasOcupadas = 0;

    public synchronized boolean autorizacionAparcar(Coche coche) {
        if (plazasOcupadas < NUM_MAX_PLAZAS) {
            plazasOcupadas++;
            coche.setPlaza(plazasOcupadas);
            System.out.println("Plaza asignada a coche con matrícula " + coche.getMatricula() + ". Plazas ocupadas: " + plazasOcupadas);
            return true;
        }
        return false;
    }

    public synchronized void plazaLibre() {
        if (plazasOcupadas > 0) {
            plazasOcupadas--;
            System.out.println("Plaza liberada. Plazas ocupadas: " + plazasOcupadas);
        }
    }
}
