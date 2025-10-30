using System.Data;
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

namespace _01_DataBindingDataset
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataSet motoDataSet = CrearTablaDeMotos();
            DataContext = motoDataSet;
        }

        private DataSet CrearTablaDeMotos()
        {
            DataSet ds = new DataSet();
            DataTable tablaMotos = new DataTable("Motos");
            tablaMotos.Columns.Add("Matrícula", typeof(string));
            tablaMotos.Columns.Add("Marca", typeof(String));
            tablaMotos.Columns.Add("Modelo", typeof(String));
            tablaMotos.Columns.Add("Cilindrada", typeof(int));

            tablaMotos.Rows.Add("1234ABC", "Yamaha", "YZF-R3", 321);
            tablaMotos.Rows.Add("3543ADF", "Suzuki", "Address", 800);
            tablaMotos.Rows.Add("5634DFG", "Honda", "CBR", 500);
            tablaMotos.Rows.Add("1111BDF", "Harley-Davidson", "Fat Boy", 1400);

            ds.Tables.Add(tablaMotos);
            return ds;

        }
    }
}