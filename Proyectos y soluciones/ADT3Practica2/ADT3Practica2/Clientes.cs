using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADT3Practica2
{

    class Cliente
    {
        public int Id { get; set; }
        public String nombre { get; set; }
        public String direccion { get; set; }
        public DateTime fechaNacimiento { get; set; }

        public Cliente(String nombre, String direccion, DateTime fechaNacimiento)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.fechaNacimiento = fechaNacimiento;
        }

    }

}
