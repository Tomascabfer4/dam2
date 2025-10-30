using System;
using System.Collections.Generic;

namespace entityejemplo1.Modelos;

public partial class Tabla34
{
    public int IdTabla34 { get; set; }

    public int? IdTabla3 { get; set; }

    public int? IdTabla4 { get; set; }

    public float? Campo1tabla34 { get; set; }

    public virtual Tabla3? IdTabla3Navigation { get; set; }

    public virtual Tabla4? IdTabla4Navigation { get; set; }
}
