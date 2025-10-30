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

namespace _01_ButtonEvents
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

        private void DrawCircleButton_Click(object sender, RoutedEventArgs e)
        {
            // creates a Circle
            Ellipse circle = new Ellipse();
            circle.Width = 200;
            circle.Height = 200;
            circle.Fill = new SolidColorBrush(Colors.Yellow);
            circle.Stroke = new SolidColorBrush(Colors.Black);
            circle.StrokeThickness = 4;
            LayoutRoot.Children.Add(circle);
        }

        private void DrawCircleButton_MouseEnter(object sender, MouseEventArgs e)
        {
            DrawCircleButton.Content = "Dibuja circulo";
            DrawCircleButton.Background = new SolidColorBrush(Colors.SkyBlue);
            DrawCircleButton.Foreground = new SolidColorBrush(Colors.Green);
        }
        private void DrawCircleButton_MouseLeave(object sender, MouseEventArgs e)
        {
            DrawCircleButton.Content = "";
        }

    }
}