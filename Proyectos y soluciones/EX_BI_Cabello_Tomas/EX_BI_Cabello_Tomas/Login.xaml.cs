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

namespace EX_BI_Cabello_Tomas
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
            Uri iconUri = new Uri("pack://application:,,,/Resources/logo_blanco.ico", UriKind.RelativeOrAbsolute);
            this.Icon = BitmapFrame.Create(iconUri);
        }

        private void ButtonRectangle_Click(object sender, RoutedEventArgs e)
        {
            string usuario = "examen";
            string passwd = "deint";
            if (primertextbox.Text != usuario && segundotextbox.Text != passwd)
            {
                MessageBox.Show("Usuario o contraseña invalidos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show("Bienvenido");
                Close();
            }
        }
    }
}
