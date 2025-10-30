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

namespace _40_EjercicioToolBar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Asociar el manejador del evento después de inicializar los componentes
            // Para evitar el NullPointerException en los eventos de inicialización
            // de componentes.
            FontSizeComboBox.SelectionChanged += FontSizeComboBox_SelectionChanged;
        }

        private void FontSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontSizeComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                if (double.TryParse(selectedItem.Content.ToString(), out double fontSize))
                {
                    // Con esto lo aplicaría a todo el TextBox
                    //SampleTextBox.FontSize = fontSize;
                    // Aplica el tamaño de fuente al texto seleccionado
                    SampleTextBox.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, fontSize);
                }
            }
        }
    }
}