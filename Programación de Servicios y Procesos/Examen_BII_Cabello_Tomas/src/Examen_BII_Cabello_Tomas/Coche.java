package Examen_BII_Cabello_Tomas;

import java.util.Random;

public class Coche implements Runnable {

    private final Aparcamiento aparcamiento;
    private final int numHilo;
    private final int tMinAparcado, tMaxAparcado;
    private final String matricula;
    private int plaza;

    public Coche(Aparcamiento aparcamiento, int numHilo, int tMinAparcado, int tMaxAparcado) {
        this.aparcamiento = aparcamiento;
        this.numHilo = numHilo;
        this.matricula = generarMatricula(numHilo);
        this.tMinAparcado = tMinAparcado;
        this.tMaxAparcado = tMaxAparcado;
    }

    public void setPlaza(int plaza) {
        this.plaza = plaza;
    }

    public String getMatricula() {
        return matricula;
    }

    @Override
    public void run() {
        System.out.println("># Coche con matrícula " + matricula + " intenta entrar");

        boolean autorizado = false;
        while (!autorizado) {
            synchronized (this.aparcamiento) {
                autorizado = this.aparcamiento.autorizacionAparcar(this);
                if (!autorizado) {
                    try {
                        System.out.println("[##] Coche con matrícula " + matricula + " debe esperar a que quede alguna plaza libre");
                        this.aparcamiento.wait();
                    } catch (InterruptedException ex) {
                        System.out.printf("Interrupción mientras %s espera.\n", this.matricula);
                    }
                }
            }
        }
        System.out.println("_ Coche con matrícula " + matricula + " aparca en plaza " + this.plaza + ".");
        Random r = new Random();
        int tiempoAparcado = this.tMinAparcado + r.nextInt(this.tMaxAparcado - this.tMinAparcado + 1);
        try {
            System.out.println("Coche con matrícula " + this.matricula + " va a permanecer en plaza " + this.plaza + " durante " + tiempoAparcado + " segundos.");
            Thread.sleep(tiempoAparcado * 1000); // Convertir a milisegundos
        } catch (InterruptedException ex) {
            System.out.println("Interrupción mientras intenta aparcar coche con matrícula: " + matricula);
        }

        synchronized (this.aparcamiento) {
            this.aparcamiento.plazaLibre();
            System.out.println("< Coche con matrícula " + matricula + " abandona el parking, estaba en plaza " + this.plaza);
            aparcamiento.notifyAll();
        }
    }

    private String generarMatricula(int numHilo) {
        Random random = new Random();
        int numeroAleatorio0 = random.nextInt(10);
        int numeroAleatorio1 = random.nextInt(10);
        //Utilizado para generar la matricula correctamente.
        return String.format("%d%d%02d%s", numeroAleatorio0, numeroAleatorio1, numHilo, generarLetras());
    }

    public static String generarLetras() {
        StringBuilder letras = new StringBuilder();
        Random random = new Random();
        for (int i = 0; i < 3; i++) {
            int codigoAscii = 65 + random.nextInt(26); // A-Z
            letras.append((char) codigoAscii);
        }
        return letras.toString();
    }
}
