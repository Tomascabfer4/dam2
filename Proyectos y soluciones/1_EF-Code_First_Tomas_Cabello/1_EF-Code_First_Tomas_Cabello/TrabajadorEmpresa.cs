using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class TrabajadorEmpresa
    {
        public int TrabajadorId { get; set; }
        public Trabajador Trabajador { get; set; } // Relación con trabajador
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } // Relación con empresa
        //Atributos adicionales
        public double Sueldo { get; set; }
        public DateTime Fecha_alta { get; set; }
        public DateTime Fecha_baja { get; set; }

    }
}
