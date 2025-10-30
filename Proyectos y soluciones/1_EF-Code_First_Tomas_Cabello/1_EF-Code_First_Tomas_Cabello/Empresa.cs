using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class Empresa
    {
        [Key]
        public int EmpresaID { get; set; }
        [Required]
        public string Nombre { get; set; }

        public ICollection<Venta> MisVentas { get; set; } = new List<Venta>();
        public ICollection<TrabajadorEmpresa> TrabajadorEmpresas { get; set; } = new List<TrabajadorEmpresa>();
    }
}
