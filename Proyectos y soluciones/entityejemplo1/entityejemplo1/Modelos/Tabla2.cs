using System;
using System.Collections.Generic;

namespace entityejemplo1.Modelos;

public partial class Tabla2
{
    public int Idtabla2 { get; set; }

    public int Campo1tabla2 { get; set; }

    public string Campo2tabla2 { get; set; } = null!;

    public int Idtabla1 { get; set; }

    public virtual Tabla1 Idtabla1Navigation { get; set; } = null!;
}
