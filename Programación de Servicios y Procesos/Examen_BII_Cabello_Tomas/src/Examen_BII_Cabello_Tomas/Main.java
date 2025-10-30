package Examen_BII_Cabello_Tomas;

import java.util.Random;

public class Main {

    public static void main(String[] args) {
        final Aparcamiento aparcamiento = new Aparcamiento();

        int tMinParaEntradaCoche = 100;
        int tMaxParaEntradaCoche = 500;
        int tMinAparcado = 10;
        int tMaxAparcado = 20;

        final int MAX_COCHES = 50;

        System.out.println(">>>>>>>>>>>> Comienza simulación.");
        Random r = new Random();
        int idCoche = 1;

        while (true) {
            int tEntradaCoche = tMinParaEntradaCoche + r.nextInt(tMaxParaEntradaCoche - tMinParaEntradaCoche + 1);

            try {
                Thread.sleep(tEntradaCoche);
            } catch (InterruptedException ex) {
                System.out.println("Interrumpido proceso principal");
            }

            Thread hiloCoche = new Thread(new Coche(aparcamiento, idCoche, tMinAparcado, tMaxAparcado));
            hiloCoche.start();

            idCoche++;

            if (idCoche > MAX_COCHES) {
                break;
            }
        }
    }
}
