using System.IO;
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
using Microsoft.Win32;

namespace Ejercicio02
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public String ruta;

        string rutaArchivo;

        nombrearchivo ventanatextoarchivo = new nombrearchivo();
        static void AbrirArchivo(string ruta)
        {
            if (File.Exists(ruta))
            {
                string contenido = File.ReadAllText(ruta);
                MessageBox.Show($"CONTENIDO DEL ARCHIVO {ruta}: {contenido}");
            }
            else
            {
                MessageBox.Show($"El archivo {ruta} no existe.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        public MainWindow()
        {
            InitializeComponent();
        }
        private void selectarRuta_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            var nuevaventana = new nombrearchivo();
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                ruta = dialog.FolderName;
                //MessageBox.Show(ruta); Utilizado para ver si guardaba la ruta.
            }
        }
        private void crearArchivo_Click(object sender, RoutedEventArgs e)
        {
            if (ruta != null)
            {
                var nuevaventana = new VentanaTextBox();
                if (nuevaventana.ShowDialog() == true)
                {
                    string usertext = nuevaventana.GetTextusuario();
                    using (StreamWriter writer = new StreamWriter(ruta + "\\" + ventanatextoarchivo.Getnombretxt()))
                    {
                        writer.WriteLine(usertext);
                        MessageBox.Show("El texto se ha escrito en el archivo.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar una carpeta para crear el archivo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void abrirArchivo_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ventanadearchivo = new OpenFileDialog();
            ventanadearchivo.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (ventanadearchivo.ShowDialog() == true)
            {
                rutaArchivo = ventanadearchivo.FileName;
                AbrirArchivo(rutaArchivo);
            }
        }

        private void verContenido_Click(object sender, RoutedEventArgs e)
        {
            if (ruta != null && ventanatextoarchivo.Getnombretxt() != null)
            {
                AbrirArchivo(ruta + "\\" + ventanatextoarchivo.Getnombretxt());
            }
            else
            {
                MessageBox.Show("No se ha seleccionado la carpeta o el archivo para ver su contenido o aun no has creado ningun archivo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void insertarLinea_Click(object sender, RoutedEventArgs e)
        {

            if (rutaArchivo != null)
            {
                escribirLinea escribirLinea = new escribirLinea();
                if (escribirLinea.ShowDialog() == true)
                {
                    using (StreamWriter writer = new StreamWriter(rutaArchivo))
                    {
                        writer.WriteLine(escribirLinea.GetLinusuario());
                    }
                }
            }
            else
            {
                MessageBox.Show("Aun no has abierto el archivo.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void eliminarLinea_Click(object sender, RoutedEventArgs e)
        {
            if (rutaArchivo != null)
            {
                using (StreamWriter writer = new StreamWriter(rutaArchivo))
                {
                    writer.WriteLine("");
                }
            }
            else
            {
                MessageBox.Show("Aun no has abierto el archivo.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}