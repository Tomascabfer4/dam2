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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pureba2
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
           
           
            InitializeComponent();
            
            this.btnCambiar.Content = "CAMBIAR DATOS";
            Console.WriteLine("hola");
        }

        private void btnCambiar_Click(object sender, RoutedEventArgs e)
        {
            this.lblMostrar.Content = this.txtIntroducir.Text;
            Ventana2 ventana = new Ventana2();
            ventana.ShowDialog();
        }

       

        private void lblMostrarPasarRaton(object sender, MouseEventArgs e)
        {
            this.lblMostrar.Content = "Ratón dentro";
        }

        private void lblMostrarTextoAnterior(object sender, MouseEventArgs e)
        {
            this.lblMostrar.Content = this.txtIntroducir.Text;
        }

        /*Modificar otras propiedades más complejas como el color del texto, tamaño del control, etc
         * Hacer que el control vuelva como estaba cuando el ratón salga del mismo
         * ¿Cómo pasarías datos desde una ventana a otra? ¿Qué se te ocurre?*/
    }
}
