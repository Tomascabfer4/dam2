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

namespace Circulo_y_Rectangulo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Creaciondinamicainterfaz();

        }

        public void Creaciondinamicainterfaz()
        {
            
            //Creamos el grid
            Grid gridprincipal = new Grid();
            //gridprincipal.RowDefinitions; 
            //Creamos el boton
            Button primerboton = new Button();
            primerboton.Content = "Soy el contenido";
            primerboton.Height = 50;
            primerboton.Width = 200;
            //Añadimos el boton al grid
            gridprincipal.Children.Add(primerboton);

            //Creamos el boton con rectangulo
            Button botonconrectangulo = new Button();
            botonconrectangulo.Height = 80;
            botonconrectangulo.Width = 200;
            Ventana.Content = gridprincipal;
            //Rectangle

        }
    }
}