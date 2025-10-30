using efclientefactura.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ValueGeneration;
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

namespace efclientefactura
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Contexto MiContexto;
        public MainWindow()
        {
            InitializeComponent();
            /*using (MiContexto = new Contexto())
            {
                Cliente nuevoCliente= new Cliente();
                nuevoCliente.Nombre = "Ana";
                nuevoCliente.Edad = 25;

                for (int i= 0; i < 10; i++) {
                    Factura nuevaFactura = new Factura();
                    nuevaFactura.Concepto = "Portatil"+i;
                    nuevaFactura.Importe = 100+i;

                    nuevoCliente.Facturas.Add(nuevaFactura);
                }
                MiContexto.Clientes.Add(nuevoCliente);
                MiContexto.SaveChanges();
            }
*/
            /*   using (MiContexto = new Contexto())
               {
                   Factura nuevaFactura = new Factura();
                   nuevaFactura.Concepto = "Raton";
                   nuevaFactura.Importe = 3;

                   Cliente nuevoCliente = new Cliente();
                   nuevoCliente.Nombre = "Victor";
                   nuevoCliente.Edad = 18;

                   nuevaFactura.IdClienteNavigation = nuevoCliente;

                   MiContexto.Facturas.Add(nuevaFactura);
                   MiContexto.SaveChanges();
               }
            */
            /*
            using (MiContexto = new Contexto())
            {
                var cliente = MiContexto.Clientes.Find(6);
                cliente.Nombre = "Pedro";

                var factura = MiContexto.Facturas.Find(16);
                //factura.IdCliente = cliente.IdCliente;
                factura.IdClienteNavigation = cliente;
    
                MiContexto.SaveChanges();
                
            }
            using (MiContexto = new Contexto())
            {
                var cliente = MiContexto.Clientes.Find(5);
                MessageBox.Show(cliente.Facturas.Count().ToString());
                
            }*/

            /*

            using (MiContexto = new Contexto())
            {
                
                /*Esta línea me daría error, porque con esta búsqueda, no me carga los objetos de otras tablas
                 *  var factura = MiContexto.Facturas.Find(1);
                 *  factura.IdClienteNavigation.Nombre = "Miguel";
                 * Tengo que utilizar lo que se llama Carga Ansiosa (Eager Loading)
                 * La búsqueda correcta sería la siguiente
                 

                var factura = MiContexto.Facturas.Include(f => f.IdClienteNavigation)
                    .Where(f => f.IdFactura == 13).ToList();
                //Y ahora sí, al traerme el cliente, puedo modificarlo
                 
                
                foreach(var item in factura )
                {
                    item.IdClienteNavigation.Nombre="Pedro";
                }
                MiContexto.SaveChanges();
            }*/
            /*
            using (MiContexto = new Contexto())
            {
                var ListadoClientes = MiContexto.Clientes.Include(c => c.Facturas)
                    .Where(c => c.IdCliente == 5).ToList();
                
                foreach(var c in ListadoClientes)
                {
                    foreach (var f in c.Facturas)
                    {
                        if (f.IdFactura == 17)
                            f.Concepto = "Modificado";
                    }
                }
                MiContexto.SaveChanges();
                
            }*/
            /*
            using (MiContexto = new Contexto())
            {
                var ListadoClientes=MiContexto.Clientes
                    .Where(c=>c.Edad==25).ToList();
                
               
                MessageBox.Show(ListadoClientes.Count().ToString());

                var cliente = MiContexto.Clientes.Find(5);

                var cliente2=MiContexto.Clientes
                    .Include(c=>c.Facturas)
                    .FirstOrDefault(c=>c.IdCliente==5);

                foreach (var f in cliente2.Facturas)
                { 
                
                }
            }*/
            /*
            using (MiContexto = new Contexto())
            {
                var ListadoClientes=MiContexto.Clientes.ToList();

                ListadoClientes.Where(c => c.Edad >= 25).ToList().Sort();
            }*/
            /*
            using (MiContexto = new Contexto())
            {
                var factura=MiContexto.Facturas.Find(23);
                MiContexto.Facturas.Remove(factura);
                MiContexto.SaveChanges();
            }*/

            using(MiContexto=new Contexto())
            {
                var cliente = MiContexto.Clientes
                    .Include(c=>c.Facturas)
                    .Where(c=>c.IdCliente ==6)
                    .First();
                foreach(var f in cliente.Facturas)
                {
                    MiContexto.Facturas.Remove(f);
                }
                
                MiContexto.Clientes.Remove(cliente);
                MiContexto.SaveChanges();
            }
        }
    }
}