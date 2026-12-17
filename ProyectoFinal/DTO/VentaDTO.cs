using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DTO
{
    internal class VentaDTO
    {

        public int IdVenta { get; set; }

        public string NumeroVenta { get; set; }

        public DateTime FechaVenta { get; set; }

        public int IdCliente { get; set; }

        public string NombreCliente { get; set; }

        public int IdUsuario { get; set; }

        public string NombreUsuario { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Descuento { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Total { get; set; }

        public string MetodoPago { get; set; }

        public List<DetalleVentaDTO> Detalles { get; set; } = new List<DetalleVentaDTO>();
    }

    public class DetalleVentaDTO
    {

        public int IdDetalleVenta { get; set; }

        public int IdVenta { get; set; }

        public int IdProducto { get; set; }

        public string NombreProducto { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}
