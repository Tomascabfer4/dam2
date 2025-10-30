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

namespace _01_DataGridConDetalles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<Usuario> usuarios = new List<Usuario>();
            usuarios.Add(new Usuario()
            {
                id = 1,
                nombre = "Homer Simpson",
                fecNac = new DateTime(1971, 07, 23),
                imageurl = "imagenes/homer.png"
            });
            usuarios.Add(new Usuario()
            {
                id = 2,
                nombre = "Turanga Leela",
                fecNac = new DateTime(1974, 01, 17),
                imageurl = "imagenes/leela.png"
            });
            usuarios.Add(new Usuario()
            {
                id = 3,
                nombre = "Nelso Mandela",
                fecNac = new DateTime(1918, 07, 18),
                imageurl = "imagenes/mandela.png"
            });
            dgUsers.ItemsSource = usuarios;
        }
    }
}