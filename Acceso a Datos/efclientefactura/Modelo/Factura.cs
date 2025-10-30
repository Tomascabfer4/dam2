using System;
using System.Collections.Generic;

namespace efclientefactura.Modelo;

public partial class Factura
{
    public int IdFactura { get; set; }

    public string? Concepto { get; set; }

    public float? Importe { get; set; }

    public int? IdCliente { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }
}
