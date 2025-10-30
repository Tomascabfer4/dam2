/*
  Ejemplo de conformación de Socket UDP. Servidor de ECO
  Parte del cliente (pág. 117 libro Síntesis)  
  04.12.24
*/

package udp_echoclient;

import java.io.BufferedInputStream;
import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.DatagramPacket;
import java.net.DatagramSocket;
import java.net.InetAddress;
import java.net.SocketException;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class UDP_EchoClient {
  // Defino tamaño máximo del datagrama y codificación que se usará.
  // El tamaño máximo evita las limitaciones de MTU en la mayor parte de 
  // interfaces (ver reseña pág. 112)    
  private final static int MAX_BYTES = 1400;
  // El cliente usará la misma codificación que el servidor (UTF-8 en este caso)  
  private final static String COD_TEXTO = "UTF-8";

  public static void main(String[] args) {
    // Se debe pasar como parámetros el host y el puerto de conexión (referidos
    // al servidor).
    // En este caso, como el servidor se ejecuta en la misma máquina y escucha
    // en el puerto 8100:
    // Project->Properties->Run->Arguments se declara: localhost 8100
    // Si lo ejecutamos por comando:
    // java -jar UDP_EchoClient.jar localhost 8100
    // Si el servidor se ejecutara en otra máquina a la que se tiene acceso 
    // por red (por ej: 192.168.0.100)
    // java -jar UDP_EchoClient.jar 192.168.0.100 8100
    
    if (args.length < 2) {
      System.err.println("ERROR, indicar: host_servidor puerto");
      System.exit(1);
    }
    // El host es el primer argumento y el puerto el segundo.
    String nomHost = args[0];
    int numPuerto = Integer.parseInt(args[1]);
    // Creamos los objetos que necesitamos:
    // DatagramSocket para manejar los métodos connect, send y receive de esa 
    // clase InputStreamReader para el stream de datos a través de teclado. 
    // Usamos también la misma codificación de todo el proceso de intercambio 
    // entre cliente y servidor (UTF-8)
    // BufferReader para almacenar el stream de datos que se lee por teclado, 
    // para aprovechar los métodos de este que permiten ir leyendo línea a
    // línea.    
    // De nuevo usamos try with resources, dado que todas las clases asociadas
    // implementan la interfaz Closeable, lo que nos ahorra tener que cerrar
    // los recursos una vez que se usan.
    // Al contrario que en el servidor, al crear el DatagramSocket no se 
    // especifica ni la IP de la interfaz ni el puerto. Es lo típico en un 
    // cliente: que pueda usar cualquier interfaz activa y que el SO le asocie
    // un puerto dinámico en el momento de establecer la conexión.
    try (DatagramSocket clientSocket = new DatagramSocket();
      InputStreamReader isrStdIn = new InputStreamReader(System.in,COD_TEXTO);
      BufferedReader brStdIn = new BufferedReader(isrStdIn)){
      // Mostramos el prompt pidiendo una línea:
      System.out.print("Línea>");      
      String lineaLeida;
      // Leemos la línea introducida por teclado siempre que no sea la cadena
      // vacía, en cuyo caso termina la aplicación cliente.
      while ((lineaLeida = brStdIn.readLine()) != null && lineaLeida.length() > 0) {
          // Obtenemos la IP del servidor en un objeto InetAddress a partir
          // del string pasado como parámetro.
          InetAddress IPServidor = InetAddress.getByName(nomHost);
          // TRANSMISIÓN DEL DATAGRAMA DEL CLIENTE AL SERVIDOR
          // Obtengo el array de bytes leídos por teclado, en la codificación
          // oportuna.
          byte[] b = lineaLeida.getBytes(COD_TEXTO);
          // Uso la 4ª sobrecarga del constructor de DatagramPacket del cuadro 
          // 3.11 de la pág. 114 pasando el buffer leído, el tamaño, 
          // la IP del servidor (en este caso el mismo equipo ya que se pasa 
          // localhost)y el puerto al que enviar el datagrama (en este caso 8100)
          DatagramPacket paqueteEnviado = new DatagramPacket(b, b.length,
                  IPServidor, numPuerto);
          // Establezco la conexión al socket, especificando la IP y el puerto
          // por el que escucha el servidor (en este caso la IP es la 127.0.0.1
          // porque el servidor se monta en la misma máquina).
          // En este proceso el SO asignará un puerto dinámico al cliente y
          // esa información, junto a la IP de la interfaz que use el cliente, 
          // irá encapsulada en las cabeceras UDP e IP del datagrama que se
          // envía.
          //System.out.println("Intentando la conexión con IP: "+nomHost+" y puerto: "+numPuerto);
          clientSocket.connect(IPServidor, numPuerto);
          //System.out.println("Conectado");
          // Mando el datagrama.
          clientSocket.send(paqueteEnviado);
          
          // RECEPCIÓN DEL DATAGRAMA DEL SERVIDOR AL CLIENTE.
          // El servidor responde con un eco de lo que le manda el cliente.
          // Reservo un array para el máximo tamaño parametrizado para el 
          // datagrama
          byte[] datosRecibidos = new byte[MAX_BYTES];
          // Uso el contructor de DatagramPacket que especifica solamente el 
          // buffer en el que se recibirán los datos y el tamaño del datagrama 
          // (vendrá desde el puerto sobre el que se ha establecido el socket 
          // con anterioridad (el 8100 en el ejemplo)
          DatagramPacket paqueteRecibido
                  = new DatagramPacket(datosRecibidos, datosRecibidos.length);
          // Recibo el datagrama.
          clientSocket.receive(paqueteRecibido);
          // Almaceno la respuesta recibida en un String, usando un constructor
          // que admite los bytes recibidos, el offset, la longitud y la 
          // codificación.          
          String respuesta = new String(paqueteRecibido.getData(),
                          0, paqueteRecibido.getLength(), COD_TEXTO);
          // Muestro el mensaje recibido
          System.out.printf("Datagrama recibido de %s:%d: %s\n",
                  paqueteRecibido.getAddress().getHostAddress(), paqueteRecibido.getPort(),
                  respuesta);
          // Vuelvo a mostrar el prompt por si quiero seguir enviando datagramas
          // Si no quiero seguir enviando, pulso Intro y dejo la línea en blanco.
          System.out.print("Línea>");
      }
    // Capturo posibles excepciones (los métodos del Socket generan excepciones
    // checked que hay que tratar)
    } catch (SocketException ex) {
      System.out.println("Excepción de sockets");
      ex.printStackTrace();
    } catch (IOException ex) {
      System.out.println("Excepción de E/S");
      ex.printStackTrace();
    }
  }
}
