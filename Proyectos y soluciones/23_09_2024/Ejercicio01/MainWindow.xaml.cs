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

namespace Ejercicio01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Autor curAutor =
            (Autor)Application.Current.Properties["CurrentAutor"];
            string nombre = curAutor.AutorNombre;
            Int16 edad = curAutor.AutorEdad;
            string nombrelibro = curAutor.AutorNombreLibro;
            label1.Content = "Nombre: " + nombre + "Edad" + edad + "Nombre del libro" + nombrelibro;
        }
    }
}