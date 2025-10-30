using Microsoft.Win32;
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
using System.Xml;
using System.Xml.Linq;

namespace GuardarXML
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

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {

            if (File.Exists("Alumnos.xml"))
            {
                XDocument doc = XDocument.Load("Alumnos.xml");
                //Forma distinta a la que viene en los apuntes, en este caso utilizamos la clase XElement
                // Crear la raíz del documento XML (Biblioteca)
                XElement biblioteca = new XElement("Biblioteca",
                    // Primer elemento "Libro" con atributos
                    new XElement("Libro",
                        new XAttribute("codigo", this.txbCodigo.Text), // Atributo "codigo"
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
/*Código adicional importante
 * 
 * Para eliminar un libro de un documento XML en C# basado en su atributo (por ejemplo, el atributo id), puedes cargar el documento, localizar el elemento correspondiente y luego eliminarlo utilizando Remove(). A continuación, te muestro cómo hacerlo.

Pasos:
Cargar el documento XML existente.
Buscar el libro que deseas eliminar basándote en su atributo.
Eliminar el elemento encontrado.
Guardar los cambios en el archivo XML.

// Cargar el documento XML existente
        XDocument doc = XDocument.Load("biblioteca.xml");

        // Buscar el libro con el atributo "id" igual a "2" (por ejemplo)
        XElement libroAEliminar = doc.Element("Biblioteca")
                                     .Element("Libro");

        // Eliminar el libro encontrado
        if (libroAEliminar != null)
        {
            libroAEliminar.Remove();
            Console.WriteLine("Libro eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("No se encontró el libro con el id especificado.");
        }

        // Guardar los cambios en el archivo XML
        doc.Save("biblioteca_actualizada.xml");

Para modificar un atributo y el valor de una etiqueta de un libro existente en un documento XML utilizando C#, puedes seguir estos pasos:

Cargar el documento XML existente.
Buscar el libro específico basándote en su atributo (como id).
Modificar el atributo y el valor de la etiqueta correspondiente.
Guardar los cambios en el archivo XML.

// Cargar el documento XML existente
        XDocument doc = XDocument.Load("biblioteca.xml");

        // Buscar el libro con el atributo "id" igual a "2"
        XElement libroAModificar = doc.Element("Biblioteca")
                                       .Elements("Libro")
                                       .FirstOrDefault(x => (string)x.Attribute("id") == "2");

        // Verificar si se encontró el libro
        if (libroAModificar != null)
        {
            // Modificar el valor de la etiqueta "Titulo"
            libroAModificar.Element("Titulo").Value = "Cien años de soledad - Edición Especial";

            // Modificar el atributo "moneda" del precio y su valor
            XElement precio = libroAModificar.Element("Precio");
            precio.Attribute("moneda").Value = "EUR"; // Cambiar la moneda
            precio.Value = "16.99"; // Cambiar el precio

            Console.WriteLine("Libro modificado correctamente.");
        }
        else
        {
            Console.WriteLine("No se encontró el libro con el id especificado.");
        }

        // Guardar los cambios en el archivo XML
        doc.Save("biblioteca_actualizada.xml");
 */