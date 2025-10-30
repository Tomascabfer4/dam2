using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Ejercicio02
{
    /// <summary>
    /// Lógica de interacción para VentanaTextBox.xaml
    /// </summary>
    public partial class VentanaTextBox : Window
    {
        private string textusuario;

        public string GetTextusuario()
        {
            return textusuario;
        }

        public VentanaTextBox()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            textusuario = textBox.Text;
            DialogResult = true;
            Close();
        }
    }
}
