using System.Diagnostics;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Actividad_ComboBox
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            cargarCombo();
        }

        private void cargarCombo()
        {
            //Ruta del archivo
            string rutaArchivo = "Recursos/provincias.txt";
            try
            { // Leer todo el contenido del archivo
                string contenido = File.ReadAllText(rutaArchivo);
                MessageBox.Show("Archivo leido correctamente");
                //Creamos el array e indicamos que cada elemento del archivo esta separado por comas.
                string[] elementos = contenido.Split(",");
                Array.Sort(elementos);
                foreach (string elemento in elementos)
                {
                    combo.Items.Add(elemento.Trim());
                }

            }
            catch (Exception ex)
            {
                // Manejar cualquier excepción que ocurra
                MessageBox.Show($"Error al leer el archivo: {ex.Message}");

            }
        }

        private void Combo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (combo.SelectedItem != null)
            {
                string provincia = combo.SelectedItem.ToString();
                switch (provincia)
                {
                    case "Córdoba":
                    case "Sevilla":
                    case "Granada":
                    case "Huelva":
                    case "Jaén":
                    case "Cádiz":
                    case "Almería":
                        casilla.IsChecked = true;
                        break;
                    default:
                        casilla.IsChecked = false;
                        break;
                }
            }
        }


    }
}