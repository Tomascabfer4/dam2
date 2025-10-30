using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class Trabajador
    {
        [Key]
        public int TrabajadorID { get; set; }
        [Required]
        public string Nombre { get; set; }
        public DateTime Fecha_nacimiento { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public ICollection<TrabajadorEmpresa> TrabajadorEmpresas { get; set; } = new List<TrabajadorEmpresa>();
        public ICollection<DepartamentoTrabajador> DepartamentoTrabajadors { get; set; } = new List<DepartamentoTrabajador>();
    }
}
