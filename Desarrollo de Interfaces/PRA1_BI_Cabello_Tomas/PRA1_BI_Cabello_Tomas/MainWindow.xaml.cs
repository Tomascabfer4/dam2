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

namespace PRA1_BI_Cabello_Tomas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private String primernumero = null;
        private String segundonumero = null;
        private String operador = null;
        double primerdouble = 0.0;
        double segundodouble = 0.0;
        double resultado = 0.0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void uno_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "1";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "1" + segundonumero;
            }
            else
            {
                primernumero = "1" + primernumero;
                Pantalla.Text = primernumero;
            }

        }

        private void dos_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "2";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "2" + segundonumero;
            }
            else
            {
                primernumero = "2" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void tres_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "3";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "3" + segundonumero;
            }
            else
            {
                primernumero = "3" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void cuatro_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "4";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "4" + segundonumero;
            }
            else
            {
                primernumero = "4" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void cinco_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "5";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "5" + segundonumero;
            }
            else
            {
                primernumero = "5" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void seis_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "6";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "6" + segundonumero;
            }
            else
            {
                primernumero = "6" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void siete_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "7";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "7" + segundonumero;
            }
            else
            {
                primernumero = "7" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void ocho_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "8";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "8" + segundonumero;
            }
            else
            {
                primernumero = "8" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void nueve_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "9";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "9" + segundonumero;
            }
            else
            {
                primernumero = "9" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void cero_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                segundonumero = "0";
                Pantalla.Text = Pantalla.Text + segundonumero;
                segundonumero = "0" + segundonumero;
            }
            else
            {
                primernumero = "0" + primernumero;
                Pantalla.Text = primernumero;
            }
        }

        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void multiplicar_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            if (primernumero != null && segundonumero == null)
            {
                operador = " x ";
                Pantalla.Text = Pantalla.Text + operador;
            }

        }

        private void resta_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            if (primernumero != null && segundonumero == null)
            {
                operador = " - ";
                Pantalla.Text = Pantalla.Text + operador;
            }
        }

        private void mas_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            if (primernumero != null && segundonumero == null)
            {
                operador = " + ";
                Pantalla.Text = Pantalla.Text + operador;
            }
        }

        private void Dividir_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            if (primernumero != null && segundonumero == null)
            {
                operador = " / ";
                Pantalla.Text = Pantalla.Text + operador;
            }
        }

        private void igual_Click(object sender, RoutedEventArgs e)
        {
            pasarString();
            if (operador == " x ")
            {
                resultado = primerdouble * segundodouble;
                Pantalla.Text = resultado.ToString();
            }
            if (operador == " + ")
            {
                resultado = primerdouble + segundodouble;
                Pantalla.Text = resultado.ToString();
            }
            if (operador == " - ")
            {
                resultado = primerdouble - segundodouble;
                Pantalla.Text = resultado.ToString();
            }
            if (operador == " / ")
            {
                resultado = primerdouble / segundodouble;
                resultado = Math.Truncate(resultado * 100) / 100;
                Pantalla.Text = resultado.ToString();
            }
        }

        private void coma_Click(object sender, RoutedEventArgs e)
        {
            primernumero = primernumero + ",";
            Pantalla.Text = primernumero;
        }

        private void masmenos_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            if (primernumero != null && segundonumero != null)
            {
                if (operador == " + ")
                {
                    operador = " - ";
                    Pantalla.Text = primernumero + operador + segundonumero;
                }
                else
                {
                    if (operador == " - ")
                    {
                        operador = " + ";
                        Pantalla.Text = primernumero + operador + segundonumero;
                    }
                }
            }
        }

        private void pasarString()
        {
            if (primernumero != null && segundonumero != null)
            {
                primerdouble = double.Parse(primernumero);
                segundodouble = double.Parse(segundonumero);
            }
            else
            {
                MessageBox.Show("ERROR, No se ha podido pasar de String a double");
            }

        }

        private Boolean existeOperador()
        {
            if (operador != null)
            {
                return true;
            }
            return false;
        }

        private void limpiar()
        {
            primernumero = null;
            segundonumero = null;
            operador = null;
            primerdouble = 0.0;
            segundodouble = 0.0;
            Pantalla.Text = null;
            resultado = 0.0;
        }

    }
}