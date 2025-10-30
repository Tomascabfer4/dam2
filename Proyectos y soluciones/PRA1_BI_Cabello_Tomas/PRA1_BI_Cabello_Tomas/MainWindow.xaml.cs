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

        //Introduce el numero en 
        private void uno_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("1");

        }

        //Introduce el numero en concreto
        private void dos_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("2");
        }

        //Introduce el numero en concreto
        private void tres_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("3");
        }

        //Introduce el numero en concreto
        private void cuatro_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("4");
        }

        //Introduce el numero en concreto
        private void cinco_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("5");
        }

        //Introduce el numero en concreto
        private void seis_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("6");
        }

        //Introduce el numero en concreto
        private void siete_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("7");
        }

        //Introduce el numero en concreto
        private void ocho_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("8");
        }

        //Introduce el numero en concreto
        private void nueve_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("9");
        }

        //Introduce el numero en concreto
        private void cero_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            introducirNumero("0");
        }

        //Simplemente hace la llamada al metodo limpiar ya desarrollado
        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        //Si el resultado no es nulo llama al metodo limpiar, 
        //despues hace la llamada al metodo introducirOperador()
        private void multiplicar_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            introducirOperador(" x ");

        }

        //Si el resultado no es nulo llama al metodo limpiar, 
        //despues hace la llamada al metodo introducirOperador()
        private void resta_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            introducirOperador(" - ");
        }

        //Si el resultado no es nulo llama al metodo limpiar, 
        //despues hace la llamada al metodo introducirOperador()
        private void mas_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            introducirOperador(" + ");
        }

        //Si el resultado no es nulo llama al metodo limpiar, 
        //despues hace la llamada al metodo introducirOperador()
        private void Dividir_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }
            introducirOperador(" / ");
        }

        //Cuando se pulsa el boton se comprueba el valor de la variable operador
        //dependiende de esta se procesara una operacion u otra sobre los datos.
        private void igual_Click(object sender, RoutedEventArgs e)
        {
            pasarString();
            String resultPantalla = "";
            if (operador == " x ")
            {
                resultado = primerdouble * segundodouble;
                resultPantalla = resultado.ToString();
            }
            if (operador == " + ")
            {
                resultado = primerdouble + segundodouble;
                resultPantalla = resultado.ToString();
            }
            if (operador == " - ")
            {
                resultado = primerdouble - segundodouble;
                resultPantalla = resultado.ToString();
            }
            if (operador == " / ")
            {
                resultado = primerdouble / segundodouble;
                resultado = Math.Truncate(resultado * 100) / 100;
                resultPantalla = resultado.ToString();
            }
            limpiar();
            Pantalla.Text = resultPantalla;
        }

        //Comprueba si alguna de las dos variables contiene el simbolo ,
        //si es asi no dejara introducir ninguna mas, sino la introducira 
        //a continuacion del ultimo digito.
        private void coma_Click(object sender, RoutedEventArgs e)
        {
            if (resultado != 0.0) { limpiar(); }

            if (existeOperador())
            {
                if (!segundonumero.Contains(","))
                {
                    segundonumero += ",";
                    Pantalla.Text = Pantalla.Text + ",";
                }
            }
            else
            {
                if (!primernumero.Contains(","))
                {
                    primernumero += ",";
                    Pantalla.Text = Pantalla.Text + ",";
                }
            }
        }
        //Metodo encargado de cambiar el operador de mas a menos o de manera contraria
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

        //Este metodo convierte el valor de las variables primernumero y segundonumero 
        //a otras de tipo double para poder hacer las operaciones correctamente.
        private void pasarString()
        {
            if (primernumero != null && segundonumero != null)
            {
                primerdouble = double.Parse(primernumero);
                segundodouble = double.Parse(segundonumero);
            }
            else
            {
                //Muestra una ventana advirtiendo con elementos graficos que la operacion no es correcta
                MessageBox.Show("Operacion no valida", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

            }

        }

        //Comprueba si en la variable operador ya se ha asignado un valor
        //Utilizado en otros metodos
        private Boolean existeOperador()
        {
            if (operador != null)
            {
                return true;
            }
            return false;
        }
        //Este metodo se a utilizado en otros metodos para resolver problemas
        //Simplemente limpia el valor de todas las variables de la clase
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

        //Este metodo recibe un numero y se encarga de introducirlo en el textbox
        //y de guardarlo en la variable correspondiente para asi poder tratarlo.
        private void introducirNumero(String numero)
        {
            if (existeOperador())
            {
                segundonumero += numero;
                Pantalla.Text = Pantalla.Text + numero;
            }
            else
            {
                primernumero += numero;
                Pantalla.Text = primernumero;
            }
        }

        //Comprueba si el primer numero ha sido introducido y el segundo aun no,
        //si esto se cumple se muestra el operador.
        private void introducirOperador(String simbolo)
        {
            if (primernumero != null && segundonumero == null)
            {
                operador = simbolo;
                Pantalla.Text = Pantalla.Text + operador;
            }
        }

    }
}