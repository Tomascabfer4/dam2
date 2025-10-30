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
            Calendario.SelectedDates.Clear();

            if (string.IsNullOrWhiteSpace(SelecDia.Text))
            {
                MessageBox.Show("Introduce una o más fechas separadas por comas.");
            }

            string[] dias = SelecDia.Text.Split(',');
            foreach (string dia in dias)
            {
                if (DateTime.TryParse(dia.Trim(), out DateTime fecha))
                {
                    Calendario.SelectedDate = fecha;
                }
            }
        }

        private void BotonTacharDia_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BotonRango_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BotonPrimerDia_Click(object sender, RoutedEventArgs e)
        {
            string diaSemana = PrimerDia.Text;
            switch (diaSemana.ToLower())
            {
                case "lunes":
                    Calendario.FirstDayOfWeek = DayOfWeek.Friday;
                    break;
                case "martes":
                    Calendario.FirstDayOfWeek = DayOfWeek.Monday;
                    break;
                case "miercoles":
                    Calendario.FirstDayOfWeek = DayOfWeek.Saturday;
                    break;
                case "jueves":
                    Calendario.FirstDayOfWeek = DayOfWeek.Sunday;
                    break;
                case "viernes":
                    Calendario.FirstDayOfWeek = DayOfWeek.Thursday;
                    break;
                case "sabado":
                    Calendario.FirstDayOfWeek = DayOfWeek.Tuesday;
                    break;
                case "domingo":
                    Calendario.FirstDayOfWeek = DayOfWeek.Wednesday;
                    break;
            }
        }

        private void BotonReiniciar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Calendario_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Calendario.SelectedDate.HasValue)
            {
                DateTime fechaSelec = Calendario.SelectedDate.Value;
                LetrasDebajo.Text = fechaSelec.ToString("D", new CultureInfo("es-ES"));
            }
        }
    }
}