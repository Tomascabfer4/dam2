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
using System.Collections.Generic;
using Microsoft.Win32;

namespace Ejercicio03
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Alumno[] alumnos;
        public string rutaArchivo;
        public int posicion = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ventanadearchivo = new OpenFileDialog();
            ventanadearchivo.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (ventanadearchivo.ShowDialog() == true)
            {
                rutaArchivo = ventanadearchivo.FileName;
                alumnos = Alumno.CargarAlumnosDesdeArchivo(rutaArchivo);
                primerTextbox.Text = alumnos[0].Nombre.ToUpper();
                segundoTextbox.Text = alumnos[0].Apellidos.ToUpper();
                tercerTextbox.Text = alumnos[0].Nota.ToString().ToUpper();
            }
        }

        private void primero_Click(object sender, RoutedEventArgs e)
        {
            if (rutaArchivo != null)
            {
                alumnos = Alumno.CargarAlumnosDesdeArchivo(rutaArchivo);
                primerTextbox.Text = alumnos[0].Nombre.ToUpper();
                segundoTextbox.Text = alumnos[0].Apellidos.ToUpper();
                tercerTextbox.Text = alumnos[0].Nota.ToString().ToUpper();
                posicion = 0;
            }
            else
            {
                MessageBox.Show("Tendrás que seleccionar un archivo antes.");
            }
        }

        private void anterior_Click(object sender, RoutedEventArgs e)
        {
            if (rutaArchivo != null)
            {
                if (posicion == 1)
                {
                    primerTextbox.Text = alumnos[0].Nombre.ToUpper();
                    segundoTextbox.Text = alumnos[0].Apellidos.ToUpper();
                    tercerTextbox.Text = alumnos[0].Nota.ToString().ToUpper();
                    posicion = 0;
                }
            }
            else
            {
                MessageBox.Show("Tendrás que seleccionar un archivo antes.");
            }
        }

        private void siguiente_Click(object sender, RoutedEventArgs e)
        {
            if (rutaArchivo != null)
            {
                if (posicion == 0)
                {
                    primerTextbox.Text = alumnos[1].Nombre.ToUpper();
                    segundoTextbox.Text = alumnos[1].Apellidos.ToUpper();
                    tercerTextbox.Text = alumnos[1].Nota.ToString().ToUpper();
                    posicion = 1;
                }
            }
            else
            {
                MessageBox.Show("Tendrás que seleccionar un archivo antes.");
            }
        }

        private void ultimo_Click(object sender, RoutedEventArgs e)
        {
            if (rutaArchivo != null)
            {
                alumnos = Alumno.CargarAlumnosDesdeArchivo(rutaArchivo);
                primerTextbox.Text = alumnos[1].Nombre.ToUpper();
                segundoTextbox.Text = alumnos[1].Apellidos.ToUpper();
                tercerTextbox.Text = alumnos[1].Nota.ToString().ToUpper();
                posicion = 1;
            }
            else
            {
                MessageBox.Show("Tendrás que seleccionar un archivo antes.");
            }
        }
    }
}