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

namespace Ejemplo3ScottPlot
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            double[] values = { 5, 2, 8, 4, 8 };
            var pie = WpfPlot1.Plot.Add.Pie(values);
            pie.ExplodeFraction = .1;

            // hide unnecessary plot components
            WpfPlot1.Plot.Axes.Frameless();
            WpfPlot1.Plot.HideGrid();

            WpfPlot1.Refresh();
        }
    }
}