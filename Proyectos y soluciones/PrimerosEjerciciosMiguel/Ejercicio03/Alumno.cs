using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Ejercicio03
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public int Nota { get; set; }

        public Alumno(string nombre, string apellidos, int nota)
        {
            Nombre = nombre;
            Apellidos = apellidos;
            Nota = nota;
        }

        public static Alumno[] CargarAlumnosDesdeArchivo(string rutaArchivo)
        {
            Alumno[] alumnos = new Alumno[2];
            int cont = 0;
            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);
                string nombre = "";
                string apellidos = "";
                int nota = 0;
                Alumno alumnoActual = null;
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith("Nombre:"))
                    {
                        if (cont < alumnos.Length && alumnoActual != null)
                        {
                            alumnos[cont] = alumnoActual;
                            cont++;
                        }
                        nombre = linea.Substring(8);
                        alumnoActual = new Alumno(nombre, "", 0);
                    }
                    else if (linea.StartsWith("Apellidos:") && alumnoActual != null)
                    {
                        apellidos = linea.Substring(11);
                        alumnoActual.Apellidos = apellidos;
                    }
                    else if (linea.StartsWith("Nota:") && alumnoActual != null)
                    {
                        if (int.TryParse(linea.Substring(6), out nota))
                        {
                            alumnoActual.Nota = nota;
                        }
                    }
                }
                if (cont < alumnos.Length && alumnoActual != null)
                {
                    alumnos[cont] = alumnoActual;
                    cont++;
                }
            }
            return alumnos;
        }


        public override string ToString()
        {
            return $"Nombre: {Nombre} | Apellidos: {Apellidos} | Nota: {Nota}";
        }


    }
}
