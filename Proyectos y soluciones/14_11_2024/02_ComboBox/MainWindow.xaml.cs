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

namespace _02_ComboBox
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ComboBoxControl.ItemsSource = LoadComboBoxData();
            string texto = "Coffee";
            //Primeramente casteamos los elementos del comboBox a objetos y lo metemos en una lista,
            //luego llamamos al metodo toString() de cada objeto de la lista y lo comparamos con la
            //variable texto, si coincide con algun elemento de la lista se le asignará a la variable
            //indice el indice del elemento que coincida con el texto expecificado, si no devuelve -1.
            int indice = ComboBoxControl.Items.Cast<object>().ToList().
                FindIndex(item => item.ToString() == texto);
            if (indice >= 0)
            {
                ComboBoxControl.SelectedIndex = indice;
            }
            else
            {
                MessageBox.Show("El texto especificado no existe como elemento del combo");
            }
        }

        private void AddButton_AddItems(object sender, RoutedEventArgs e)
        {
            ComboBoxControl.Items.Add(TextBoxControl.Text);
        }

        private void DeleteButton_DeleteItems(object sender, RoutedEventArgs e)
        {
            ComboBoxControl.Items.RemoveAt(ComboBoxControl.Items.IndexOf(ComboBoxControl.SelectedItem));
        }

        private string[] LoadComboBoxData()
        {
            string[] listOfBevrages =
            {
                "Coffee",
                "Tea",
                "Orange Juice",
                "Milk",
                "Mango Shake",
                "Iced Tea",
                "Soda",
                "Water"
            };
            return listOfBevrages;
        }


    }
}