using Ejemplo2DataBaseFirst.Models;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ejemplo2DataBaseFirst
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /* En este ejemplo vamos a generar automáticamente un modelo de dos tablas
     * Vamos a iniciarnos también en el uso de consultas LINQ
     */
    public partial class MainWindow : Window
    {
        public Ejemplo2databasefirstContext miContexto;

        public MainWindow()
        {
            InitializeComponent();
            insertarDatos();
            consultarDatos();
            /*

                // Consultar clientes
                var lecturaClientes = context.Cliente.OrderBy(cliente => cliente.Id).ToList();
                lecturaClientes.ForEach(cliente => {
                    MessageBox.Show("ID:" + cliente.Id + " Nombre:" + cliente.Nombre);
                });

                //Actualizar un cliente por Id
                var clienteAModificar = context.Cliente.Find(1);
                clienteAModificar.Nombre = "Pedro";
                context.SaveChanges();

                //Consultar clientes por nombre
                var encontrarCliente = context.Cliente.OrderBy(cliente => cliente.Nombre == "Miguel").ToList();
                //si recorremos encontrarCliente y modificamos una propiedad, se modificará en todos los registros

                //consultar clientes por varios campos. Utilizamos && o ||
                var encontrarClientePorCampos = context.Cliente.OrderBy(cliente => cliente.Nombre == "Miguel" && cliente.edad==42).ToList();

                //eliminar un cliente. Primero lo encontramos
                var clienteAEliminar = context.Cliente.Find(3);
                context.Remove(clienteAEliminar);
                //o context.Cliente.Remove(clienteAEliminar);
                context.SaveChanges();
            

            

          

            /*Obtenemos todas las facturas de un cliente
             * Importante: si realizamos una consulta de este tipo
             * 
             * var clientesJuan = contexto.Clientes.Where(c => c.Nombre == "Juan").ToList();
             * 
             * Obtendremos todos los clientes cuyo nombre sea Juan, pero no nos traeremos sus facturas asociadas
             * Para ello, necesitamos lo que se denomina "Usar Carga Ansiosa (Eager Loading) con Include"
             * Para poder utilizar Include en las consultas, debemos importar
             *                   using Microsoft.EntityFrameworkCore;
             * La consulta sería la siguiente
             * 
             * var clientesJuan = contexto.Clientes.Include(c =>c.MisFacturas).Where(c => c.Nombre == "Juan").ToList();

               La parte de la función Include(c =>c.MisFacturas) carga todas las facturas asociadas
             * 
            
            
            using (var contexto = new MiContexto())
            {

                //Utilizamos consultas LinQ, para buscar todos los Clientes que se llamen Juan
                var clientesJuan = contexto.Clientes.Include(c => c.MisFacturas).Where(c => c.Nombre == "Juan").ToList();

                foreach (var cliente in clientesJuan)
                {
                    MessageBox.Show("Datos de un nuevo cliente");
                    MessageBox.Show($"ID: {cliente.ClienteId} NOMBRE: {cliente.Nombre} DIRECCIÓN: {cliente.Direccion}");
                    MessageBox.Show($"Este cliente tiene {cliente.MisFacturas.Count} facturas");
                    if (cliente.MisFacturas.Count > 0)
                    {
                        MessageBox.Show("Datos de sus facturas");
                        foreach (var factura in cliente.MisFacturas)
                            MessageBox.Show($"Factura número: {factura.FacturaId} Concepto:{factura.Concepto} Importe:{factura.Importe}");

                    }
                }
            }

            //Obtener los datos de una factura y de su cliente relacionado
            //Lo mismo de antes, si queremos traernos una factura y su cliente, hay que usar el include
            using (var contexto = new MiContexto())
            {
                var factura = contexto.Facturas.Include(f => f.MiCliente).FirstOrDefault(f => f.FacturaId == 1);

                //En este caso no usamos el ToList() final, puesto que, al buscar por la clave primaria, 
                //sólo vamos a tener una. Además, no va a devolver una lista, sino solo una, por eso usamos FirsOrDefault en vez de Where
                if (factura != null)
                {
                    MessageBox.Show($"La factura con identificador 1  tiene los siguientes datos");
                    MessageBox.Show($"Concepto:{factura.Concepto} Cliente:{factura.MiCliente.Nombre} Importe:{factura.Importe}");
                }
                else
                    MessageBox.Show("Factura con Id 1 no encontrada");
            }
            //Borrar una factura
            using (var contexto = new MiContexto())
            {
                //obtenemos la factura
                var factura = contexto.Facturas.Find(1);
                if (factura != null)
                {
                    contexto.Facturas.Remove(factura);
                    contexto.SaveChanges();
                    MessageBox.Show("Se ha eliminado la factura con identificador 1");
                }
                else
                    MessageBox.Show("No se puede eliminar la factura con identificador 1. No existe");
            }
            //Borrar varias facturas
            using (var contexto = new MiContexto())
            {
                //obtenemos un conjunto de facturas
                var factura = contexto.Facturas.Where(f => f.Importe == 250).ToList();
                if (factura.Count > 0)
                {
                    MessageBox.Show($"Se van a eliminar {factura.Count}");
                    contexto.Facturas.RemoveRange(factura);
                    contexto.SaveChanges();
                }
                else
                    MessageBox.Show("No existen facturas para eliminar con ese importe");
            }
            //Borrar un cliente
            //Eliminamos las facturas asociadas
            using (var contexto = new MiContexto())
            {
                //Simplemente es eliminar el cliente
                MessageBox.Show("Borrando el cliente con Id 2");
                var cliente = contexto.Clientes.Find(2);
                //Otra opción y así nos traemos las facturas asociadas por si queremos
                //indicar cuántas se van a borrar o los datos de las mismas
                //var cliente = contexto.Clientes.Include(c => c.MisFacturas).FirstOrDefault(c => c.ClienteId == 2);
                if (cliente != null)
                {
                    contexto.Clientes.Remove(cliente);
                    contexto.SaveChanges();
                }
                else
                    MessageBox.Show("Cliente con Id 2 no encontrado");
            }
            //Modificar una factura desde el contexto de facturas
            using (var contexto = new MiContexto())
            {
                //Obtenemos la factura 
                MessageBox.Show("Modificando la factura con identificador 10");
                var factura = contexto.Facturas.Find(10);
                if (factura != null)
                {
                    factura.Concepto = "Factura modificada";
                    contexto.Facturas.Update(factura);
                    contexto.SaveChanges();
                }
                else
                    MessageBox.Show("Factura con identificador 10 no encontrada");
            }
            //Modificar una factura desde el contexto del cliente
            using (var contexto = new MiContexto())
            {
                var cliente = contexto.Clientes.Include(c => c.MisFacturas).Where(c => c.ClienteId == 1).FirstOrDefault();
                if (cliente != null)
                {
                    foreach (var factura in cliente.MisFacturas)
                    {
                        if (factura.FacturaId == 10)
                        {
                            factura.Concepto = "Factura modificada desde el cliente";
                            contexto.Facturas.Update(factura);
                            contexto.SaveChanges();
                        }
                    }
                }
            }
            //Cambiar el cliente de una factura
            //Tan simple como cambiar el valor de ClienteId

            */
        }
    
        private void insertarDatos()
        { 
            using (miContexto=new Ejemplo2databasefirstContext())
            {
                //Insertar un alumno. Tan fácil como crear un objeto de tipo alumno de alguna forma
                Alumno nuevoAlumno = new Alumno { Nombre = "Ana", Edad = 20 };
                miContexto.Alumnos.Add(nuevoAlumno);
                miContexto.SaveChanges();

                //Insertar un alumno con notas asociadas
                nuevoAlumno = new Alumno { Nombre = "Pedrito", Edad = 21 };
                nuevoAlumno.Nota.Add(new Nota { NotaSalto = 2, NotaCarrera = 5, Dia = "Lunes" });
                nuevoAlumno.Nota.Add(new Nota { NotaSalto = 4, NotaCarrera = 5, Dia = "Martes" });
                nuevoAlumno.Nota.Add(new Nota { NotaSalto = 5, NotaCarrera = 7, Dia = "Miércoles" });
                miContexto.Alumnos.Add(nuevoAlumno);
                miContexto.SaveChanges();

                //Agregar una nueva nota a un alumno que ya existe
                //Hay que buscarlo y modificar el alumno
                //Para buscar, una forma es hacerlo por identificador, para ello
                //usaremos siempre el método Find() asociado al contexto
                Alumno alumnoEncontrado = miContexto.Alumnos.Find(1); //devuelve el alumno con id 1
                //Generamos una nueva nota
                Nota nuevaNota=new Nota { NotaSalto = 8, NotaCarrera = 8, Dia = "Viernes" };
                //vinculamos la nota con el alumno
                nuevaNota.IdAlumnoNavigation = alumnoEncontrado;
                //Otra opción es usar el IdAlumno, más fácil aún
                //nuevaNota.IdAlumno = 1;
                miContexto.Notas.Add(nuevaNota);
                miContexto.SaveChanges();


            }
        }
        private void consultarDatos()
        {

        }
    }
}