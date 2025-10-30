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

namespace _03_CodingResources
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

        private void creaRecursos()
        {

            this.Resources.Add("YellowSolidBrush", Brushes.Yellow);
            this.Resources.Add("RedBorderBrush", Brushes.Red);
        }

        private void asignaRecursos()
        {
            button1.Background = (Brush)this.FindResource("YellowSolidBrush");
            button1.BorderBrush = (Brush)this.FindResource("RedBorderBrush");
        }

        private void Window_Initialized(object sender, EventArgs e)
        {
            creaRecursos();

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            asignaRecursos();
        }
    }
}