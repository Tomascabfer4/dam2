using LiteDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ADT3Practica2
{
    /// <summary>
    /// Lógica de interacción para CrearCliente.xaml
    /// </summary>
    public partial class CrearCliente : Window
    {
        LiteDatabase baseDeDatos;
        String nombreBBDD = "Ferreteria";
        String nombreColeccionClientes = "Clientes";
        String nombreColeccionFacturas = "Facturas";
        Cliente cliente = new Cliente(null, null, DateTime.Now);
        public CrearCliente(LiteDatabase basededatos)
        {
            InitializeComponent();
            baseDeDatos = basededatos;
        }

        private void agregarcliente_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nombreCliente.Text) || string.IsNullOrWhiteSpace(direccionCliente.Text))
            {
                MessageBox.Show("Antes deberas de completar todos los datos del cliente", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Cliente añadido", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
                var coleccionClientes = baseDeDatos.GetCollection<Cliente>(nombreColeccionClientes);
                if (fechaCliente.SelectedDate.HasValue)
                {
                    cliente = new Cliente(nombreCliente.Text, direccionCliente.Text, fechaCliente.SelectedDate.Value);
                    coleccionClientes.Insert(cliente);
                }
            }
        }
    }
}

