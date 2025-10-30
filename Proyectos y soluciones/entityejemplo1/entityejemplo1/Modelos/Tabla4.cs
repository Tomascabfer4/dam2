using System;
using System.Collections.Generic;

namespace entityejemplo1.Modelos;

public partial class Tabla4
{
    public int Idtabla4 { get; set; }

    public string? Columna1tabla4 { get; set; }

    public DateTime? Columna2tabla4 { get; set; }

    public virtual ICollection<Tabla34> Tabla34s { get; set; } = new List<Tabla34>();
}
