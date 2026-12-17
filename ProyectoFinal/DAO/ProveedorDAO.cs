using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DAO
{
    internal class ProveedorDAO
    {

        ConexionDB conexion = new ConexionDB();

        //REGISTRAR PROVEEDOR

        public string agregarProveedor(ProveedorDTO proveedor)
        {
            string resultado = "";

            string sql = @"INSERT INTO Proveedores
                           (NombreEmpresa, NombreContacto,
                           Telefono, Correo, Direccion, Estado)
                           VALUES
                           (@NombreEmpresa, @NombreContacto,
                           @Telefono, @Correo, @Direccion, @Estado);";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@NombreEmpresa", proveedor.NombreEmpresa);
                cmd.Parameters.AddWithValue("@NombreContacto", proveedor.NombreContacto);
                cmd.Parameters.AddWithValue("@Telefono", proveedor.Telefono);
                cmd.Parameters.AddWithValue("@Correo", proveedor.Correo);
                cmd.Parameters.AddWithValue("@Direccion", proveedor.Direccion);
                cmd.Parameters.AddWithValue("@Estado", proveedor.Estado);

                cmd.ExecuteNonQuery();

                resultado = "Proveedor registrado correctamente";
            }

            return resultado;
        }


        //CONSULTAR TODOS LOS PROVEEDORES

        public List<ProveedorDTO> consultarProveedores()
        {
            List<ProveedorDTO> listaProveedores =
                new List<ProveedorDTO>();

            string sql = @"SELECT IdProveedor, NombreEmpresa,
                           NombreContacto, Telefono, Correo,
                           Direccion, Estado
                           FROM Proveedores;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                while (respuestaBD.Read())
                {
                    ProveedorDTO proveedor = new ProveedorDTO();

                    proveedor.IdProveedor = Convert.ToInt32(respuestaBD["IdProveedor"]);
                    proveedor.NombreEmpresa = respuestaBD["NombreEmpresa"].ToString();
                    proveedor.NombreContacto = respuestaBD["NombreContacto"].ToString();
                    proveedor.Telefono = respuestaBD["Telefono"].ToString();
                    proveedor.Correo = respuestaBD["Correo"].ToString();
                    proveedor.Direccion = respuestaBD["Direccion"].ToString();
                    proveedor.Estado = Convert.ToBoolean(respuestaBD["Estado"]);

                    listaProveedores.Add(proveedor);
                }
            }

            return listaProveedores;
        }


        //BUSCAR PROVEEDOR

        public ProveedorDTO buscarProveedor(string nombre)
        {
            ProveedorDTO proveedor = null;

            string sql = @"SELECT IdProveedor, NombreEmpresa,
                           NombreContacto, Telefono, Correo,
                           Direccion, Estado
                           FROM Proveedores
                           WHERE NombreEmpresa = @NombreEmpresa;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@NombreEmpresa", nombre);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                if (respuestaBD.Read())
                {
                    proveedor = new ProveedorDTO();

                    proveedor.IdProveedor = Convert.ToInt32(respuestaBD["IdProveedor"]);
                    proveedor.NombreEmpresa = respuestaBD["NombreEmpresa"].ToString();
                    proveedor.NombreContacto = respuestaBD["NombreContacto"].ToString();
                    proveedor.Telefono = respuestaBD["Telefono"].ToString();
                    proveedor.Correo = respuestaBD["Correo"].ToString();
                    proveedor.Direccion = respuestaBD["Direccion"].ToString();
                    proveedor.Estado = Convert.ToBoolean(respuestaBD["Estado"]);
                }
            }

            return proveedor;
        }


        //MODIFICAR PROVEEDOR

        public string modificarProveedor(ProveedorDTO proveedor)
        {
            string resultado = "";

            string sql = @"UPDATE Proveedores
                           SET NombreEmpresa = @NombreEmpresa,
                               NombreContacto = @NombreContacto,
                               Telefono = @Telefono,
                               Correo = @Correo,
                               Direccion = @Direccion,
                               Estado = @Estado
                           WHERE IdProveedor = @IdProveedor;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdProveedor", proveedor.IdProveedor);
                cmd.Parameters.AddWithValue("@NombreEmpresa", proveedor.NombreEmpresa);
                cmd.Parameters.AddWithValue("@NombreContacto", proveedor.NombreContacto);
                cmd.Parameters.AddWithValue("@Telefono", proveedor.Telefono);
                cmd.Parameters.AddWithValue("@Correo", proveedor.Correo);
                cmd.Parameters.AddWithValue("@Direccion", proveedor.Direccion);
                cmd.Parameters.AddWithValue("@Estado", proveedor.Estado);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Proveedor modificado correctamente";
                }
                else
                {
                    resultado = "No se encontro el proveedor";
                }
            }

            return resultado;
        }


        //DESACTIVAR PROVEEDOR

        public string desactivarProveedor(int id)
        {
            string resultado = "";

            string sql = @"UPDATE Proveedores
                           SET Estado = 0
                           WHERE IdProveedor = @IdProveedor;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdProveedor", id);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Proveedor desactivado correctamente";
                }
                else
                {
                    resultado = "No se encontro el proveedor";
                }
            }

            return resultado;
        }

    }
}
