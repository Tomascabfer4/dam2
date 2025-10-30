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
/* En este ejemplo vamos a crear una base de datos desde cero utilizando la base de datos embebida SQLite
 * Crearemos la estructura de las tablas, las relaciones y realizaremos operaciones CRUD con la base de datos
 * */
namespace Ejemplo_1_SQLite
{
    /* Para seguir aprendiendo sobre C# en proyectos WPF, en este proyecto no vamos a iniciar nuestras instrucciones en el método main
     * Incluimos un evento nuevo que será cuando el formulario acabe de cargarse
     * Si necesitas ejecutar alguna instrucción antes de que el formulario se cargue, esta deberá
     * ser introducida dentro del método main
     * Si esa instrucción usa algunos de los componentes del formulario, debe ser incluida debajo de
     * la llamada al método InitializeComponent
     * En otro caso, por ejemplo inicialización de variables, conexiones a bases de datos, creación de ficheros
     * pueden realizarse antes de la llamada al método InitializeComponent
     * */
    public partial class MainWindow : Window
    {
        private String nombreBaseDeDatos = "miBaseDePrueba5";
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
            insertarNuevoRegistro();
            modificarRegistro();
            consultarTodosLosRegistros();
            consultarRegistrosPorNombre();
            eliminarRegistro();

        }

        private void conectarBaseDeDatos()
        {
            cadenaDeConexion = "Data Source=" + nombreBaseDeDatos + ".db;Version=3;";
            conexionALaBaseDeDatos = new SQLiteConnection(cadenaDeConexion);
            /*abrimos la conexión, si la base de datos existe en la ubicación especificada se abre
             *si no existe, se crea el archivo de base de datos
             *Puesto que no vamos a conectarnos a un servidor, no hace falta gestionar estas 
             * instrucciones entre un try-catch, nuestra aplicación siempre podrá generar la nueva base de datos
             * Cierto es que, podríamos tener una ubicación a la cual no tengamos permiso de acceso, en ese caso, 
             * si sería interesante meter estas instrucciones en estos bloques para que pudieran ser gestionadas las excepciones
             * que pudieran ocurrir
             * El bloque using, puede faltar, siempre y cuando no nos olvidemos de cerrar la conexión cuando no
             * vayamos a usar el archivo de base de datos
             * Puesto que la base de datos es un fichero, si queremos saber si la base de datos ya existe, sólo tenemos que 
             * usar el método File.Exists(nombreBaseDeDatos.db)
             */
            conexionALaBaseDeDatos.Open();
            MessageBox.Show("Se ha establecido correctamente la conexión a la base de datos", "Conectada", MessageBoxButton.OK, MessageBoxImage.Information);
            conexionALaBaseDeDatos.Close();
            /*Ojo con usar using cuando se crea una conexión a una base de datos, si lo usamos
             * justo al salir del bloque, el objeto quedará liberado, por tanto, para poder usar la conexión
             * deberemos volver a generarla
             */
        }

        private void crearTablas()
        {
            /*Vamos a crear dos tablas, una llamada Tabla1 y otra llamada Tabla2. En esta segunda
             * Se creará un campo llamado id_Tabla1 que será clave foránea de la clave primaria de la Tabla1, 
             * es decir, del campo id de esta tabla*/

            //abrimos la conexión
            conexionALaBaseDeDatos.Open();
            /* Verificamos antes si la tabla ya existe
             * Esta sentencia devuelve el nombre de una tabla de la base de datos
             * SQLite tiene una tabla propia del sistema llamada sqlite_master
             * En esta tabla se encuentran los nombres de todas las tablas asociados a su base de datos
             * Al ejecutar esta consulta sobre una conexión, verificará sí, para esa bbdd, existe ya esa tabla
             */
            string nombreTabla = "Tabla1";
            string cadenaParaComprobarTabla = @"
                SELECT name 
                FROM  sqlite_master 
                WHERE type='table' AND name='" + nombreTabla + "';";
            //Obtenemos un objeto de SQLIteCommand, este objeto necesita la conexión a la base de datos
            //y la consulta a realizar sobre ella en forma de cadena
            SQLiteCommand comando = new SQLiteCommand(cadenaParaComprobarTabla, conexionALaBaseDeDatos);
            /*Las variables locales se pueden declarar sin dar un tipo explícito.
             * La palabra clave var indica al compilador que infiera el tipo de la variable 
             * a partir de la expresión del lado derecho de la declaración de inicialización
             */
            var resultado = comando.ExecuteScalar();
            if (resultado != null)
                MessageBox.Show("No se ha creado la tabla " + nombreTabla + " , porque ya existe", "No creada", MessageBoxButton.OK, MessageBoxImage.Information);
            else
            {
                //creamos la tabla, primero la consulta de creación
                string consultaParaCrearTabla = @"CREATE TABLE IF NOT EXISTS " + nombreTabla + " (IdTabla1 INTEGER PRIMARY KEY AUTOINCREMENT,Nombre TEXT NOT NULL,Edad INTEGER NOT NULL)";
                //luego el comando de SQLite
                SQLiteCommand comandoSQL = new SQLiteCommand(consultaParaCrearTabla, conexionALaBaseDeDatos);
                //lo ejecutamos
                comandoSQL.ExecuteNonQuery();
                /*ExecuteNonQuery devuelve el número de filas afectadas por la consulta a ejecutar
                 * En este caso, al ser la creación de una tabla, devolverá siempre 0 ya que no 
                 * se inserta ninguna fila
                 * Si estuvieramos, por ejemplo, en una consulta de eliminación o de insercción, devolvería el número
                 * de registros que han sido eliminados o insertados
                 * Para comprobar si la tabla se ha insertado correctamente, deberemos usar otra consulta 
                 * */
                MessageBox.Show("Se ha creado la tabla " + nombreTabla + " con exito", "Creada", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            //creamos la segunda tabla, reutilizamos todas las variables
            nombreTabla = "Tabla2";
            cadenaParaComprobarTabla = @"
                SELECT name 
                FROM  sqlite_master 
                WHERE type='table' AND name='" + nombreTabla + "';";
            comando = new SQLiteCommand(cadenaParaComprobarTabla, conexionALaBaseDeDatos);
            resultado = comando.ExecuteScalar();
            if (resultado != null)
                MessageBox.Show("No se ha creado la tabla " + nombreTabla + " , porque ya existe", "No creada", MessageBoxButton.OK, MessageBoxImage.Information);
            else
            {
                //creamos la tabla, primero la consulta de creación
                string consultaParaCrearTabla = @"CREATE TABLE IF NOT EXISTS " + nombreTabla + " (IdTabla2 INTEGER PRIMARY KEY AUTOINCREMENT,Asignatura TEXT NOT NULL,Nota INTEGER NOT NULL,IdTabla1,CONSTRAINT fk_IdTabla1 FOREIGN KEY (idTabla1) REFERENCES TABLA1 (idTabla1))";
                //luego el comando de SQLite
                SQLiteCommand comandoSQL = new SQLiteCommand(consultaParaCrearTabla, conexionALaBaseDeDatos);
                //lo ejecutamos
                comandoSQL.ExecuteNonQuery();
                /*ExecuteNonQuery devuelve el número de filas afectadas por la consulta a ejecutar
                 * En este caso, al ser la creación de una tabla, devolverá siempre 0 ya que no 
                 * se inserta ninguna fila
                 * Si estuvieramos, por ejemplo, en una consulta de eliminación o de insercción, devolvería el número
                 * de registros que han sido eliminados o insertados
                 * Para comprobar si la tabla se ha insertado correctamente, deberemos usar otra consulta 
                 * */
                MessageBox.Show("Se ha creado la tabla " + nombreTabla + " con exito", "Creada", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            conexionALaBaseDeDatos.Close();
        }

        private void insertarNuevoRegistro()
        {
            //Vamos a insertar dos registros en la Tabla1 y un registro en la Tabla2

            //abrimos la conexión
            conexionALaBaseDeDatos.Open();

            //Generamos la sentencia SQL de insercion, posteriormente insertaremos los valores específicos
            string sql = "INSERT INTO Tabla1 (Nombre, Edad) VALUES (@Nombre, @Edad)";

            //Crear el comando SQLite
            SQLiteCommand comando = new SQLiteCommand(sql, conexionALaBaseDeDatos);

            // Definir los parámetros para evitar inyecciones SQL
            comando.Parameters.AddWithValue("@Nombre", "Juan Pérez");
            comando.Parameters.AddWithValue("@Edad", 30);
            try
            {
                // Ejecutar el comando
                int filasAfectadas = comando.ExecuteNonQuery();

                // Comprobar si la inserción fue exitosa
                if (filasAfectadas > 0)
                    MessageBox.Show("Primer registro insertado en Tabla1", "Inserción", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en primer registro insertado en Tabla1 " + ex.Message, "Inserción", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            //Reutilizamos el comando y definimos unos nuevos valores para el registro a insertar
            // Definir los parámetros para evitar inyecciones SQL
            comando.Parameters.AddWithValue("@Nombre", "Ana Garrido");
            comando.Parameters.AddWithValue("@Edad", 28);
            try
            {
                // Ejecutar el comando
                int filasAfectadas = comando.ExecuteNonQuery();

                // Comprobar si la inserción fue exitosa
                if (filasAfectadas > 0)
                    MessageBox.Show("Segundo registro insertado en Tabla1", "Inserción", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el segundo registro insertado en Tabla1 " + ex.Message, "Inserción", MessageBoxButton.OK, MessageBoxImage.Error);
            }


            //Insertamos un nuevo registro en la Tabla2
            //Generamos la sentencia SQL de insercion, posteriormente insertaremos los valores específicos
            sql = "INSERT INTO Tabla2 (Asignatura,Nota,IdTabla1) VALUES (@Asignatura, @Nota,@IdTabla1)";

            //Crear el comando SQLite
            comando = new SQLiteCommand(sql, conexionALaBaseDeDatos);

            // Definir los parámetros para evitar inyecciones SQL
            comando.Parameters.AddWithValue("@Asignatura", "Acceso a Datos");
            comando.Parameters.AddWithValue("@Nota", 8);
            comando.Parameters.AddWithValue("@IdTabla1", 1);
            try
            {
                // Ejecutar el comando
                int filasAfectadas = comando.ExecuteNonQuery();

                // Comprobar si la inserción fue exitosa
                if (filasAfectadas > 0)
                    MessageBox.Show("Primer registro insertado en Tabla2", "Inserción", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en primer registro insertado en Tabla2 " + ex.Message, "Inserción", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            //cerramos la conexión
            conexionALaBaseDeDatos.Close();
        }

        private void modificarRegistro()
        {
            /*vamos a modificar los datos del primer registro de la tabla
             * Accederemos a los registros de la tabla por el valor de su clave primaria, es decir,
             * por el campo idTabla1
             */
            conexionALaBaseDeDatos.Open();
            try
            {
                // Definir el comando SQL para actualizar un registro
                string cadenaSQLActualizacion = "UPDATE Tabla1 SET Nombre = @NuevoNombre, Edad = @NuevaEdad WHERE Id = @Id";

                // Crear el comando SQLite
                SQLiteCommand comando = new SQLiteCommand(cadenaSQLActualizacion, conexionALaBaseDeDatos);
                // Definir los parámetros para evitar inyecciones SQL
                comando.Parameters.AddWithValue("@NuevoNombre", "Carlos López");
                comando.Parameters.AddWithValue("@NuevaEdad", 35);
                comando.Parameters.AddWithValue("@Id", 1);  // Suponiendo que queremos modificar la persona con Id = 1

                // Ejecutar el comando
                int filasAfectadas = comando.ExecuteNonQuery();

                // Comprobar si la actualización fue exitosa
                if (filasAfectadas > 0)
                    MessageBox.Show("Registro actualizado con éxito", "Actualizar", MessageBoxButton.OK, MessageBoxImage.Information);

                else
                    MessageBox.Show("No se ha encontrado el registro", "Actualizar", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar datos " + ex.Message, "Actualizar", MessageBoxButton.OK, MessageBoxImage.Error);

            }
            conexionALaBaseDeDatos.Close();
        }


        private void consultarTodosLosRegistros()
        {

            String consultaSQL = "SELECT * FROM Tabla1";
            conexionALaBaseDeDatos.Open();

            try
            {

                // Crear el comando SQLite
                SQLiteCommand comando = new SQLiteCommand(consultaSQL, conexionALaBaseDeDatos);


                //Ejecutamos el comando, en este caso lo hacemos con ExecuteReader
                //Nos va a devolver un objeto con todos los registros que cumplan la consulta
                SQLiteDataReader lector = comando.ExecuteReader();

                // Comprobar si hay registros
                if (lector.HasRows)
                {
                    // Leer los registros uno por uno
                    int contador = 0;
                    while (lector.Read())
                    {
                        contador++;
                        // Leer los valores de las columnas (suponiendo columnas: Id, Nombre, Edad)
                        //Lo ideal hubiera sido crear un objeto de una clase que refleje la estructura de la tabla
                        //E introducir cada uno de los objetos nuevos dentro de un ArrayList para su posterior manejo
                        int id = lector.GetInt32(0); // Índice de la columna "Id"
                        string nombre = lector.GetString(1); // Índice de la columna "Nombre"
                        int edad = lector.GetInt32(2); // Índice de la columna "Edad"
                        MessageBox.Show($"Registro número: {contador} Id: {id}, Nombre: {nombre}, Edad: {edad}", "Registros", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                    MessageBox.Show("No se encontraron registros", "Información", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
            conexionALaBaseDeDatos.Close();
        }


        private void consultarRegistrosPorNombre()
        {
            String nombreBuscado = "Ana Garrido";
            String consultaSQL = "SELECT * FROM Tabla1 WHERE Nombre=@nombre";

            /*Si quisieramos buscar que compience por ANA podríamos usar LIKE en vez de Where
             *  string sql = "SELECT * FROM Personas WHERE Nombre LIKE @Nombre";
             */
            conexionALaBaseDeDatos.Open();

            try
            {

                // Crear el comando SQLite
                SQLiteCommand comando = new SQLiteCommand(consultaSQL, conexionALaBaseDeDatos);
                comando.Parameters.AddWithValue("@nombre", nombreBuscado);

                //Ejecutamos el comando, en este caso lo hacemos con ExecuteReader
                //Nos va a devolver un objeto con todos los registros que cumplan la consulta
                SQLiteDataReader lector = comando.ExecuteReader();

                // Comprobar si hay registros
                if (lector.HasRows)
                {
                    // Leer los registros uno por uno
                    int contador = 0;
                    while (lector.Read())
                    {
                        contador++;
                        // Leer los valores de las columnas (suponiendo columnas: Id, Nombre, Edad)
                        //Lo ideal hubiera sido crear un objeto de una clase que refleje la estructura de la tabla
                        //E introducir cada uno de los objetos nuevos dentro de un ArrayList para su posterior manejo
                        int id = lector.GetInt32(0); // Índice de la columna "Id"
                        string nombre = lector.GetString(1); // Índice de la columna "Nombre"
                        int edad = lector.GetInt32(2); // Índice de la columna "Edad"
                        MessageBox.Show($"Registro número: {contador} Id: {id}, Nombre: {nombre}, Edad: {edad}", "Registros", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                    MessageBox.Show("No se encontraron registros", "Información", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
            conexionALaBaseDeDatos.Close();
        }

        private void eliminarRegistro()
        {
            //Eliminamos un archivo según su identificador
            conexionALaBaseDeDatos.Open();
            try
            {
                // Definir el comando SQL para eliminar el registro
                string consultaSql = "DELETE FROM Tabla1 WHERE Id = @Id";

                // Crear el comando SQLite
                SQLiteCommand comando = new SQLiteCommand(consultaSql, conexionALaBaseDeDatos);

                // Crear un parámetro para el Id a eliminar
                int id = 1;
                comando.Parameters.AddWithValue("@Id", id);

                //Otro método comando.Parameters.Add(new SQLiteParameter("@Id", System.Data.DbType.Int32) { Value = idAEliminar });

                // Ejecutar el comando
                int filasAfectadas = comando.ExecuteNonQuery();

                // Comprobar si se eliminó el registro
                if (filasAfectadas > 0)
                    MessageBox.Show("Se han eliminado " + filasAfectadas + " registros", "Eliminación", MessageBoxButton.OK, MessageBoxImage.Information);

                else
                    MessageBox.Show("No se encontró ningún registro", "Eliminación", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }


            conexionALaBaseDeDatos.Close();

        }
    }
}