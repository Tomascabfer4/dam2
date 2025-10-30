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

namespace _02_Button
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            crearBoton();
        }

        private void crearBoton()
        {
            Button btn = new Button();
            btn.Height = 40;
            btn.Width = 120;
            //La barrabaja delante de cada letra se usa para que si el usuario pulsa alt y la letra siguiente a la barrabaja
            //se produzca el evento que este asignado, en este caso es un boton y se llamaria al metodo OnClick que es la pulsacion
            //del boton.
            btn.Content = "_Click Me";
            btn.Background = new SolidColorBrush(Colors.Orange);
            btn.Foreground = new SolidColorBrush(Colors.Black);
            btn.Click += OnClick;
            LayoutRoot.Children.Add(btn);
        }

        private void OnClick(Object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Macaquiño");
        }

    }
}