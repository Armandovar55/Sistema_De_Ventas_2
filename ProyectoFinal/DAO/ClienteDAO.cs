using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DAO
{
    internal class ClienteDAO
    {

        ConexionDB conexion = new ConexionDB();

        //REGISTRAR CLIENTE

        public string agregarCliente(ClienteDTO cliente)
        {
            string resultado = "";

            string sql = @"INSERT INTO Clientes
                           (Identificacion, NombreCompleto,
                           Telefono, Correo, Direccion, Estado)
                           VALUES
                           (@Identificacion, @NombreCompleto,
                           @Telefono, @Correo, @Direccion, @Estado);";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
                cmd.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@Correo", cliente.Correo);
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                cmd.Parameters.AddWithValue("@Estado", cliente.Estado);

                cmd.ExecuteNonQuery();

                resultado = "Cliente registrado correctamente";
            }

            return resultado;
        }


        //CONSULTAR TODOS LOS CLIENTES

        public List<ClienteDTO> consultarClientes()
        {
            List<ClienteDTO> listaClientes = new List<ClienteDTO>();

            string sql = @"SELECT IdCliente, Identificacion,
                           NombreCompleto, Telefono, Correo,
                           Direccion, Estado, FechaRegistro
                           FROM Clientes;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                while (respuestaBD.Read())
                {
                    ClienteDTO cliente = new ClienteDTO();

                    cliente.IdCliente = Convert.ToInt32(respuestaBD["IdCliente"]);
                    cliente.Identificacion = respuestaBD["Identificacion"].ToString();
                    cliente.NombreCompleto = respuestaBD["NombreCompleto"].ToString();
                    cliente.Telefono = respuestaBD["Telefono"].ToString();
                    cliente.Correo = respuestaBD["Correo"].ToString();
                    cliente.Direccion = respuestaBD["Direccion"].ToString();
                    cliente.Estado = Convert.ToBoolean(respuestaBD["Estado"]);
                    cliente.FechaRegistro = Convert.ToDateTime(respuestaBD["FechaRegistro"]);

                    listaClientes.Add(cliente);
                }
            }

            return listaClientes;
        }


        //BUSCAR CLIENTE POR IDENTIFICACION

        public ClienteDTO buscarCliente(string identificacion)
        {
            ClienteDTO cliente = null;

            string sql = @"SELECT IdCliente, Identificacion,
                           NombreCompleto, Telefono, Correo,
                           Direccion, Estado, FechaRegistro
                           FROM Clientes
                           WHERE Identificacion = @Identificacion;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Identificacion", identificacion);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                if (respuestaBD.Read())
                {
                    cliente = new ClienteDTO();

                    cliente.IdCliente = Convert.ToInt32(respuestaBD["IdCliente"]);
                    cliente.Identificacion = respuestaBD["Identificacion"].ToString();
                    cliente.NombreCompleto = respuestaBD["NombreCompleto"].ToString();
                    cliente.Telefono = respuestaBD["Telefono"].ToString();
                    cliente.Correo = respuestaBD["Correo"].ToString();
                    cliente.Direccion = respuestaBD["Direccion"].ToString();
                    cliente.Estado = Convert.ToBoolean(respuestaBD["Estado"]);
                    cliente.FechaRegistro = Convert.ToDateTime(respuestaBD["FechaRegistro"]);
                }
            }

            return cliente;
        }


        //MODIFICAR CLIENTE

        public string modificarCliente(ClienteDTO cliente)
        {
            string resultado = "";

            string sql = @"UPDATE Clientes
                           SET Identificacion = @Identificacion,
                               NombreCompleto = @NombreCompleto,
                               Telefono = @Telefono,
                               Correo = @Correo,
                               Direccion = @Direccion,
                               Estado = @Estado
                           WHERE IdCliente = @IdCliente;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                cmd.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
                cmd.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@Correo", cliente.Correo);
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                cmd.Parameters.AddWithValue("@Estado", cliente.Estado);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Cliente modificado correctamente";
                }
                else
                {
                    resultado = "No se encontro el cliente";
                }
            }

            return resultado;
        }


        //DESACTIVAR CLIENTE

        public string desactivarCliente(int id)
        {
            string resultado = "";

            string sql = @"UPDATE Clientes
                           SET Estado = 0
                           WHERE IdCliente = @IdCliente;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdCliente", id);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Cliente desactivado correctamente";
                }
                else
                {
                    resultado = "No se encontro el cliente";
                }
            }

            return resultado;
        }
    }
}
