using LiteDB;
using System;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ADT3Practica2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        LiteDatabase baseDeDatos;
        String nombreBBDD = "Ferreteria";
        String nombreColeccionClientes = "Clientes";
        String nombreColeccionFacturas = "Facturas";
        List<Cliente> clientes = new List<Cliente>
            {
                new Cliente("Ana Pérez", "Calle Luna 123", new DateTime(1985, 05, 1)),
                new Cliente("Carlos Sánchez", "Av. Sol 456", new DateTime(1990, 11, 12)),
                new Cliente("Laura Gómez", "Calle Estrella 789", new DateTime(1988, 7, 22)),
                new Cliente("Juan Martínez", "Calle Río 101", new DateTime(1983, 3, 14)),
                new Cliente("Marta Jiménez", "Av. Montaña 202", new DateTime(1992, 8, 30)),
                new Cliente("Pedro López", "Calle Mar 303", new DateTime(1987, 12, 17)),
                new Cliente("Sofía Torres", "Calle Tierra 404", new DateTime(1995, 6, 25)),
                new Cliente("Andrés Ruiz", "Av. Viento 505", new DateTime(1980, 2, 9)),
                new Cliente("Teresa Díaz", "Calle Fuego 606", new DateTime(1989, 10, 4)),
                new Cliente("Luis Fernández", "Calle Agua 707", new DateTime(1984, 12, 13))
            };
        List<Factura> facturas = new List<Factura>
            {
                new Factura(1, new DateTime(2024, 10, 29), "Martillo", 15.50),
                new Factura(2, new DateTime(2024, 10, 30), "Tornillos", 3.20),
                new Factura(3, new DateTime(2024, 10, 31), "Clavos", 5.00),
                new Factura(4, new DateTime(2024, 11, 1), "Pintura", 22.00),
                new Factura(5, new DateTime(2024, 11, 2), "Brochas", 7.50),
                new Factura(6, new DateTime(2024, 11, 3), "Llave inglesa", 18.00),
                new Factura(7, new DateTime(2024, 11, 4), "Alicates", 12.30),
                new Factura(8, new DateTime(2024, 11, 5), "Taladro", 45.60),
                new Factura(9, new DateTime(2024, 11, 6), "Sierra", 25.00),
                new Factura(10, new DateTime(2024, 11, 7), "Cinta métrica", 6.70)
            };
        public MainWindow()
        {
            InitializeComponent();
            crearBaseDeDatos();
            crearColecciones();
            insertarDocumentos();
        }

        private void crearBaseDeDatos()
        {
            /*Mediante FileExist podríamos comprobar si el fichero de base de datos existe
            * Si no existe lo crea y si existe la abre
            * Sería ideal añadirla en un bloque try-catch controlando la excepción
            * Puesto que la base de datos no se abre ni se cierra, como por ejemplo SQLite
            * Sería aconsejabre que, cada vez que se utilice el fichero, se haga a través de un
            * bloque using(). Es decir, para cada operación, cargaríamos las siguientes líneas
            *  using (baseDeDatos = new LiteDatabase(nombreBaseDeDatos)){
            *  ....operaciones
            *  }
            */

            MessageBox.Show("Creando o abriendo la base de datos");

            baseDeDatos = new LiteDatabase(nombreBBDD);

        }

        private void crearColecciones()
        {
            var coleccionClientes = baseDeDatos.GetCollection<Cliente>(nombreColeccionClientes);
            coleccionClientes.DeleteAll();
            var coleccionFacturas = baseDeDatos.GetCollection<Factura>(nombreColeccionFacturas);
            coleccionFacturas.DeleteAll();
            MessageBox.Show("Creando o abriendo colecciones");

        }

        private void insertarDocumentos()
        {
            //Creamos una lista de objetos cliente y otra para facturas
            tablaClientes.ItemsSource = clientes;
            tablaFacturas.ItemsSource = facturas;

            //Obtenemos las colecciones e insertamos los documentos
            var coleccion1 = this.baseDeDatos.GetCollection<Cliente>(this.nombreColeccionClientes);
            var coleccion2 = this.baseDeDatos.GetCollection<Factura>(this.nombreColeccionFacturas);
            foreach (var cliente in clientes)
            {
                coleccion1.Insert(cliente);
            }
            foreach (var factura in facturas)
            {
                coleccion2.Insert(factura);
            }
        }

        private void botonClientes_Click(object sender, RoutedEventArgs e)
        {
            CrearCliente crearcliente = new CrearCliente(baseDeDatos);
            crearcliente.ShowDialog();
            var coleccion1 = this.baseDeDatos.GetCollection<Cliente>(this.nombreColeccionClientes);
            List<Cliente> listaClientes = coleccion1.FindAll().ToList();
            tablaClientes.ItemsSource = listaClientes;
        }

        private void botonFacturas_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}