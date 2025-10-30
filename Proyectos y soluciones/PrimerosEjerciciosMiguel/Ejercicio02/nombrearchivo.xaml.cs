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
    /// Lógica de interacción para nombrearchivo.xaml
    /// </summary>
    public partial class nombrearchivo : Window
    {
        private string nombretxt;

        public string Getnombretxt()
        {
            return nombretxt;
        }
        public nombrearchivo()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            nombretxt = textBox.Text;
            DialogResult = true;
            Close();
        }
    }
}
