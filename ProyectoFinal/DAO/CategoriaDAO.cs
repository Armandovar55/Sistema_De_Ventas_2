using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DAO
{
    internal class CategoriaDAO
    {

        ConexionDB conexion = new ConexionDB();

        //REGISTRAR CATEGORIA

        public string agregarCategoria(CategoriaDTO categoria)
        {
            string resultado = "";

            string sql = @"INSERT INTO Categorias
                           (NombreCategoria, Descripcion, Estado)
                           VALUES
                           (@NombreCategoria, @Descripcion, @Estado);";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                cmd.Parameters.AddWithValue("@Descripcion", categoria.Descripcion);
                cmd.Parameters.AddWithValue("@Estado", categoria.Estado);

                cmd.ExecuteNonQuery();

                resultado = "Categoria registrada correctamente";
            }

            return resultado;
        }


        //CONSULTAR TODAS LAS CATEGORIAS

        public List<CategoriaDTO> consultarCategorias()
        {
            List<CategoriaDTO> listaCategorias = new List<CategoriaDTO>();

            string sql = @"SELECT IdCategoria, NombreCategoria,
                           Descripcion, Estado
                           FROM Categorias;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                while (respuestaBD.Read())
                {
                    CategoriaDTO categoria = new CategoriaDTO();

                    categoria.IdCategoria = Convert.ToInt32(respuestaBD["IdCategoria"]);
                    categoria.NombreCategoria = respuestaBD["NombreCategoria"].ToString();
                    categoria.Descripcion = respuestaBD["Descripcion"].ToString();
                    categoria.Estado = Convert.ToBoolean(respuestaBD["Estado"]);

                    listaCategorias.Add(categoria);
                }
            }

            return listaCategorias;
        }


        //BUSCAR CATEGORIA

        public CategoriaDTO buscarCategoria(string nombre)
        {
            CategoriaDTO categoria = null;

            string sql = @"SELECT IdCategoria, NombreCategoria,
                           Descripcion, Estado
                           FROM Categorias
                           WHERE NombreCategoria = @NombreCategoria;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@NombreCategoria", nombre);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                if (respuestaBD.Read())
                {
                    categoria = new CategoriaDTO();

                    categoria.IdCategoria = Convert.ToInt32(respuestaBD["IdCategoria"]);
                    categoria.NombreCategoria = respuestaBD["NombreCategoria"].ToString();
                    categoria.Descripcion = respuestaBD["Descripcion"].ToString();
                    categoria.Estado = Convert.ToBoolean(respuestaBD["Estado"]);
                }
            }

            return categoria;
        }


        //MODIFICAR CATEGORIA

        public string modificarCategoria(CategoriaDTO categoria)
        {
            string resultado = "";

            string sql = @"UPDATE Categorias
                           SET NombreCategoria = @NombreCategoria,
                               Descripcion = @Descripcion,
                               Estado = @Estado
                           WHERE IdCategoria = @IdCategoria;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdCategoria", categoria.IdCategoria);
                cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                cmd.Parameters.AddWithValue("@Descripcion", categoria.Descripcion);
                cmd.Parameters.AddWithValue("@Estado", categoria.Estado);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Categoria modificada correctamente";
                }
                else
                {
                    resultado = "No se encontro la categoria";
                }
            }

            return resultado;
        }


        //DESACTIVAR CATEGORIA

        public string desactivarCategoria(int id)
        {
            string resultado = "";

            string sql = @"UPDATE Categorias
                           SET Estado = 0
                           WHERE IdCategoria = @IdCategoria;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdCategoria", id);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Categoria desactivada correctamente";
                }
                else
                {
                    resultado = "No se encontro la categoria";
                }
            }

            return resultado;
        }

    }
}
