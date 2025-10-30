using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01
{
    internal class Autor
    {
        private String nombre;
        private Int16 edad;
        private String nombrelibro;
        public Autor(String nombre,Int16 edad, String nombrelibro)
        {
            this.AutorNombre = nombre;
            this.AutorEdad = edad;
            this.AutorNombreLibro = nombrelibro;
        }

        public String AutorNombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public Int16 AutorEdad
        {
            get { return edad; }
            set { edad = value; }
        }
        public String AutorNombreLibro
        {
            get { return nombrelibro; }
            set { nombrelibro = value; }
        } 

    }
}
