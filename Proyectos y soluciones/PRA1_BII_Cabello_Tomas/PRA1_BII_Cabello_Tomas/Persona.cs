using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRA1_BII_Cabello_Tomas
{
    public class Persona
    {
        public string NIF { get; set; }
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Nacimiento { get; set; }
        public string Mensaje { get; set; }
        public string Imagen { get; set; }

        /*
        public Persona(string nif, string nombre, string apellido1, string apellido2, DateTime nacimiento, string mensaje, string imagen)
        {
            NIF = nif;
            Nombre = nombre;
            Apellido1 = apellido1;
            Apellido2 = apellido2;
            Nacimiento = nacimiento;
            Mensaje = mensaje;
            Imagen = imagen;
        }
        */
    }
}
