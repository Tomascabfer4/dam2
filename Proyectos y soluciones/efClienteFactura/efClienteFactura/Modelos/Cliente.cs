using System;
using System.Collections.Generic;

namespace efClienteFactura.Modelos;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string? Nombre { get; set; }

    public int? Edad { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
