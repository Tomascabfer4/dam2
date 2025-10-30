using System.Globalization;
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

namespace OBS1_BII_Cabello_Tomas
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

        private void BotonSelecDia_Click(object sender, RoutedEventArgs e)
        {
            //Limpiamos los dias seleccionados del calendario
            Calendario.SelectedDates.Clear();
            //Comprobamos que el textbox no este vacio
            if (string.IsNullOrWhiteSpace(SelecDia.Text))
            {
                MessageBox.Show("Introduce una o más fechas separadas por comas.");
            }
            //Creamos el array dias que guardará los dias introduccidos por el usuario en el textbox separados por comas
            string[] dias = SelecDia.Text.Split(',');
            //Recorremos el array y lo añadimos al calendario
            foreach (string dia in dias)
            {
                if (DateTime.TryParse(dia.Trim(), out DateTime fecha))
                {
                    Calendario.SelectedDates.Add(fecha);
                }
            }
        }

        private void BotonTacharDia_Click(object sender, RoutedEventArgs e)
        {
            //Limpiamos los dias tachados del calendario
            Calendario.BlackoutDates.Clear();
            //Comprobamos que el textbox no este vacio
            if (string.IsNullOrWhiteSpace(TacharDia.Text))
            {
                MessageBox.Show("Introduce una o más fechas separadas por comas.");
            }
            //Creamos el array dias que guardará los dias introduccidos por el usuario en el textbox separados por comas
            string[] dias = TacharDia.Text.Split(',');
            //Recorremos el array y lo añadimos al calendario
            foreach (string dia in dias)
            {
                if (DateTime.TryParse(dia.Trim(), out DateTime fecha))
                {
                    Calendario.BlackoutDates.Add(new CalendarDateRange(fecha));
                }
            }
        }

        private void BotonRango_Click(object sender, RoutedEventArgs e)
        {
            string formato = "dd/MM/yyyy"; // Formato por defecto
            // Se comprueba que los TextBox no estan vacíos
            if (string.IsNullOrWhiteSpace(PrimerRango.Text) || string.IsNullOrWhiteSpace(SegundoRango.Text))
            {
                MessageBox.Show("Antes debes introducir las dos fechas");
                return;
            }
            // Intenta convertir el contenido de los dos textbox y lo guarda en primerafecha y segundafecha
            DateTime.TryParseExact(PrimerRango.Text, formato, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime primeraFecha);
            DateTime.TryParseExact(SegundoRango.Text, formato, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime segundaFecha);
            // Limpiar las fechas seleccionadas previamente
            Calendario.SelectedDates.Clear();
            // Agregar el rango de fechas al calendario
            Calendario.DisplayDate = primeraFecha;
            Calendario.DisplayDateStart = primeraFecha;
            Calendario.DisplayDateEnd = segundaFecha;
        }


        private void BotonPrimerDia_Click(object sender, RoutedEventArgs e)
        {
            //Convertimos el texto del textBox a minusculas para no dar problemas
            //Y metemos cada dia de la semana en un case para que se actualice segun lo escriba el usuario
            string diaSemana = PrimerDia.Text;
            switch (diaSemana.ToLower())
            {
                case "lunes":
                    Calendario.FirstDayOfWeek = DayOfWeek.Monday;
                    break;
                case "martes":
                    Calendario.FirstDayOfWeek = DayOfWeek.Tuesday;
                    break;
                case "miercoles":
                    Calendario.FirstDayOfWeek = DayOfWeek.Wednesday;
                    break;
                case "jueves":
                    Calendario.FirstDayOfWeek = DayOfWeek.Thursday;
                    break;
                case "viernes":
                    Calendario.FirstDayOfWeek = DayOfWeek.Friday;
                    break;
                case "sabado":
                    Calendario.FirstDayOfWeek = DayOfWeek.Saturday;
                    break;
                case "domingo":
                    Calendario.FirstDayOfWeek = DayOfWeek.Sunday;
                    break;
            }
        }

        private void BotonReiniciar_Click(object sender, RoutedEventArgs e)
        {
            //Limpiamos los dias seleccionamos
            Calendario.SelectedDates.Clear();
            //Limpiamos los dias tachados
            Calendario.BlackoutDates.Clear();
            //Dejamos como lunes el primer dia de la semana
            Calendario.FirstDayOfWeek = DayOfWeek.Monday;
            //Reseteamos todos los dias del calendario
            Calendario.DisplayDate = DateTime.Now;
            Calendario.DisplayDateStart = DateTime.MinValue;
            Calendario.DisplayDateEnd = DateTime.MaxValue;
        }

        private void Calendario_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Calendario.SelectedDate.HasValue)
            {
                //Para escribir la fecha en español en formato largo
                DateTime fechaSelec = Calendario.SelectedDate.Value;
                LetrasDebajo.Text = fechaSelec.ToString("D", new CultureInfo("es-ES"));
            }
        }
    }
}