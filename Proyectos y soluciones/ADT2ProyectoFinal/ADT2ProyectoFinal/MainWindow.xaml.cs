using System.IO;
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
using System.Xml.Linq;

namespace ADT2ProyectoFinal
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BotonAgregar_Click(object sender, RoutedEventArgs e)
        {
            /*comprobamos si el archivo biblioteca.xml no existe, en ese caso lo creamos e incluimos la primera etiqueta <biblioteca>, 
            *insertamos el nuevo libro y cerramos la etiqueta </biblioteca>*/


            if (File.Exists("Alumnos.xml"))
            {
                XDocument doc = XDocument.Load("Alumnos.xml");

                //Forma distinta a la que viene en los apuntes, en este caso utilizamos la clase XElement
                // Crear la raíz del documento XML (Biblioteca)
                XElement biblioteca = new XElement("Biblioteca",
                    // Primer elemento "Libro" con atributos
                    new XElement("Libro",
                        new XAttribute("id", this.txbCodigo.Text), // Atributo "codigo"
                        new XElement("Titulo", this.txbLibro.Text), // Sub-elemento "Titulo"
                        new XElement("Autor", this.txbAutor.Text)
                        )
                    );// Sub-elemento "Autor"
                      //Ejemplo de una nueva etiqueta con atributos en su interior y valor
                      //new XElement("Precio", new XAttribute("moneda", "EUR"), "19.99"), // Sub-elemento con atributo

                // Guardar el documento XML en un archivo
                biblioteca.Save("registro.xml");
                MessageBox.Show("Se ha creado el archivo registro.xml con un primer libro", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                //insertamos el nuevo libro al final, para ello tenemos que 
                // Cargar el documento XML existente
                XDocument doc = XDocument.Load("registro.xml");

                // Crear un nuevo elemento "Libro" con atributos y subelementos
                XElement nuevoLibro = new XElement("Libro",
                        new XAttribute("codigo", this.txbCodigo.Text), // Atributo "codigo"
                        new XElement("Titulo", this.txbLibro.Text), // Sub-elemento "Titulo"
                        new XElement("Autor", this.txbAutor.Text)
                        );


                // Agregar el nuevo libro al final de la raíz "Biblioteca"
                doc.Element("Biblioteca").Add(nuevoLibro);

                // Guardar los cambios en el archivo XML
                doc.Save("registro.xml");

                MessageBox.Show("Nuevo libro registrado", "Información", MessageBoxButton.OK, MessageBoxImage.Information);

            }
        }
    }
}