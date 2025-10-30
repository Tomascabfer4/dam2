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
using static System.Net.Mime.MediaTypeNames;

namespace _01.HelloWPFSampleDynamic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CreateDynamicUI();
        }
        protected TextBox textBox1;
        protected Button button1;
        protected ListBox listBox1;
        private void CreateDynamicUI()
        {
            //Creamos el cuadro de texto
            textBox1 = new TextBox();
            textBox1.Name = "cuadroTexto";
            textBox1.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            textBox1.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            textBox1.Margin = new Thickness(124, 58, 0, 0);
            textBox1.TextWrapping = TextWrapping.Wrap;
            textBox1.Width = 290;
            textBox1.Height = 40;
            //Añadimos el textbox al grid
            RootLayout.Children.Add(textBox1);
            //Creamos el boton
            button1 = new Button();
            button1.Name = "Boton";
            button1.Content = "Pasar texto";
            button1.Width = 40;
            button1.Height = 115;
            button1.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            button1.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            button1.Margin = new Thickness(561, 58, 0, 0);
            button1.Click += new RoutedEventHandler(AddItemClick);
            //Añadimos el boton al grid
            RootLayout.Children.Add(button1);
        }
        //Metodo para pasar texto de textbox a listbox;
        private void AddItemClick(object sender, RoutedEventArgs e)
        {
            listBox1.Items.Add(textBox1.Text);
        }
    }
}