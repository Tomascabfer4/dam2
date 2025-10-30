using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_DataGridConDetalles
{
    internal class Usuario
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public DateTime fecNac { get; set; }
        public string imageurl { get; set; }
        public string detalle
        {
            get
            {
                return String.Format("{0} nació {1} y está es una descripción larga de la persona", this.nombre, this.fecNac.ToLongDateString());
            }
        }

    }
}
