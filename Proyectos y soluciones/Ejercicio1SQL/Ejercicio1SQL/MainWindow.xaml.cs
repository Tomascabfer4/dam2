using System.Data.SQLite;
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

namespace Ejercicio1SQL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private String nombreBaseDeDatos = "Coches";
        private String cadenaDeConexion = null;
        private static SQLiteConnection conexionALaBaseDeDatos = null;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void FormularioPrincipalCargado(object sender, RoutedEventArgs e)
        {
            //Método que se ejecuta justo después de que este formulario se carge (visualice)

            conectarBaseDeDatos();
            crearTablas();

        }


        private void conectarBaseDeDatos()
        {
            cadenaDeConexion = "Data Source=" + nombreBaseDeDatos;
            conexionALaBaseDeDatos = new SQLiteConnection(cadenaDeConexion);
            conexionALaBaseDeDatos.Open();
            MessageBox.Show("Se ha establecido correctamente la conexión a la base de datos", "Conectada", MessageBoxButton.OK, MessageBoxImage.Information);
            conexionALaBaseDeDatos.Close();
        }

        private void crearTablas()
        {
            conexionALaBaseDeDatos.Open();

            string nombreTabla = "Coches";
            string cadenaParaComprobarTabla = @"
                SELECT name 
                FROM  sqlite_master 
                WHERE type='table' AND name='" + nombreTabla + "';";

            SQLiteCommand comando = new SQLiteCommand(cadenaParaComprobarTabla, conexionALaBaseDeDatos);

            var resultado = comando.ExecuteScalar();
            if (resultado != null)
                MessageBox.Show("No se ha creado la tabla " + nombreTabla + " , porque ya existe", "No creada", MessageBoxButton.OK, MessageBoxImage.Information);
            else
            {

                string consultaParaCrearTabla = @"CREATE TABLE IF NOT EXISTS " + nombreTabla + " (Coches INTEGER PRIMARY KEY AUTOINCREMENT,Nombre TEXT NOT NULL,Edad INTEGER NOT NULL)";

                SQLiteCommand comandoSQL = new SQLiteCommand(consultaParaCrearTabla, conexionALaBaseDeDatos);

                comandoSQL.ExecuteNonQuery();

                MessageBox.Show("Se ha creado la tabla " + nombreTabla + " con exito", "Creada", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            conexionALaBaseDeDatos.Close();
        }

        private void insertarNuevoRegistro()
        {

            conexionALaBaseDeDatos.Open();

            string sql = "INSERT INTO Coches (Nombre, Edad) VALUES (@Nombre, @Edad)";

            SQLiteCommand comando = new SQLiteCommand(sql, conexionALaBaseDeDatos);

            comando.Parameters.AddWithValue("@Nombre", "Juan Pérez");
            comando.Parameters.AddWithValue("@Edad", 30);
            try
            {
                int filasAfectadas = comando.ExecuteNonQuery();

                if (filasAfectadas > 0)
                    MessageBox.Show("Primer registro insertado en Tabla1", "Inserción", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en primer registro insertado en Tabla1 " + ex.Message, "Inserción", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            comando.Parameters.AddWithValue("@Nombre", "Ana Garrido");
            comando.Parameters.AddWithValue("@Edad", 28);
            try
            {
                int filasAfectadas = comando.ExecuteNonQuery();

                if (filasAfectadas > 0)
                    MessageBox.Show("Segundo registro insertado en Tabla1", "Inserción", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el segundo registro insertado en Tabla1 " + ex.Message, "Inserción", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            sql = "INSERT INTO Tabla2 (Asignatura,Nota,IdTabla1) VALUES (@Asignatura, @Nota,@IdTabla1)";

            comando = new SQLiteCommand(sql, conexionALaBaseDeDatos);

            comando.Parameters.AddWithValue("@Asignatura", "Acceso a Datos");
            comando.Parameters.AddWithValue("@Nota", 8);
            comando.Parameters.AddWithValue("@IdTabla1", 1);
            try
            {
                int filasAfectadas = comando.ExecuteNonQuery();

                if (filasAfectadas > 0)
                    MessageBox.Show("Primer registro insertado en Tabla2", "Inserción", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en primer registro insertado en Tabla2 " + ex.Message, "Inserción", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            conexionALaBaseDeDatos.Close();
        }

    }
}