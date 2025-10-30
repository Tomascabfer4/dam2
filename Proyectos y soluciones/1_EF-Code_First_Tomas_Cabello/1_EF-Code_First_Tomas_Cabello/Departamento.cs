using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class Departamento
    {
        [Key]
        public int DepartamentoId { get; set; }
        [Required]
        public string Nombre { get; set; }
        public ICollection<DepartamentoTrabajador> DepartamentoTrabajadors { get; set; } = new List<DepartamentoTrabajador>();

        // Propiedad para almacenar el Id del departamentoPadre
        public int? DepartamentoPadreId { get; set; }
        // Propiedad de navegación para el departamentoPadre del departamento
        public virtual Departamento DepartamentoPadre { get; set; }
        // Propiedad de navegación para los empleados supervisados
        public virtual ICollection<Departamento> DepartamentosHijos { get; set; }
        public Departamento()
        {
            DepartamentosHijos = new List<Departamento>();
        }
    }
}

