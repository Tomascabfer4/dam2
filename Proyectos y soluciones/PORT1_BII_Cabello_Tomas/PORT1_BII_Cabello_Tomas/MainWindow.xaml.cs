using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
//Librerias usadas 
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace PORT1_BII_Cabello_Tomas
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void BotonBusqueda_Click(object sender, RoutedEventArgs e)
        {
            // Ventana para seleccionar archivo
            Microsoft.Win32.OpenFileDialog selecArchivo = new Microsoft.Win32.OpenFileDialog
            {
                // Filtro por defecto
                DefaultExt = ".txt",
                Filter = "Documentos de texto|*.txt|Documentos en pdf|*.pdf"
            };

            Nullable<bool> result = selecArchivo.ShowDialog();

            if (result == true)
            {
                string archivo = selecArchivo.FileName;
                TextBoxBuscarArchivo.Text = archivo;
                //Obtenemos la extension del archivo seleccionado
                string extension = System.IO.Path.GetExtension(archivo);

                if (extension == ".txt")
                {
                    // Leer archivo .txt
                    MostrarTexto(System.IO.File.ReadAllText(archivo));
                }
                else if (extension == ".pdf")
                {
                    // Leer archivo .pdf
                    string textoPdf = LeerTextoDesdePdf(archivo);
                    MostrarTexto(textoPdf);
                }
            }
        }

        //Este metodo recibe un string y lo añade al FlowDocumentReader
        private void MostrarTexto(string texto)
        {
            // Creamos un FlowDocument y le añadimos el string que recibe
            Paragraph paragraph = new Paragraph();
            paragraph.Inlines.Add(new Run(texto));
            FlowDocument documento = new FlowDocument(paragraph);
            FlowDocReader.Document = documento;
        }

        // Recibe un string que sería la ruta donde obtenemos el pdf
        // Estee metodo lee el documento pdf y lo formatea para que
        // se muestre línea por línea
        private string LeerTextoDesdePdf(string rutaPdf)
        {
            // Para construir el texto obtenido del pdf
            StringBuilder texto = new StringBuilder();

            using (UglyToad.PdfPig.PdfDocument pdf = UglyToad.PdfPig.PdfDocument.Open(rutaPdf))
            {
                // Recorremos todas las páginas que tendría el pdf
                foreach (UglyToad.PdfPig.Content.Page pagina in pdf.GetPages())
                {
                    // Obtenemos el texto de una linea
                    var lineas = pagina.GetWords()
                        // Agrupa las palabras horizontalmente en la línea
                        .GroupBy(word => Math.Round(word.BoundingBox.Bottom, 1))
                        // Ordenamos de forma descendiente por coordenadas
                        .OrderByDescending(grupo => grupo.Key)
                        // Agrupamos las palabras ordenadas en una lista
                        .ToList();

                    // Recorremos todas las líneas
                    foreach (var linea in lineas)
                    {
                        string lineaTexto = string.Join(" ", linea.OrderBy(word => word.BoundingBox.Left).Select(word => word.Text));
                        texto.AppendLine(lineaTexto);
                    }

                    // Agrega una línea vacía entre página y página
                    texto.AppendLine();
                }
            }
            // Devuelve todo el texto ya formateado leido desde un pdf
            return texto.ToString();
        }
    }
}
