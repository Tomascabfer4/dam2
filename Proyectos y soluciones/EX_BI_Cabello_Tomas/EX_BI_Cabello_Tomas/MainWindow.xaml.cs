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

namespace EX_BI_Cabello_Tomas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            abrirLogin();
            //creacionBotones();

        }

        private void abrirLogin()
        {
            Login login = new Login();
            login.ShowDialog();
        }
        private void creacionBotones()
        {
            Button abrirFichero = new Button();
            abrirFichero.Content = "Abrir Fichero";
            Button guardarFichero = new Button();
            guardarFichero.Content = "Guardar Fichero";
            Button imprimirFichero = new Button();
            imprimirFichero.Content = "Imprimir Fichero";
        }

        private void AbrirFichero_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.DefaultExt = ".txt";
            dlg.Filter = "Text documents (.txt)|*.txt";
            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
                string filename = dlg.FileName;
                MessageBox.Show(filename);
            }
        }

        private void GuardarFichero_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.DefaultExt = ".txt";
            dlg.Filter = "Text documents (.txt)|*.txt";
            if (dlg.ShowDialog() == true)
            {
                string filename = dlg.FileName;
            }
        }

        private void ImprimirFichero_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.PrintDialog dlg = new System.Windows.Controls.PrintDialog();
            dlg.PageRangeSelection = PageRangeSelection.AllPages;
            dlg.UserPageRangeEnabled = true;
            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
            }
        }
    }
}