using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq.Expressions;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;

namespace ProyectoFinal.DAO
{


    // Clase de acceso a datos (DAO) para gestionar compras en SQL Server mediante 
    internal class CompraDAO
    {

        private readonly string cadenaConexion = "Server=localhost\\SQLEXPRESS; Database=DB_SistemaVentas; Trusted_Connection=True; TrustServerCertificate=True;";

        // Consulta todas las compras regidtradas para mostrarlas en el DataGridView
        public List<CompraDTO> ListarCompras()
        {

            List<CompraDTO> lista = new List<CompraDTO>();

            /*
            string query = @"
                SELECT 
                    c.IdCompra,
                    c.NumeroCompra,
                    c.FechaCompra,
                    c.IdProveedor,
                    p.NombreEmpresa AS NombreProveedor,
                    c.IdUsuario,
                    (u.NombreUsuario + ' ' + u.Apellido) AS NombreUsuario,
                    c.Subtotal,
                    c.Impuesto,
                    c.Total
                FROM Compras c
                INNER JOIN Proveedores p ON c.IdProveedor = p.IdProveedor
                INNER JOIN Usuarios u ON c.IdUsuario = u.IdUsuario
                ORDER BY c.IdCompra DESC;";
                */

            string query = @"
    SELECT 
        c.IdCompra,
        c.NumeroCompra,
        c.FechaCompra,
        c.IdProveedor,
        p.NombreEmpresa AS NombreProveedor,
        c.IdUsuario,
        (u.NombreUsuario + ' ' + u.Apellido) AS NombreUsuario,
        c.Subtotal,
        c.Impuesto,
        c.Total,
        dc.IdProducto,
        pr.NombreProducto,
        dc.Cantidad,
        dc.PrecioCompra
    FROM dbo.Compras c
    LEFT JOIN dbo.Proveedores p ON c.IdProveedor = p.IdProveedor
    LEFT JOIN dbo.Usuarios u ON c.IdUsuario = u.IdUsuario
    LEFT JOIN dbo.DetalleCompras dc ON c.IdCompra = dc.IdCompra
    LEFT JOIN dbo.Productos pr ON dc.IdProducto = pr.IdProducto
    ORDER BY c.IdCompra DESC, dc.IdDetalleCompra ASC;";




            try
            {

                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                using (SqlCommand comando = new SqlCommand(query, conexion))

                {

                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {


                        while (reader.Read())
                        {

                            CompraDTO compra = new CompraDTO
                            {

                                IdCompra = Convert.ToInt32(reader["IdCompra"]),
                                NumeroCompra = reader["NumeroCompra"].ToString(),
                                FechaCompra = Convert.ToDateTime(reader["FechaCompra"]),
                                IdProveedor = Convert.ToInt32(reader["IdProveedor"]),
                                NombreProveedor = reader["NombreProveedor"].ToString(),
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                NombreUsuario = reader["NombreUsuario"].ToString(),
                                Subtotal = Convert.ToDecimal(reader["Subtotal"]),
                                Impuesto = Convert.ToDecimal(reader["Impuesto"]),
                                Total = Convert.ToDecimal(reader["Total"]),
                                IdProducto = reader["IdProducto"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["IdProducto"]),
                                NombreProducto = reader["NombreProducto"] == DBNull.Value ? string.Empty : reader["NombreProducto"].ToString(),
                                Cantidad = reader["Cantidad"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Cantidad"]),
                                PrecioCompra = reader["PrecioCompra"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["PrecioCompra"])
                            };

                            lista.Add(compra);

                        }
                    }

                }
            }
            catch (Exception ex)
            {

                throw new Exception("Error al consultar las compras en la base de datos" + ex.Message, ex);
            }

            return lista;
        }

        //  Registrar una compra, su detalle, mactualiza el stock del producto y guarda el movimiento de inventario
        // dentro de una misma transacción SQL
        public int RegistrarCompraCompleta(CompraDTO compra, DetalleCompraDTO detalle)
        {

            string sqlInsertCompra = @"
                INSERT INTO Compras (NumeroCompra, FechaCompra, IdProveedor, IdUsuario, Subtotal, Impuesto, Total)
                VALUES (@NumeroCompra, @FechaCompra, @IdProveedor, @IdUsuario, @Subtotal, @Impuesto, @Total);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            string sqlInsertDetalle = @"
                INSERT INTO DetalleCompras (IdCompra, IdProducto, Cantidad, PrecioCompra, Subtotal)
                VALUES (@IdCompra, @IdProducto, @Cantidad, @PrecioCompra, @Subtotal);";

            string sqlActualizarStock = @"
                UPDATE Productos
                SET StockActual = StockActual + @Cantidad
                WHERE IdProducto = @IdProducto;";

            string sqlInsertMovimiento = @"
                INSERT INTO MovimientosInventario 
                    (IdProducto, TipoMovimiento, Cantidad, FechaMovimiento, Referencia, Observacion, IdUsuario)
                VALUES 
                    (@IdProducto, 'ENTRADA', @Cantidad, @FechaMovimiento, @Referencia, @Observacion, @IdUsuario);";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {

                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {

                    int idCompraGenerado;

                    // Insertar cabecera de compra
                    using (SqlCommand cmdCompra = new SqlCommand(sqlInsertCompra, conexion, transaccion))
                    {


                        cmdCompra.Parameters.Add("@NumeroCompra", SqlDbType.NVarChar, 300).Value = compra.NumeroCompra;
                        cmdCompra.Parameters.Add("@FechaCompra", SqlDbType.DateTime).Value = compra.FechaCompra;
                        cmdCompra.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = compra.IdProveedor;
                        cmdCompra.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = compra.IdUsuario;
                        cmdCompra.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = compra.Subtotal;
                        cmdCompra.Parameters.Add("@Impuesto", SqlDbType.Decimal).Value = compra.Impuesto;
                        cmdCompra.Parameters.Add("@Total", SqlDbType.Decimal).Value = compra.Total;

                        idCompraGenerado = Convert.ToInt32(cmdCompra.ExecuteScalar());
                    }

                    // Insertar detalle de compra (si se indicó producto y cantidad mayor a 0)
                    if (detalle != null && detalle.IdProducto > 0 && detalle.Cantidad > 0)
                    {

                        using (SqlCommand cmdDetalle = new SqlCommand(sqlInsertDetalle, conexion, transaccion))
                        {


                            cmdDetalle.Parameters.Add("@IdCompra", SqlDbType.Int).Value = idCompraGenerado;
                            cmdDetalle.Parameters.Add("@IdProducto", SqlDbType.Int).Value = detalle.IdProducto;
                            cmdDetalle.Parameters.Add("@Cantidad", SqlDbType.Int).Value = detalle.Cantidad;
                            cmdDetalle.Parameters.Add("@PrecioCompra", SqlDbType.Decimal).Value = detalle.PrecioCompra;
                            cmdDetalle.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = detalle.Subtotal;
                            cmdDetalle.ExecuteNonQuery();
                        }

                        // Actualizar inventario (sumar cantidad comprada al StockActual)
                        using (SqlCommand cmdStock = new SqlCommand(sqlActualizarStock, conexion, transaccion))
                        {
                            cmdStock.Parameters.Add("@Cantidad", SqlDbType.Int).Value = detalle.Cantidad;
                            cmdStock.Parameters.Add("@IdProducto", SqlDbType.Int).Value = detalle.IdProducto;
                            cmdStock.ExecuteNonQuery();
                        }

                        // Registrar movimiento de inventario tipo ENTRADA
                        using (SqlCommand cmdMov = new SqlCommand(sqlInsertMovimiento, conexion, transaccion))
                        {

                            cmdMov.Parameters.Add("@IdProducto", SqlDbType.Int).Value = detalle.IdProducto;
                            cmdMov.Parameters.Add("@Cantidad", SqlDbType.Int).Value = detalle.Cantidad;
                            cmdMov.Parameters.Add("@FechaMovimiento", SqlDbType.DateTime).Value = compra.FechaCompra;
                            cmdMov.Parameters.Add("@Referencia", SqlDbType.NVarChar, 100).Value = compra.NumeroCompra;
                            cmdMov.Parameters.Add("@Observacion", SqlDbType.NVarChar, 250).Value = "Entrada por registro de compra";
                            cmdMov.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = compra.IdUsuario;
                            cmdMov.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                    return idCompraGenerado;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("No se pudo registrar la compra la compra, se revirtieron los cambios: " + ex.Message, ex);
                }

            }

        }

        // Modificar los datos de una compra existente según su IdCompra

        public bool ActualizarCompra(CompraDTO compra)
        {

            string queryCompra = @"
        UPDATE dbo.Compras
        SET 
            NumeroCompra = @NumeroCompra,
            FechaCompra = @FechaCompra,
            IdProveedor = @IdProveedor,
            IdUsuario = @IdUsuario,
            Subtotal = @Subtotal,
            Impuesto = @Impuesto,
            Total = @Total
        WHERE IdCompra = @IdCompra;";

            string queryDetalle = @"
        UPDATE dbo.DetalleCompras
        SET 
            IdProducto = @IdProducto,
            Cantidad = @Cantidad,
            PrecioCompra = @PrecioCompra,
            Subtotal = @SubtotalDetalle
        WHERE IdCompra = @IdCompra;";

            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    using (SqlCommand cmdCompra = new SqlCommand(queryCompra, conexion))
                    {
                        cmdCompra.Parameters.Add("@IdCompra", SqlDbType.Int).Value = compra.IdCompra;
                        cmdCompra.Parameters.Add("@NumeroCompra", SqlDbType.NVarChar, 300).Value = compra.NumeroCompra;
                        cmdCompra.Parameters.Add("@FechaCompra", SqlDbType.DateTime).Value = compra.FechaCompra;
                        cmdCompra.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = compra.IdProveedor;
                        cmdCompra.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = compra.IdUsuario;
                        cmdCompra.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = compra.Subtotal;
                        cmdCompra.Parameters.Add("@Impuesto", SqlDbType.Decimal).Value = compra.Impuesto;
                        cmdCompra.Parameters.Add("@Total", SqlDbType.Decimal).Value = compra.Total;

                        cmdCompra.ExecuteNonQuery();
                    }

                    if (compra.IdProducto.HasValue && compra.Cantidad.HasValue)
                    {
                        int cantidad = compra.Cantidad.Value;
                        decimal precio = compra.PrecioCompra ?? (cantidad > 0 ? compra.Subtotal / cantidad : 0m);
                        decimal subtotalDetalle = precio * cantidad;

                        using (SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conexion))
                        {
                            cmdDetalle.Parameters.Add("@IdCompra", SqlDbType.Int).Value = compra.IdCompra;
                            cmdDetalle.Parameters.Add("@IdProducto", SqlDbType.Int).Value = compra.IdProducto.Value;
                            cmdDetalle.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantidad;
                            cmdDetalle.Parameters.Add("@PrecioCompra", SqlDbType.Decimal).Value = precio;
                            cmdDetalle.Parameters.Add("@SubtotalDetalle", SqlDbType.Decimal).Value = subtotalDetalle;

                            cmdDetalle.ExecuteNonQuery();
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar la compra: " + ex.Message, ex);
            }



        }

    }
}
