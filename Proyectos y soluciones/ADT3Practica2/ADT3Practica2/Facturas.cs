using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADT3Practica2
{
    class Factura
    {
        public int IdCliente { get; set; }
        public DateTime fechaFactura { get; set; }
        public String concepto { get; set; }
        public double cantidad { get; set; }

        public Factura(int idCliente, DateTime fechaFaptura, String concepto, double cantidad)
        {
            this.IdCliente = idCliente;
            this.fechaFactura = fechaFaptura;
            this.concepto = concepto;
            this.cantidad = cantidad;
        }
    }
}
