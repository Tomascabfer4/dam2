using entityejemplo1.Modelos;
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

namespace entityejemplo1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Contexto miContexto;
        public MainWindow()
        {
            InitializeComponent();
            using (miContexto = new Contexto())
            {
                Tabla1 nuevoelemento;
                for (int i = 0; i < 100; i++)
                {
                    nuevoelemento = new Tabla1();
                    nuevoelemento.Campo1 = "Hola";
                    nuevoelemento.Campo2 = "Mundo";
                    nuevoelemento.Campo3 = "Genial";
                    miContexto.Tabla1s.Add(nuevoelemento);
                }
                // Para inicializar un objeto con modo Json
                nuevoelemento = new Tabla1 { Campo1 = "campoj", Campo2 = "campoJ", Campo3 = "campoJ" };
                // Añadimos el objeto anterior de tabla1 a miContexto que añade los datos a la lista de la tabla
                miContexto.Tabla1s.Add(nuevoelemento);
                // Con esta línea guardamos los cambiamos y los actualizamos a la base de datos
                miContexto.SaveChanges();
            }
            // Insertar un registro en una tabla y registros relacionados con el en otra
            using (miContexto = new Contexto())
            {
                Tabla1 nuevoElemento = new Tabla1();
                nuevoElemento.Campo1 = "valor1";
                nuevoElemento.Campo2 = "valor2";
                nuevoElemento.Campo3 = "valor3";

                Tabla2 nuevoElementoTabla2 = new Tabla2();
                nuevoElementoTabla2.Campo1tabla2 = 56;
                nuevoElemento.Tabla2s.Add(nuevoElementoTabla2);
            }
        }
    }
}