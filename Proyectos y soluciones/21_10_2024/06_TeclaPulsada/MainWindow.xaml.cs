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

namespace _06_TeclaPulsada
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private HashSet<Key> pressedkeys = new HashSet<Key>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (!pressedkeys.Contains(e.Key)) { pressedkeys.Add(e.Key); }
            StringBuilder sb = new StringBuilder();
            foreach (Key key in pressedkeys)
            {
                sb.Append($"{key.ToString()} (Enum: {(int)key}");
                if (!key.Equals(pressedkeys.Last()))
                {
                    sb.Append(" + ");
                }
            }
            KeyPressTextBlock.Text = sb.ToString();

        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (pressedkeys.Contains(e.Key))
            {
                pressedkeys.Remove(e.Key);
            }
            if (pressedkeys.Count == 0)
            {
                KeyPressTextBlock.Text = "No hay teclas presionadas";
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                foreach (Key key in pressedkeys)
                {
                    sb.Append($"{key.ToString()} (Enum: {(int)key}");
                    if (!key.Equals(pressedkeys.Last()))
                    {
                        sb.Append(" + ");
                    }
                }
                KeyPressTextBlock.Text = sb.ToString();
            }


        }
    }
}