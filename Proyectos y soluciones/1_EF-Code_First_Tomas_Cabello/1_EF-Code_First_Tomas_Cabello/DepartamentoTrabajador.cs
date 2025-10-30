using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class DepartamentoTrabajador
    {

        public int TrabajadorId { get; set; }
        public Trabajador Trabajador { get; set; } // Relación con trabajador
        public int DepartamentoId { get; set; }
        public Departamento Departamento { get; set; } // Relación con departamento
        //Atributo adicional
        public string Cargo { get; set; }
    }
}
