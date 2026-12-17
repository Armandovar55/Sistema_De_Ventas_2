using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DTO
{
    internal class UsuarioDTO
    {

        public int IdUsuario { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public string UsuarioLogin { get; set; }

        public string Correo { get; set; }

        public string Contrasena { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaCreacion { get; set; }

        public int IdRol { get; set; }

        public string NombreRol { get; set; }
    }
}
