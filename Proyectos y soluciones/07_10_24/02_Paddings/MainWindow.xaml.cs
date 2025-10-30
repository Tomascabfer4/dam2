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

namespace _02_Paddings
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConfiguraBorder();
        }

        private void ConfiguraBorder()
        {
            Border brd = new Border();
            brd.Background = new SolidColorBrush(Colors.LightBlue);
            brd.BorderBrush = new SolidColorBrush(Colors.Black);
            brd.BorderThickness = new Thickness(5);
            brd.CornerRadius = new CornerRadius(20);
            brd.Padding = new Thickness(50);
            Button btn1 = new Button();
            btn1.Content = "Botón de prueba";
            brd.Child = btn1;
            Grid1.Children.Add(brd);
        }
    }
}