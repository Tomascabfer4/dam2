using System;
using System.Collections.Generic;

namespace entityejemplo1.Modelos;

public partial class Tabla1
{
    public int Idtabla1 { get; set; }

    public string Campo1 { get; set; } = null!;

    public string Campo2 { get; set; } = null!;

    public string Campo3 { get; set; } = null!;

    public virtual ICollection<Tabla2> Tabla2s { get; set; } = new List<Tabla2>();
}
