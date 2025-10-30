using System;
using System.Collections.Generic;

namespace entityejemplo1.Modelos;

public partial class Tabla5
{
    public int Idtabla5 { get; set; }

    public sbyte? Columna1tabla5 { get; set; }

    public string? Columna2tabla5 { get; set; }

    public int? IdTabla5Reflexivo { get; set; }

    public virtual Tabla5? IdTabla5ReflexivoNavigation { get; set; }

    public virtual ICollection<Tabla5> InverseIdTabla5ReflexivoNavigation { get; set; } = new List<Tabla5>();
}
