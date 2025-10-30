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
using System.Timers;
using ScottPlot;
using ScottPlot.Plottables;
//Actualización de gráficas con un timer
//Gráfico scottplot AxisLine
namespace Ejemplo4ScottPlot
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private System.Timers.Timer temporizador;
        private int segundos = 0;
        private DataLogger logger;

        public MainWindow()
        {
            InitializeComponent();
            //creamos un DataLogger o registrador de datos
            //clase que se utiliza para guardar conjuntos de datos asociados a un gráfico
            logger = WpfPlot1.Plot.Add.DataLogger();
            //cargamos el gráfico para el instante 0
            cargarGrafico(0);
            //Vamos a crear un temporizador con la clase 
            cargarTemporizador();
        }
        private void cargarTemporizador()
        {

            temporizador = new System.Timers.Timer(500);
            temporizador.Elapsed += funcionPeriodica; // Evento que se dispara al completar el intervalo
            temporizador.AutoReset = true; // Permitir que el temporizador se reinicie automáticamente
            temporizador.Enabled = true; // Habilitar el temporizador

        }
        private void funcionPeriodica(Object source, ElapsedEventArgs e)
        {
            segundos++;
            cargarGrafico(segundos);

        }
        private void cargarGrafico(int ejeX)
        {
            //logger.Add(ejeX)
            Random numeroAleatorio = new Random();
            double y = numeroAleatorio.Next(4);
            logger.Add(ejeX, y);

            WpfPlot1.Refresh();
        }
    }
}