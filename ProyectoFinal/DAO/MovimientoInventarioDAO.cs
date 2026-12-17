using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProyectoFinal.DAO
{
    internal class MovimientoInventarioDAO
    {

        private readonly string cadenaConexion = "Server=localhost\\SQLEXPRESS; Database=DB_SistemaVentas; Trusted_Connection=True; TrustServerCertificate=True;";

        public List<MovimientoInventarioDTO> ListarMovimientos(int? idProducto = null, string tipoMovimiento = null)
        {
            List<MovimientoInventarioDTO> lista = new List<MovimientoInventarioDTO>();

            string query = @"
        SELECT 
            m.IdMovimiento,
            m.IdProducto,
            p.NombreProducto AS Producto,
            m.TipoMovimiento,
            m.Cantidad,
            m.FechaMovimiento,
            m.Referencia,
            m.Observacion,
            m.IdUsuario
        FROM dbo.MovimientosInventario m
        INNER JOIN dbo.Productos p ON m.IdProducto = p.IdProducto
        WHERE (@IdProducto IS NULL OR m.IdProducto = @IdProducto)
          AND (@TipoMovimiento IS NULL OR @TipoMovimiento = '' OR m.TipoMovimiento = @TipoMovimiento)
        ORDER BY m.FechaMovimiento DESC, m.IdMovimiento DESC;";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = (object)idProducto ?? DBNull.Value;
                cmd.Parameters.Add("@TipoMovimiento", SqlDbType.NVarChar, 50).Value = (object)tipoMovimiento ?? DBNull.Value;

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new MovimientoInventarioDTO
                        {
                            IdMovimiento = Convert.ToInt32(dr["IdMovimiento"]),
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            Producto = dr["Producto"].ToString(),
                            TipoMovimiento = dr["TipoMovimiento"].ToString(),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),
                            FechaMovimiento = Convert.ToDateTime(dr["FechaMovimiento"]),
                            Referencia = dr["Referencia"] == DBNull.Value ? string.Empty : dr["Referencia"].ToString(),
                            Observacion = dr["Observacion"] == DBNull.Value ? string.Empty : dr["Observacion"].ToString(),
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"])
                        });
                    }
                }
            }

            return lista;
        }


        public DataTable ListarProductosFiltro()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("IdProducto", typeof(int));
            dt.Columns.Add("NombreProducto", typeof(string));

            dt.Rows.Add(0, "Todos los productos");

            string query = "SELECT IdProducto, NombreProducto FROM dbo.Productos ORDER BY NombreProducto;";

            using (var conn = new SqlConnection(cadenaConexion))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        dt.Rows.Add(
                            Convert.ToInt32(dr["IdProducto"]),
                            dr["NombreProducto"].ToString()
                        );
                    }
                }
            }

            return dt;
        }

    }
}
