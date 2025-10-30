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

namespace _01_ListBox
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

        private void ButtonAddItem_Click(object sender, RoutedEventArgs e)
        {
            ListBoxBeverage.Items.Add(TextBoxBeverage.Text);
        }

        private void ButtonDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            ListBoxBeverage.Items.Remove(ListBoxBeverage.SelectedItem);

        }
    }
}