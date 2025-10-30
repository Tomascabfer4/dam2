using Microsoft.Win32;
using System.Collections.ObjectModel;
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

namespace PRA1_BII_Cabello_Tomas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool primerClickBotonAgregar = false;
        private bool primerClickBotonModificar = false;

        ObservableCollection<Persona> personas = new ObservableCollection<Persona>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private ObservableCollection<Persona> cargarDatosGrid()
        {

            DateTime fechaPersona1 = new DateTime(1990, 01, 01);
            personas.Add(new Persona()
            {
                NIF = "12345678A",
                Nombre = "Juan",
                Apellido1 = "Pérez",
                Apellido2 = "López",
                Nacimiento = fechaPersona1.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES")),
                Mensaje = "Hola, bienvenido soy Juan.",
                Imagen = "../Recursos/mario.png"
            });

            DateTime fechaPersona2 = new DateTime(1985, 05, 15);
            personas.Add(new Persona()
            {
                NIF = "87654321B",
                Nombre = "Ana",
                Apellido1 = "Gárcia",
                Apellido2 = "Martinez",
                Nacimiento = fechaPersona2.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES")),
                Mensaje = "Encantada de conocerte. Modificando un registro.",
                Imagen = "../Recursos/spiderman.png"
            });
            /*
            personas.Add(new Persona("12345678A",
                                     "Juan",
                                     "Pérez",
                                     "López",
                                     new DateTime(1990, 01, 01),
                                     "Hola, bienvenido soy Juan.",
                                     "Recursos/mario.png"));
            personas.Add(new Persona("87654321B",
                                     "Ana",
                                     "Gárcia",
                                     "Martinez",
                                     new DateTime(1985, 05, 15),
                                     "Encantada de conocerte. Modificando un registro.",
                                     "Recursos/spiderman.png"));
            */
            return personas;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            tablaPersonas.ItemsSource = cargarDatosGrid();
        }

        private void tablaPersonas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (tablaPersonas.SelectedItem != null)
            {
                Persona personaSeleccionada = tablaPersonas.SelectedItem as Persona;
                textboxNIF.Text = personaSeleccionada.NIF;
                textboxNombre.Text = personaSeleccionada.Nombre;
                textboxApellido1.Text = personaSeleccionada.Apellido1;
                textboxApellido2.Text = personaSeleccionada.Apellido2;
                FechaPersona.Text = personaSeleccionada.Nacimiento;
                textboxMensaje.Text = personaSeleccionada.Mensaje;
            }
        }
        private void agregarPersona_Click(object sender, RoutedEventArgs e)
        {
            if (!primerClickBotonAgregar)
            {
                resetearTextbox();
                habilitarTextBox();
                agregarPersona.Content = "Guardar Persona";
                primerClickBotonAgregar = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(textboxNIF.Text) && !string.IsNullOrEmpty(textboxNombre.Text)
                    && !string.IsNullOrEmpty(textboxApellido1.Text) && !string.IsNullOrEmpty(FechaPersona.Text))
                {
                    DateTime fecha = FechaPersona.SelectedDate.Value;
                    personas.Add(new Persona()
                    {
                        NIF = textboxNIF.Text,
                        Nombre = textboxNombre.Text,
                        Apellido1 = textboxApellido1.Text,
                        Apellido2 = textboxApellido2.Text,
                        Nacimiento = fecha.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES")),
                        Mensaje = textboxMensaje.Text,
                    });
                    MessageBox.Show("Persona agregada correctamente.");
                    agregarPersona.Content = "Agregar Persona";
                    primerClickBotonAgregar = false;
                }
                else
                {
                    MessageBox.Show("Por favor, completa todos los campos obligatorios(NIF, Nombre, Apellido 1, Fecha de Nacimiento).");
                }
            }
        }

        private void resetearTextbox()
        {
            textboxNIF.Text = null;
            textboxNombre.Text = null;
            textboxApellido1.Text = null;
            textboxApellido2.Text = null;
            FechaPersona.Text = null;
            textboxMensaje.Text = null;
        }

        private void habilitarTextBox()
        {
            textboxNIF.IsReadOnly = false;
            textboxNombre.IsReadOnly = false;
            textboxApellido1.IsReadOnly = false;
            textboxApellido2.IsReadOnly = false;
            FechaPersona.IsHitTestVisible = true;
            textboxMensaje.IsReadOnly = false;
        }
        private void modificarPersona_Click(object sender, RoutedEventArgs e)
        {
            Persona personaSeleccionada = tablaPersonas.SelectedItem as Persona;

            if (personaSeleccionada != null)
            {
                if (!primerClickBotonModificar)
                {
                    habilitarTextBox();
                    modificarPersona.Content = "Guardar Persona";
                    primerClickBotonModificar = true;
                }
                else if (!string.IsNullOrEmpty(textboxNIF.Text) && !string.IsNullOrEmpty(textboxNombre.Text)
                         && !string.IsNullOrEmpty(textboxApellido1.Text) && !string.IsNullOrEmpty(FechaPersona.Text))
                {
                    DateTime fecha = FechaPersona.SelectedDate.Value;
                    personaSeleccionada.NIF = textboxNIF.Text;
                    personaSeleccionada.Nombre = textboxNombre.Text;
                    personaSeleccionada.Apellido1 = textboxApellido1.Text;
                    personaSeleccionada.Apellido2 = textboxApellido2.Text;
                    personaSeleccionada.Nacimiento = fecha.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES"));
                    personaSeleccionada.Mensaje = textboxMensaje.Text;
                    tablaPersonas.Items.Refresh();
                    modificarPersona.Content = "Modificar Persona";
                    primerClickBotonModificar = false;
                }
                else
                {
                    MessageBox.Show("Por favor, completa todos los campos obligatorios(NIF, Nombre, Apellido 1, Fecha de Nacimiento).");
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar una persona en la tabla.");
            }

        }

        private void borrarPersona_Click(object sender, RoutedEventArgs e)
        {
            Persona personaSeleccionada = tablaPersonas.SelectedItem as Persona;

            if (personaSeleccionada != null)
            {
                MessageBoxResult eleccion = MessageBox.Show("¿Estás seguro de que deseas borrar a esta persona?", "Confirmar eliminación", MessageBoxButton.YesNo);
                if (eleccion == MessageBoxResult.Yes)
                {
                    personas.Remove(personaSeleccionada);
                    tablaPersonas.Items.Refresh();
                    MessageBox.Show("Persona borrada correctamente.");
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar una persona en la tabla.");
            }
        }

        private void seleccionarImagen_Click(object sender, RoutedEventArgs e)
        {
            Persona personaSeleccionada = tablaPersonas.SelectedItem as Persona;

            if (personaSeleccionada != null)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*"
                };
                if (openFileDialog.ShowDialog() == true)
                {
                    personaSeleccionada.Imagen = openFileDialog.FileName;
                    tablaPersonas.Items.Refresh(); MessageBox.Show("Imagen seleccionada correctamente.");
                }
            }
            else
            {
                MessageBox.Show("Antes deberas seleccionar una persona en la tabla.");
            }
        }
    }
}