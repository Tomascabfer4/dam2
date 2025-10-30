using System;
using System.Collections.Generic;

namespace efClienteFactura.Modelos;

public partial class Factura
{
    public int IdFacturas { get; set; }

    public string? Concepto { get; set; }

    public float? Importe { get; set; }

    public int? IdCliente { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }
}
