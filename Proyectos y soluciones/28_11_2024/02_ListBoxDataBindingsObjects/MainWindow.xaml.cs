using System.Collections;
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

namespace _02_ListBoxDataBindingsObjects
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

        public ArrayList myDataList { get; set; }
        public string currentItemText { get; set; }
        public int currentItemIndex { get; set; }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Cargamos los datos del ListBox en la variable de tipo Array
            myDataList = LoadListBoxData();
            // Cargamos el ListBox de la izquierda con los datos del array descritos en el metodo de abajo
            ListBoxLeft.ItemsSource = LoadListBoxData();
        }
        /// <summary>
        /// Generamos en el array una serie de datos
        /// </summary>
        /// <returns></returns>
        private ArrayList LoadListBoxData()
        {
            ArrayList itemsList = new ArrayList();
            itemsList.Add("Coffee");
            itemsList.Add("Tea");
            itemsList.Add("Orange Juice");
            itemsList.Add("Milk");
            itemsList.Add("Mango Shake");
            itemsList.Add("Iced Tea");
            itemsList.Add("Soda");
            itemsList.Add("Water");
            return itemsList;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Busca el string del valor seleccionado y el indice del listbox izquierdo
            currentItemText = ListBoxLeft.SelectedValue.ToString();
            currentItemIndex = ListBoxLeft.SelectedIndex;

            // Mete en el listbox derecho el item seleccionado de la izquierda
            ListBoxRight.Items.Add(currentItemText);
            // Borra del array el item seleccionado
            if (myDataList != null)
            {
                myDataList.RemoveAt(currentItemIndex);
            }

            // Refrescamos el array
            ApplyDataBinding();
        }


        /// <summary>
        /// Refreshes data binding 
        /// </summary>
        private void ApplyDataBinding()
        {
            ListBoxLeft.ItemsSource = null;
            // Enlaza el array con el listbox
            ListBoxLeft.ItemsSource = myDataList;
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            // // Busca el string del valor seleccionado y el indice del listbox derecho
            currentItemText = ListBoxRight.SelectedValue.ToString();
            currentItemIndex = ListBoxRight.SelectedIndex;
            // Añade al array el elemento seleccionado del listbox derecho
            myDataList.Add(currentItemText);
            // Elimina el elemento del listbox derecho
            ListBoxRight.Items.RemoveAt(ListBoxRight.Items.IndexOf(ListBoxRight.SelectedItem));
            // ReRefrescamos el array
            // Esto hara que el elemento borrado se vuelva a cargar en el listbox izquierdo,
            // porque lo hemos añadido al array de la clase
            ApplyDataBinding();
        }
    }
}