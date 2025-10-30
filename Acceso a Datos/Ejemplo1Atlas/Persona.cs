using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo1Atlas
{
    
        public class Persona
        {
            public string Id { get; set; } // Especifica el tipo de _id (por ejemplo, string)
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public string Ocupacion { get; set; }
            public string[] Hobbies { get; set; }
            public DateTime FechaRegistro { get; set; }
        }

    
}
