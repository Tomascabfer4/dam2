using System.Net;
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

namespace ArrayConAnnadirYEliminar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        String[] AuthorList = { "Coffie", "Tea", "Orange Juice", "Milk", "Iced Tea" };
        public MainWindow()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            Array.Resize(ref AuthorList, AuthorList.Length + 1);
            AuthorList[AuthorList.Length - 1] = TextBoxUserInput.Text;
            ListBoxItems.ItemsSource = TextBoxUserInput.Text;
        }
        
    }
}