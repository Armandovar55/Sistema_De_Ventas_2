using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DTO
{
    internal class ClienteDTO
    {
        public int IdCliente { get; set; }
        public string Identificacion { get; set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
