using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_EF_Code_First_Tomas_Cabello
{
    public class Venta
    {
        [Key]
        public int VentasID { get; set; }
        [Required]
        public int Importe { get; set; }
        public DateTime Fecha { get; set; }
        public int EmpresaID { get; set; }

        [ForeignKey("EmpresaID")]
        public Empresa MiEmpresa { get; set; }
    }
}
