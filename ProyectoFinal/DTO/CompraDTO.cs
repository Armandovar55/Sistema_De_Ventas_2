using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DTO
{
    public class CompraDTO
    {

        public int IdCompra { get; set; }

        public string NumeroCompra { get; set; }

        public DateTime FechaCompra { get; set; }

        public int IdProveedor { get; set; }

        public string NombreProveedor { get; set; }

        public int IdUsuario { get; set; }

        public string NombreUsuario { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Total { get; set; }

        //----------------------------------
        public int? IdProducto { get; set; }

        public string NombreProducto { get; set; }

        public int? Cantidad { get; set; }

        public decimal? PrecioCompra { get; set; }


        public CompraDTO()
        {
            NumeroCompra = string.Empty;
            FechaCompra = DateTime.Now;
        }

    }

    public class DetalleCompraDTO
    {

        public int IdDetalleCompra { get; set; }

        public int IdCompra { get; set; }

        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } 

        public int Cantidad { get; set; }

        public decimal PrecioCompra { get; set; }

        public decimal Subtotal { get; set; }


    }

}
