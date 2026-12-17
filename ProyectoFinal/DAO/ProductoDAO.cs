using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal.DAO
{
    internal class ProductoDAO
    {

        ConexionDB conexion = new ConexionDB();

        //REGISTRAR PRODUCTO

        public string agregarProducto(ProductoDTO producto)
        {
            string resultado = "";

            string sql = @"INSERT INTO Productos
                           (CodigoProducto, NombreProducto,
                           Descripcion, PrecioCompra, PrecioVenta,
                           StockActual, StockMinimo, IdCategoria, Estado)
                           VALUES
                           (@CodigoProducto, @NombreProducto,
                           @Descripcion, @PrecioCompra, @PrecioVenta,
                           @StockActual, @StockMinimo, @IdCategoria, @Estado);";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@CodigoProducto", producto.CodigoProducto);
                cmd.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
                cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                cmd.Parameters.AddWithValue("@PrecioCompra", producto.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
                cmd.Parameters.AddWithValue("@StockActual", producto.StockActual);
                cmd.Parameters.AddWithValue("@StockMinimo", producto.StockMinimo);
                cmd.Parameters.AddWithValue("@IdCategoria", producto.IdCategoria);
                cmd.Parameters.AddWithValue("@Estado", producto.Estado);

                cmd.ExecuteNonQuery();

                resultado = "Producto registrado correctamente";
            }

            return resultado;
        }


        //CONSULTAR TODOS LOS PRODUCTOS

        public List<ProductoDTO> consultarProductos()
        {
            List<ProductoDTO> listaProductos = new List<ProductoDTO>();

            string sql = @"SELECT P.*, C.NombreCategoria
                           FROM Productos P
                           INNER JOIN Categorias C
                           ON P.IdCategoria = C.IdCategoria;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                while (respuestaBD.Read())
                {
                    ProductoDTO producto = new ProductoDTO();

                    producto.IdProducto = Convert.ToInt32(respuestaBD["IdProducto"]);
                    producto.CodigoProducto = respuestaBD["CodigoProducto"].ToString();
                    producto.NombreProducto = respuestaBD["NombreProducto"].ToString();
                    producto.Descripcion = respuestaBD["Descripcion"].ToString();
                    producto.PrecioCompra = Convert.ToDecimal(respuestaBD["PrecioCompra"]);
                    producto.PrecioVenta = Convert.ToDecimal(respuestaBD["PrecioVenta"]);
                    producto.StockActual = Convert.ToInt32(respuestaBD["StockActual"]);
                    producto.StockMinimo = Convert.ToInt32(respuestaBD["StockMinimo"]);
                    producto.IdCategoria = Convert.ToInt32(respuestaBD["IdCategoria"]);
                    producto.NombreCategoria = respuestaBD["NombreCategoria"].ToString();
                    producto.Estado = Convert.ToBoolean(respuestaBD["Estado"]);
                    producto.FechaRegistro = Convert.ToDateTime(respuestaBD["FechaRegistro"]);

                    listaProductos.Add(producto);
                }
            }

            return listaProductos;
        }


        //BUSCAR PRODUCTO POR CODIGO

        public ProductoDTO buscarProducto(string codigo)
        {
            ProductoDTO producto = null;

            string sql = @"SELECT P.*, C.NombreCategoria
                           FROM Productos P
                           INNER JOIN Categorias C
                           ON P.IdCategoria = C.IdCategoria
                           WHERE P.CodigoProducto = @CodigoProducto;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@CodigoProducto", codigo);

                SqlDataReader respuestaBD = cmd.ExecuteReader();

                if (respuestaBD.Read())
                {
                    producto = new ProductoDTO();

                    producto.IdProducto = Convert.ToInt32(respuestaBD["IdProducto"]);
                    producto.CodigoProducto = respuestaBD["CodigoProducto"].ToString();
                    producto.NombreProducto = respuestaBD["NombreProducto"].ToString();
                    producto.Descripcion = respuestaBD["Descripcion"].ToString();
                    producto.PrecioCompra = Convert.ToDecimal(respuestaBD["PrecioCompra"]);
                    producto.PrecioVenta = Convert.ToDecimal(respuestaBD["PrecioVenta"]);
                    producto.StockActual = Convert.ToInt32(respuestaBD["StockActual"]);
                    producto.StockMinimo = Convert.ToInt32(respuestaBD["StockMinimo"]);
                    producto.IdCategoria = Convert.ToInt32(respuestaBD["IdCategoria"]);
                    producto.NombreCategoria = respuestaBD["NombreCategoria"].ToString();
                    producto.Estado = Convert.ToBoolean(respuestaBD["Estado"]);
                    producto.FechaRegistro = Convert.ToDateTime(respuestaBD["FechaRegistro"]);
                }
            }

            return producto;
        }


        //MODIFICAR PRODUCTO

        public string modificarProducto(ProductoDTO producto)
        {
            string resultado = "";

            string sql = @"UPDATE Productos
                           SET CodigoProducto = @CodigoProducto,
                               NombreProducto = @NombreProducto,
                               Descripcion = @Descripcion,
                               PrecioCompra = @PrecioCompra,
                               PrecioVenta = @PrecioVenta,
                               StockMinimo = @StockMinimo,
                               IdCategoria = @IdCategoria,
                               Estado = @Estado
                           WHERE IdProducto = @IdProducto;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdProducto", producto.IdProducto);
                cmd.Parameters.AddWithValue("@CodigoProducto", producto.CodigoProducto);
                cmd.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
                cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                cmd.Parameters.AddWithValue("@PrecioCompra", producto.PrecioCompra);
                cmd.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
                cmd.Parameters.AddWithValue("@StockMinimo", producto.StockMinimo);
                cmd.Parameters.AddWithValue("@IdCategoria", producto.IdCategoria);
                cmd.Parameters.AddWithValue("@Estado", producto.Estado);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Producto modificado correctamente";
                }
                else
                {
                    resultado = "No se encontro el producto";
                }
            }

            return resultado;
        }


        //DESACTIVAR PRODUCTO

        public string desactivarProducto(int id)
        {
            string resultado = "";

            string sql = @"UPDATE Productos
                           SET Estado = 0
                           WHERE IdProducto = @IdProducto;";

            using (SqlConnection con = conexion.CrearConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdProducto", id);

                int respuesta = cmd.ExecuteNonQuery();

                if (respuesta > 0)
                {
                    resultado = "Producto desactivado correctamente";
                }
                else
                {
                    resultado = "No se encontro el producto";
                }
            }

            return resultado;
        }

    }
}
