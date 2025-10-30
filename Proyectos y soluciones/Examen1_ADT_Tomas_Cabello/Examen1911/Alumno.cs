using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen1911
{
    internal class Alumno
    {
        public int IdAlumno { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        public int Edad { get; set; }

        public Alumno(int idAlumno, string nombre, string apellidos, string direccion, int edad)
        {
            this.IdAlumno = idAlumno;
            this.Nombre = nombre;
            this.Apellidos = apellidos;
            this.Direccion = direccion;
            this.Edad = edad;
        }

        public Alumno()
        {
            this.IdAlumno = 0;
            this.Nombre = string.Empty;
            this.Apellidos = string.Empty;
            this.Direccion = string.Empty;
            this.Edad = 0;
        }

    }
}
