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
using System;
using System.IO;

namespace Ejercicio01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        String ruta;
        public MainWindow()
        {
            InitializeComponent();
            
                
        }
        private void BuscarArchivo(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                ruta = dialog.FileName;
            }
        }

        private void StreamReader_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(ruta))
            {
                using (StreamReader reader = new StreamReader(ruta))
                {
                    string linea;
                    while ((linea = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(linea);
                        MessageBox.Show(linea);
                    }
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar un archivo para poder leerlo.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FileReadAllText_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(ruta))
            {
                // Leer todo el contenido del archivo
                string contenido = File.ReadAllText(ruta);
                Console.WriteLine("Contenido del archivo:");
                MessageBox.Show("Contenido del archivo:");
                Console.WriteLine(contenido);
                MessageBox.Show(contenido);
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar un archivo para poder leerlo y escribirlo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FileReadAllLines_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(ruta))
            {
                // Leer todas las líneas del archivo
                string[] lineas = File.ReadAllLines(ruta);
                foreach (string linea in lineas)
                {
                    Console.WriteLine(linea); // Imprimir cada línea
                    MessageBox.Show(linea);
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar un archivo para poder leerlo y escribirlo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FileReadLines_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(ruta))
            {
                // Leer las líneas del archivo usando un iterador
                foreach (string linea in File.ReadLines(ruta))
                {
                    Console.WriteLine(linea); // Imprimir cada línea
                    MessageBox.Show(linea);
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar un archivo para poder leerlo y escribirlo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}