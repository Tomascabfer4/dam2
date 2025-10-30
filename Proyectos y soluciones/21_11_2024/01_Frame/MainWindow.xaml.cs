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

namespace _01_Frame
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

        private void ButtonNavigation_Click(object sender, RoutedEventArgs e)
        {
            //EJEMPLO 1
            //FrameUserControl.Navigate(new System.Uri("FrameExample.xaml", UriKind.RelativeOrAbsolute));
            FrameUserControl.Source = new Uri("http://www.c-sharpcorner.com/Default.aspx", UriKind.Absolute);
        }
    }
}