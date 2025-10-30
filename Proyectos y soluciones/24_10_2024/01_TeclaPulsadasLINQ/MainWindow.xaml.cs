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

namespace _01_TeclaPulsadasLINQ
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //Lista para almacenar las teclas presionadas
        private HashSet<Key> pressedKeys = new HashSet<Key>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (!pressedKeys.Contains(e.Key))
            {
                pressedKeys.Add(e.Key);
            }
            if (pressedKeys.Count > 1)
            {
                string keys = string.Join(" + ", pressedKeys.Select(key => $"{key.ToString()} (Enum: {(int)key})"));
                KeyPressedTextBlock.Text = $"Combinacion de teclas: {keys}";
            }
            else
            {
                Key keyPressed = pressedKeys.First();
                KeyPressedTextBlock.Text = $"Tecla presionada: {keyPressed.ToString()} (Enum: {(int)keyPressed})";
            }

        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (pressedKeys.Contains(e.Key))
            {
                pressedKeys.Remove(e.Key);
            }
            if (pressedKeys.Count > 0)
            {
                KeyPressedTextBlock.Text = "No hay teclas presionadas";
            }
            else if (pressedKeys.Count == 1)
            {
                Key keyPressed = pressedKeys.First();
                KeyPressedTextBlock.Text = $"Tecla presionada: {keyPressed.ToString()} (Enum: {(int)keyPressed})";
            }
            else
            {
                string keys = string.Join(" + ", pressedKeys.Select(key => $"{key.ToString()} (Enum: {(int)key})"));
                KeyPressedTextBlock.Text = $"Combinacion de teclas: {keys}";
            }
        }
    }
}