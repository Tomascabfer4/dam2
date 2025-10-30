using System;
using System.Collections.Generic;

namespace entityejemplo1.Modelos;

public partial class Tabla3
{
    public int Idtabla3 { get; set; }

    public int Columna1tabla3 { get; set; }

    public int Columna2tabla3 { get; set; }

    public virtual ICollection<Tabla34> Tabla34s { get; set; } = new List<Tabla34>();
}
