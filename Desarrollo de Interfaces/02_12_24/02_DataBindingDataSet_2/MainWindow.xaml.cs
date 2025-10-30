using Microsoft.Win32;
using System.Configuration;
using System;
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

namespace _02_DataBindingDataSet_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DataSet vehiculosDataSet;

        public MainWindow()
        {
            InitializeComponent();
            vehiculosDataSet = CrearTablasDeVehiculos();
            /*
            Qué es DefaultView:
            Es un objeto DataView asociado a la tabla.
            DataView permite aplicar características adicionales a la tabla como filtros, ordenaciones 
            y vistas personalizadas de los datos.
            En este caso, el ListBox se vincula a los registros procesados según la configuración del DataView.
            Ventajas
            Puedes filtrar los datos, como mostrar solo las motos de cierta marca:
            vehiculosDataSet.Tables["Motos"].DefaultView.RowFilter = "Marca = 'Honda'";
            
            Puedes ordenarlos fácilmente:
            vehiculosDataSet.Tables["Motos"].DefaultView.Sort = "Cilindrada DESC";
        
            Resultado:

            El ListBox mostrará los datos filtrados y ordenados automáticamente según el DataView.

            */
            DataContext = vehiculosDataSet.Tables["Motos"].DefaultView; // Vista inicial: Motos
            /* Si no se pone DefualtView también funciona, pero:
             Qué es DataTable:

             Es la tabla completa, con todos los registros y columnas sin procesar.
             No ofrece características adicionales como filtros o ordenaciones integradas.
             
            Comportamiento del binding:
            El ListBox podría no funcionar como se espera porque DataTable no implementa IEnumerable directamente.
            Para vincular correctamente, tendrías que trabajar con las filas explícitamente:
            
            <ListBox ItemsSource="{Binding Rows}" />
            Desventajas:
            Si necesitas filtrar o ordenar, tendrías que hacerlo manualmente en lugar de aprovechar las capacidades de DefaultView.
            */

            //DataContext = vehiculosDataSet.Tables["Motos"]; // Vista inicial: Motos

        }

        private DataSet CrearTablasDeVehiculos()
        {
            DataSet dataSet = new DataSet();

            // Crear tabla "Motos"
            DataTable motosTable = new DataTable("Motos");
            motosTable.Columns.Add("Matrícula", typeof(string));
            motosTable.Columns.Add("Marca", typeof(string));
            motosTable.Columns.Add("Modelo", typeof(string));
            motosTable.Columns.Add("Cilindrada", typeof(int));
            motosTable.Rows.Add("1234ABC", "Yamaha", "YZF-R3", 321);
            motosTable.Rows.Add("5678DEF", "Honda", "CB500F", 471);
            motosTable.Rows.Add("9101GHI", "Suzuki", "GSX250R", 248);
            motosTable.Rows.Add("1123JKL", "Kawasaki", "Ninja 400", 399);
            motosTable.Rows.Add("1314MNO", "Ducati", "Panigale V2", 955);
            motosTable.Rows.Add("1516PQR", "BMW", "G310R", 313);
            motosTable.Rows.Add("1718STU", "KTM", "RC 390", 373);
            motosTable.Rows.Add("1920VWX", "Triumph", "Street Triple", 765);
            motosTable.Rows.Add("2122YZA", "Harley-Davidson", "Street 750", 749);
            motosTable.Rows.Add("2324BCD", "Aprilia", "RS 660", 659);

            // Crear tabla "Coches"
            DataTable cochesTable = new DataTable("Coches");
            cochesTable.Columns.Add("Matrícula", typeof(string));
            cochesTable.Columns.Add("Marca", typeof(string));
            cochesTable.Columns.Add("Modelo", typeof(string));
            cochesTable.Columns.Add("Cilindrada", typeof(int));
            cochesTable.Rows.Add("0001AAA", "Toyota", "Corolla", 1800);
            cochesTable.Rows.Add("0002BBB", "Ford", "Focus", 1600);
            cochesTable.Rows.Add("0003CCC", "Volkswagen", "Golf", 1400);
            cochesTable.Rows.Add("0004DDD", "Honda", "Civic", 2000);
            cochesTable.Rows.Add("0005EEE", "Mazda", "3", 2000);
            cochesTable.Rows.Add("0006FFF", "BMW", "Serie 3", 2200);
            cochesTable.Rows.Add("0007GGG", "Mercedes", "Clase A", 1500);
            cochesTable.Rows.Add("0008HHH", "Audi", "A4", 1800);
            cochesTable.Rows.Add("0009III", "Seat", "León", 1600);
            cochesTable.Rows.Add("0010JJJ", "Peugeot", "308", 1400);

            dataSet.Tables.Add(motosTable);
            dataSet.Tables.Add(cochesTable);

            return dataSet;
        }

        // Versión sin filtros
        /*
        private void VistaMotos_Click(object sender, RoutedEventArgs e)
        {
            DataContext = vehiculosDataSet.Tables["Motos"].DefaultView; // Cambiar a la tabla de Motos
            //DataContext = vehiculosDataSet.Tables["Motos"]; // Cambiar a la tabla de Motos

        }

        private void VistaCoches_Click(object sender, RoutedEventArgs e)
        {
            DataContext = vehiculosDataSet.Tables["Coches"].DefaultView; // Cambiar a la tabla de Coches
        }
        */

        // Versión con filtros
        private void VistaMotos_Click(object sender, RoutedEventArgs e)
        {
            vehiculosDataSet.Tables["Motos"].DefaultView.RowFilter = ""; // Limpiar filtro
            DataContext = vehiculosDataSet.Tables["Motos"].DefaultView; // Cambiar a la tabla de Motos
        }

        private void VistaCoches_Click(object sender, RoutedEventArgs e)
        {
            vehiculosDataSet.Tables["Coches"].DefaultView.RowFilter = ""; // Limpiar filtro
            DataContext = vehiculosDataSet.Tables["Coches"].DefaultView; // Cambiar a la tabla de Coches
        }

        private void FiltrarPorMarca_Click(object sender, RoutedEventArgs e)
        {
            string marcaFiltro = MarcaFilterTextBox.Text.Trim(); // Texto del TextBox para filtrado
            if (string.IsNullOrEmpty(marcaFiltro))
            {
                MessageBox.Show("Introduce una marca para filtrar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Aplico filtro a la tabla actualmente vinculada
            DataView vistaActual = DataContext as DataView;
            if (vistaActual != null)
            {
                vistaActual.RowFilter = $"Marca LIKE '%{marcaFiltro}%'"; // Filtrar por marca
            }
        }
    }
}