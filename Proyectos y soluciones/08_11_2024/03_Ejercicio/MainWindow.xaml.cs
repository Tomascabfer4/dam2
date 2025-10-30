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

namespace _03_Ejercicio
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


        private void BotonPersonalizado_Click(object sender, RoutedEventArgs e)
        {
            Calendar calendar = new Calendar();
            calendar.HorizontalAlignment = HorizontalAlignment.Right;
            calendar.VerticalAlignment = VerticalAlignment.Center;
            calendar.Margin = new Thickness(0, 0, 20, 0);
            VentanaPrincipal.Children.Add(calendar);
        }
    }
}