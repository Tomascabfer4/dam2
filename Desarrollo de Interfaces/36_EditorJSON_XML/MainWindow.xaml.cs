using Microsoft.Win32;
using System.IO;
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

namespace _36_EditorJSON_XML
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
        private void NewCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Parameter is string format)
            {
                if (format == "JSON")
                {
                    TextBoxContent.Text = "{\n  \"example\": \"value\"\n}";
                }
                else if (format == "XML")
                {
                    TextBoxContent.Text = "<root>\n  <example>value</example>\n</root>";
                }
            }
        }

        private void OpenCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                //Filter = "JSON Files (*.json)|*.json|XML Files (*.xml)|*.xml|All Files (*.*)|*.*"
                Filter = "Archivos JSON o XML (*.json, *.xml)|*.json;*.xml|Todos los archivos (*.*)|*.*"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                TextBoxContent.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        private void SaveCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos JSON o XML (*.json, *.xml)|*.json;*.xml|Todos los archivos (*.*)|*.*"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, TextBoxContent.Text);
            }
        }
        private void ExitCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Lo dicho respecto al CanExecute: si ya definimos el manejador asociado
        // al comando con el Executed, no tiene mucho sentido habilitar el MenuItem,
        // aunque se puede hacer
        /*
        private void Command_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }
        */
    }
}