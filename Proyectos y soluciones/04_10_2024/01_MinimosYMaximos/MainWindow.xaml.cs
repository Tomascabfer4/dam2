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

namespace _01_MinimosYMaximos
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

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            textBlock1.Text = $"Altura actual del rectángulo: {SizeRectangle.ActualHeight:F2} px " +
                $"{SizeRectangle.ActualHeight * 2.54 / 96:F2} cm, " +
                $"{SizeRectangle.ActualHeight / 96:F2} pulgadas. \n" +
                $"Anchura actual del rectángulo: {SizeRectangle.ActualWidth:F2} px " +
                $"{SizeRectangle.ActualWidth * 2.54 / 96:F2} cm, " +
                $"{SizeRectangle.ActualWidth / 96:F2} pulgadas. \n" +
                $"Altura actual de la ventana: {Ventana.ActualHeight:F2} px " +
                $"{Ventana.ActualHeight * 2.54 / 96:F2} cm, " +
                $"{Ventana.ActualHeight / 96:F2} pulgadas. \n" +
                $"Anchura actual de la ventana: {Ventana.ActualWidth:F2} px " +
                $"{Ventana.ActualWidth * 2.54 / 96:F2} cm, " +
                $"{Ventana.ActualWidth / 96:F2} pulgadas.";
        }
    }
}