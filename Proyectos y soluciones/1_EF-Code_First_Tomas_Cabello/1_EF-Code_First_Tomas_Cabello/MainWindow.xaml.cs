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

namespace _1_EF_Code_First_Tomas_Cabello
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            //Una vez creado el modelo, generamos la migración
            //En la consola - Add-Migration migracion01
            //En la consola - Update-Database
            InitializeComponent();
            //Vamos a insertar varios clientes
            //Utilizamos el contexto para trabajar con la base de datos
            using (var contexto = new MiContexto())
            {
                Empresa nuevaEmpresa = new Empresa();
                nuevaEmpresa.Nombre = "Cartones SL";
                contexto.Empresas.Add(nuevaEmpresa);

                nuevaEmpresa = new Empresa();
                nuevaEmpresa.Nombre = "PaintBall";
                contexto.Empresas.Add(nuevaEmpresa);

                nuevaEmpresa = new Empresa();
                nuevaEmpresa.Nombre = "Intel";
                contexto.Empresas.Add(nuevaEmpresa);
                contexto.SaveChanges();

            }

            //Si queremos agregar una empresa y además una venta asociada al mismo tiempo
            using (var contexto = new MiContexto())
            {
                Empresa nuevaEmpresa = new Empresa();
                nuevaEmpresa.Nombre = "ForjaReque";

                Venta nuevaVenta = new Venta();
                nuevaVenta.Importe = 350;
                nuevaVenta.Fecha = DateTime.Now;

                nuevaEmpresa.MisVentas.Add(nuevaVenta);
                //podriamos agregar todas las ventas que quisíeramos
                contexto.Empresas.Add(nuevaEmpresa);
                contexto.SaveChanges();
            }

            //Agregamos una venta a una empresa que ya existe
            using (var contexto = new MiContexto())
            {
                Venta nuevaVenta = new Venta();
                nuevaVenta.Importe = 500;
                nuevaVenta.Fecha = DateTime.Now;

                //obtengo la Empresa por su Id, en este caso el primero
                Empresa empresaBuscada = contexto.Empresas.Find(1);
                nuevaVenta.MiEmpresa = empresaBuscada;

                contexto.Ventas.Add(nuevaVenta);
                contexto.SaveChanges();

            }
        }
    }
}