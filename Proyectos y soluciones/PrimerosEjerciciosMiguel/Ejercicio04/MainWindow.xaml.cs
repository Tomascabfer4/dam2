using Microsoft.Win32;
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
using System.Xml;

namespace Ejercicio04
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }

        string rutaXml = "";
        public MainWindow()
        {
            InitializeComponent();
        }

        // Cargar todos los clientes desde el archivo XML
        public void CargarClientes()
        {
            try
            {
                // Crear un XmlReader para leer el archivo XML
                using (XmlReader reader = XmlReader.Create(rutaXml))
                {
                    // Leer el archivo XML de manera secuencial
                    while (reader.Read())
                    {
                        // Comprobar si el nodo actual es un elemento
                        if (reader.NodeType == XmlNodeType.Element)
                        {
                            datosClientes.Text = ($"Elemento: {reader.Name}");
                            // Leer atributos del elemento (si existen)
                            if (reader.HasAttributes)
                            {
                                while (reader.MoveToNextAttribute())
                                {
                                    datosClientes.Text = ($" Atributo: {reader.Name}, Valor: {reader.Value}");
                                }
                                // Volver al elemento actual
                                reader.MoveToElement();
                            }
                            // Comprobar si el elemento tiene contenido
                            if (reader.IsEmptyElement == false && reader.Read())
                            {
                                // Leer el valor del contenido del elemento
                                datosClientes.Text = ($" Valor: {reader.Value}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo XML: {ex.Message}");
            }

        }

        private void elegirRuta_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ventanadearchivo = new OpenFileDialog();
            if (ventanadearchivo.ShowDialog() == true)
            {
                rutaXml = ventanadearchivo.FileName;
            }
        }

        private void cargaCliente_Click(object sender, RoutedEventArgs e)
        {
            CargarClientes();
        }
    }
}