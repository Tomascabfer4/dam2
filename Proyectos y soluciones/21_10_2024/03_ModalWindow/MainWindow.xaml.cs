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

namespace _03_ModalWindow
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

        private void ModalWindowButton_Click(object sender, RoutedEventArgs e)
        {
            Window childWindow = new Window();
            childWindow.Owner = this;
            childWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            childWindow.Show();
        }
    }
}