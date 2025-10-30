using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Examen1911
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string servidor = "localhost";
        private string usuario = "root";
        private string password = "root";
        private string puerto = "3306";
        private string baseDeDatos = "examen1911";
        private string cadenaDeConexion;
        MySqlConnection conexion;
        List<Alumno> listaAlumnos = new List<Alumno>();

        public MainWindow()
        {
            this.cadenaDeConexion = "Server=" + this.servidor + ";Port=" + this.puerto + ";Database=" +
                this.baseDeDatos + ";Uid=" + this.usuario + ";password=" + this.password + ";";
            InitializeComponent();
            mostrarDatos();
            insertarDiccEnCombo();
        }


        private void mostrarDatos()
        {

            using (this.conexion = new MySqlConnection(this.cadenaDeConexion))
            {
                try
                {
                    conexion.Open();
                    string consultaAlumnos = "Select * from alumnos";
                    MySqlCommand comandoAlumnos = new MySqlCommand(consultaAlumnos, this.conexion);
                    var lectorAlumnos = comandoAlumnos.ExecuteReader();
                    this.listaAlumnos.Clear();

                    while (lectorAlumnos.Read())
                    {
                        Alumno nuevoAlumno = new Alumno();
                        nuevoAlumno.IdAlumno = lectorAlumnos.GetInt32(0);
                        nuevoAlumno.Nombre = lectorAlumnos.GetString(1);
                        nuevoAlumno.Apellidos = lectorAlumnos.GetString(2);
                        nuevoAlumno.Direccion = lectorAlumnos.GetString(3);
                        nuevoAlumno.Edad = lectorAlumnos.GetInt32(4);
                        this.listaAlumnos.Add(nuevoAlumno);
                    }
                    this.dataGridalumnos.ItemsSource = null;
                    this.dataGridalumnos.ItemsSource = this.listaAlumnos;
                    lectorAlumnos.Close();

                    conexion.Close();
                    conexion.Dispose();
                }
                catch
                {
                    MessageBox.Show("Imposible conectarse a la base de datos.");
                }
            }
        }

        private void botonInsertarAlumno_Click(object sender, RoutedEventArgs e)
        {

            using (this.conexion = new MySqlConnection(this.cadenaDeConexion))
            {
                try
                {
                    conexion.Open();
                    Alumno nuevoAlumno = new Alumno();
                    nuevoAlumno.Nombre = this.nombre_alumno.Text;
                    nuevoAlumno.Apellidos = this.apellido_alumno.Text;
                    nuevoAlumno.Direccion = this.direccion_alumno.Text;
                    nuevoAlumno.Edad = int.Parse(this.edad_alumno.Text);

                    if (!string.IsNullOrWhiteSpace(nuevoAlumno.Nombre) &&
                    !string.IsNullOrWhiteSpace(nuevoAlumno.Apellidos) &&
                    !string.IsNullOrWhiteSpace(nuevoAlumno.Direccion) &&
                    nuevoAlumno.Edad != 0)
                    {
                        string consulta = "INSERT INTO alumnos (Nombre, Apellidos, Direccion, Edad) VALUES (@Nombre, @Apellidos, @Direccion, @Edad);";
                        MySqlCommand comando = new MySqlCommand(consulta, this.conexion);

                        comando.Parameters.AddWithValue("@Nombre", nuevoAlumno.Nombre);
                        comando.Parameters.AddWithValue("@Apellidos", nuevoAlumno.Apellidos);
                        comando.Parameters.AddWithValue("@Direccion", nuevoAlumno.Direccion);
                        comando.Parameters.AddWithValue("@Edad", nuevoAlumno.Edad);

                        if (comando.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("No se ha podido insertar el alumno.");
                        }
                        else
                        {
                            MessageBox.Show("Alumno insertado");
                            this.nombre_alumno.Text = string.Empty;
                            this.apellido_alumno.Text = string.Empty;
                            this.direccion_alumno.Text = string.Empty;
                            this.edad_alumno.Text = string.Empty;
                        }
                        conexion.Close();
                        conexion.Dispose();
                        insertarDiccEnCombo();
                    }
                    else
                    {
                        MessageBox.Show("Antes deberas escribir toda la información del alumno.");
                    }
                }
                catch
                {
                    MessageBox.Show("Error al insertar el alumno, prueba a introducir bien los datos.");
                }
            }
            //Actualizamos el dataGrid de alumnos con el nuevo
            //la conexión está cerrada, ya que, mostrarDatos la abrirá de nuevo
            this.mostrarDatos();
        }

        private void insertarDiccEnCombo()
        {
            using (this.conexion = new MySqlConnection(this.cadenaDeConexion))
            {
                try
                {
                    conexion.Open();
                    string consultaAlumDirecciones = "Select Direccion from alumnos";
                    MySqlCommand comandoAlumnosDirecciones = new MySqlCommand(consultaAlumDirecciones, this.conexion);
                    var lectorAlumnosDirecciones = comandoAlumnosDirecciones.ExecuteReader();

                    while (lectorAlumnosDirecciones.Read())
                    {
                        String direccion = lectorAlumnosDirecciones.GetString(0);
                        if (combodirecciones.Items.Contains(direccion))
                        {
                        }
                        else
                        {
                            combodirecciones.Items.Add(direccion);
                        }
                    }

                    lectorAlumnosDirecciones.Close();
                    conexion.Close();
                    conexion.Dispose();
                }
                catch
                {
                    MessageBox.Show("Imposible conectarse a la base de datos.");
                }
            }
        }


        private void combodirecciones_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                this.dataGridDireccion.ItemsSource = null;
                List<Alumno> Alumnos = new List<Alumno>();
                foreach (Alumno alumno in this.listaAlumnos)
                {
                    if (alumno.Direccion == combodirecciones.SelectedItem.ToString())
                    {
                        Alumnos.Add(alumno);
                    }
                }
                this.dataGridDireccion.ItemsSource = Alumnos;
            }
            catch
            {
                MessageBox.Show("No es posible cargar los datos en el grid.");
            }
        }


        private void exportarAlumno_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Microsoft.Win32.OpenFolderDialog dialog = new();
                dialog.Multiselect = false;
                dialog.Title = "Selecciona una carpeta";
                dialog.ShowDialog();
                string rutaCarpeta = dialog.FolderName;
                if (this.dataGridalumnos.SelectedItem is Alumno alumnoSeleccionado && this.dataGridalumnos.SelectedIndex != -1)
                {
                    var datosAlumno = new
                    {
                        Id = alumnoSeleccionado.IdAlumno,
                        Nombre = alumnoSeleccionado.Nombre,
                        Apellidos = alumnoSeleccionado.Apellidos,
                        Direccion = alumnoSeleccionado.Direccion,
                        Edad = alumnoSeleccionado.Edad
                    };
                    // Convertir a JSON
                    string json = JsonSerializer.Serialize(datosAlumno, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    string nombreArchivoJson = rutaCarpeta + "\\" + "alumno" + $"{alumnoSeleccionado.IdAlumno}.json";
                    File.WriteAllText(nombreArchivoJson, json);
                    MessageBox.Show("Archivo JSON generado.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                }
                else
                {
                    MessageBox.Show("No se ha generado el JSON", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar JSON: " + ex.Message);
            }
        }

        private void botonimportarjson_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Función no implementada");
        }

    }
}