using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections;
using System.Drawing;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ejemplo1Atlas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            pruebaDeConexion();
            //crearNuevaColeccion();
            //Si estuviéramos en otro método diferente a MainWindow
            //Podríamos llamar a la ejecución de una tarea asíncrona así
            //await crearNuevaColeccion();
            //Esto implicaría incluir, además, async Task en la definición del método desde el que se llama
            //crearNuevoDocumento();
            //crearNuevoDocumentoModelandoDatos();
            //eliminarUnDocumento();
            //eliminarUnaColeccion();
            //actualizarUnDocumento();
        }

        public void pruebaDeConexion()
        {
            const string connectionUri = "mongodb+srv://mspolonio:kEcU6ZOgkqdL1MY0@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";
             var settings = MongoClientSettings.FromConnectionString(connectionUri);
            // Set the ServerApi field of the settings object to set the version of the Stable API on the client
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);
            // Create a new client and connect to the server
            var client = new MongoClient(settings);
            // Send a ping to confirm a successful connection
            try
            {
                var result = client.GetDatabase("admin").RunCommand<BsonDocument>(new BsonDocument("ping", 1));
                MessageBox.Show("Se ha realizado un ping a MongoATlas de manera correcta");
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.ToString());
            }
        }

//Métodos Asíncronos
//Un método asíncrono es un método que se define con la palabra clave async y devuelve un objeto de tipo
//Task o Task<T>.Estos métodos permiten que las operaciones largas se ejecuten sin bloquear el hilo
//principal.

//Características:
//Palabra clave async: Marca un método como asíncrono.
//Devuelve Task o Task<T>:
//Task: Para métodos que no devuelven un valor.
//Task<T>: Para métodos que devuelven un valor del tipo T.
//También puede devolver void, pero esto es solo para eventos o métodos especiales.
//        Permite usar await: Dentro de métodos asíncronos, puedes usar await para esperar la finalización de tareas.
//        await
//await se utiliza para pausar la ejecución de un método asíncrono hasta que una tarea se complete. Durante esta pausa, el hilo no se bloquea, lo que permite que el programa siga ejecutándose (por ejemplo, respondiendo a eventos o procesando entradas del usuario).

//Funcionamiento de await:
//Evalúa una tarea(un objeto Task o Task<T>).
//Suspende temporalmente la ejecución del método asíncrono.
//Retoma la ejecución cuando la tarea se completa
//Ejemplo interesante
//using System;
//using System.Threading.Tasks;

//class Program
//    {
//        static async Task Main(string[] args)
//        {
//            Console.WriteLine("Iniciando tarea...");
//            await RealizarTareaLarga(); // Espera la finalización de la tarea.
//            Console.WriteLine("Tarea completada.");
//        }

//        static async Task RealizarTareaLarga()
//        {
//            Console.WriteLine("Ejecutando tarea...");
//            await Task.Delay(3000); // Simula una operación larga (espera 3 segundos).
//            Console.WriteLine("Operación larga finalizada.");
//        }
//}

        public async Task crearNuevaColeccion()
        {
            // Cadena de conexión de MongoDB Atlas
            string cadenaDeConexion = "mongodb+srv://mspolonio:kEcU6ZOgkqdL1MY0@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";

            var configuracion = MongoClientSettings.FromConnectionString(cadenaDeConexion);
            // Set the ServerApi field of the settings object to set the version of the Stable API on the client
            configuracion.ServerApi = new ServerApi(ServerApiVersion.V1);
            // Create a new client and connect to the server
            var cliente = new MongoClient(configuracion);

            // Obtener la base de datos
            var baseDeDatos = cliente.GetDatabase("basePrueba1");

            // Nombre de la colección que deseas crear
            string nuevaColeccion = "ColeccionDesdeC#";

            // Obtenemos todas las colecciones de la base de datos
            var colecciones = await baseDeDatos.ListCollectionNamesAsync();
            var collectionList = await colecciones.ToListAsync();
            
            //comprobamos si la colección existe
            if (collectionList.Contains(nuevaColeccion))
            {
                MessageBox.Show("La colección ya existe.");
            }
            
            else
            {
                    // Crear la colección
                    await baseDeDatos.CreateCollectionAsync(nuevaColeccion);
                    MessageBox.Show($"Colección '{nuevaColeccion}' creada exitosamente.");
                
            }
        }//fin crearNuevaColeccion
        public async Task crearNuevoDocumento()
        {
            //El _id lo creará automáticamente Atlas
           
            string cadenaDeConexion = "mongodb+srv://mspolonio:kEcU6ZOgkqdL1MY0@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";
            var configuracion = MongoClientSettings.FromConnectionString(cadenaDeConexion);
            configuracion.ServerApi = new ServerApi(ServerApiVersion.V1);
            var cliente = new MongoClient(configuracion);
            var baseDeDatos = cliente.GetDatabase("basePrueba1");

            
            // Obtener la colección
            var coleccion = baseDeDatos.GetCollection<BsonDocument>("ColeccionDesdeC#");

            // Crear un nuevo documento JSON
            var nuevoDocumento = new BsonDocument
        {
            { "nombre", "Juan Pérez" },
            { "edad", 30 },
            { "ocupacion", "Desarrollador de software" },
            { "hobbies", new BsonArray { "programación", "leer", "viajar" } },
            { "fechaRegistro", DateTime.UtcNow }
        };

            // Insertar el documento en la colección
            await coleccion.InsertOneAsync(nuevoDocumento);
            MessageBox.Show("Nuevo documento insertado correctamente");
        }
        public async Task crearNuevoDocumentoModelandoDatos()
        {
            string cadenaDeConexion = "mongodb+srv://mspolonio:kEcU6ZOgkqdL1MY0@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";
            var configuracion = MongoClientSettings.FromConnectionString(cadenaDeConexion);
            configuracion.ServerApi = new ServerApi(ServerApiVersion.V1);
            var cliente = new MongoClient(configuracion);
            var baseDeDatos = cliente.GetDatabase("basePrueba1");

            //Importantísimo, no nos podemos traer la colección como documentos BsonDocument
            //Sino como objetos de la clase Persona
            var coleccion = baseDeDatos.GetCollection<Persona>("ColeccionDesdeC#");

            var nuevaPersona = new Persona
            {
                Id = "12345ABC", // Asignar un _id específico, sino, me asigna una el propio MongoDB Atlas
                Nombre = "Ana Gómez",
                Edad = 28,
                Ocupacion = "Ingeniera",
                Hobbies = new[] { "dibujar", "correr" },
                FechaRegistro = DateTime.UtcNow
            };

            await coleccion.InsertOneAsync(nuevaPersona);
            MessageBox.Show("Nuevo documento utilizando Clases insertado correctamente");
        }
        public async Task eliminarUnDocumento()
        {
            string cadenaDeConexion = "mongodb+srv://mspolonio:kEcU6ZOgkqdL1MY0@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";
            var configuracion = MongoClientSettings.FromConnectionString(cadenaDeConexion);
            configuracion.ServerApi = new ServerApi(ServerApiVersion.V1);
            var cliente = new MongoClient(configuracion);
            var baseDeDatos = cliente.GetDatabase("basePrueba1");
            var coleccion = baseDeDatos.GetCollection<BsonDocument>("ColeccionDesdeC#");

            //Vamos a obtener un documento de la colección
            //Para ello comenzamos con las consultas.
            //Veamos algo del método Filter

            // Filtro para identificar el documento a eliminar
            var filtro = Builders<BsonDocument>.Filter.Eq("edad",30);

            // Eliminar el documento, solo elimina uno
            //var resultado = await coleccion.DeleteOneAsync(filtro);

            // Eliminar todos los documentos que cumplan la condición
            var resultado= await coleccion.DeleteManyAsync(filtro);
            MessageBox.Show("Documentos eliminados "+resultado.DeletedCount);
           

        }

        public async Task eliminarUnaColeccion()
        {
            string cadenaDeConexion = "mongodb+srv://mspolonio:kEcU6ZOgkqdL1MY0@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";
            var configuracion = MongoClientSettings.FromConnectionString(cadenaDeConexion);
            configuracion.ServerApi = new ServerApi(ServerApiVersion.V1);
            var cliente = new MongoClient(configuracion);
            var baseDeDatos = cliente.GetDatabase("basePrueba1");
            await baseDeDatos.DropCollectionAsync("ColeccionDesdeC#");
            // Eliminar la colección
            MessageBox.Show("Colección eliminada");
        }

        public async Task actualizarUnDocumento()
        {
            
            string cadenaDeConexion = "mongodb+srv://mspolonio:ru76BAqxnTuSDaFM@clusterprueba.v1tu2.mongodb.net/?retryWrites=true&w=majority&appName=clusterPrueba";
            var configuracion = MongoClientSettings.FromConnectionString(cadenaDeConexion);
            configuracion.ServerApi = new ServerApi(ServerApiVersion.V1);
            var cliente = new MongoClient(configuracion);
            var baseDeDatos = cliente.GetDatabase("basePrueba1");
            var coleccion = baseDeDatos.GetCollection<BsonDocument>("ColeccionDesdeC#");

            // Filtro para encontrar el documento
            var filter = Builders<BsonDocument>.Filter.Eq("campo", "valor");

            // Definir los cambios a realizar
            var update = Builders<BsonDocument>.Update
                .Set("campo_a_actualizar", "nuevo_valor")
                .Set("otro_campo", 123);

            // Actualizar el documento
            var result = await coleccion.UpdateOneAsync(filter, update);

            if (result.ModifiedCount > 0)
            {
                Console.WriteLine("Documento actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró ningún documento para actualizar.");
            }
        }

    }


    }