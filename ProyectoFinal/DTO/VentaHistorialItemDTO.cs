using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DTO
{
    internal class VentaHistorialItemDTO
    {
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; }
        public string Usuario { get; set; }
        public string MetodoPago { get; set; }
        public int CantidadLineas { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }

    }
}
