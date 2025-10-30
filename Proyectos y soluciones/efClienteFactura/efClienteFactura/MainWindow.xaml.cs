using efClienteFactura.Modelos;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

namespace efClienteFactura
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Contexto miContexto;
        public MainWindow()
        {
            InitializeComponent();
            /*
            using (miContexto = new Contexto())
            {
                Cliente nuevocliente;
                // Para inicializar un objeto con modo Json
                nuevocliente = new Cliente { Nombre = "Pepito", Edad = 23 };
                // Añadimos el objeto anterior de tabla1 a miContexto que añade los datos a la lista de la tabla
                miContexto.Clientes.Add(nuevocliente);
                // Con esta línea guardamos los cambiamos y los actualizamos a la base de datos
                miContexto.SaveChanges();
            }
            // Insertar un registro en una tabla y registros relacionados con el en otra
            using (miContexto = new Contexto())
            {
                Cliente nuevoCliente = new Cliente();
                nuevoCliente.Nombre = "Andres";
                nuevoCliente.Edad = 21;

                Factura nuevaFactura = new Factura();
                nuevaFactura.Concepto = "Macaco";
                nuevaFactura.Importe = 100;
                nuevoCliente.Facturas.Add(nuevaFactura);

                miContexto.Clientes.Add(nuevoCliente);
                miContexto.SaveChanges();
            }

            using (miContexto = new Contexto())
            {
                Factura nuevaFactura = new Factura();
                nuevaFactura.Concepto = "Raton";
                nuevaFactura.Importe = 3;

                Cliente nuevoCliente = new Cliente();
                nuevoCliente.Nombre = "Victor";
                nuevoCliente.Edad = 18;

                nuevaFactura.IdClienteNavigation = nuevoCliente;

                miContexto.Facturas.Add(nuevaFactura);
                miContexto.SaveChanges();
            }
            */


            using (miContexto = new Contexto())
            {
                // Hacemos consultas buscando con find(ID_DE_LA_TABLA)
                var factura = miContexto.Facturas.Find(1);
                var cliente = miContexto.Clientes.Find(1);
                // Le cambiamos el idcliente de factura al del cliente obtenido en la consulta
                factura.IdCliente = cliente.IdCliente;
                miContexto.SaveChanges();
            }
        }
    }
}