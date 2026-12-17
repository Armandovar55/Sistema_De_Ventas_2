using Microsoft.Data.SqlClient;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProyectoFinal.DAO
{
    internal class VentaDAO
    {

        private readonly string cadenaConexion = "Server=localhost\\SQLEXPRESS; Database=DB_SistemaVentas; Trusted_Connection=True; TrustServerCertificate=True;";

        public string GenerarNumeroVenta()
        {
            return $"VTA-{DateTime.Now:yyyyMMdd-HHmmss}";
        }

        public bool RegistrarVenta(VentaDTO venta, out int idVentaGenerada, out string mensajeError)
        {
            idVentaGenerada = 0;
            mensajeError = string.Empty;

            if (venta.Detalles == null || venta.Detalles.Count == 0)
            {
                mensajeError = "Debe agregar al menos un producto a la venta.";
                return false;
            }

            using (var conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Verificar stock disponible para cada producto antes de descontar
                        foreach (var item in venta.Detalles)
                        {
                            string sqlStock = "SELECT Stock, NombreProducto FROM dbo.Productos WHERE IdProducto = @IdProducto;";
                            using (var cmdStock = new SqlCommand(sqlStock, conn, tx))
                            {
                                cmdStock.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                                using (var dr = cmdStock.ExecuteReader())
                                {
                                    if (!dr.Read())
                                    {
                                        throw new Exception($"No se encontró el producto con ID {item.IdProducto}.");
                                    }

                                    int stockActual = Convert.ToInt32(dr["Stock"]);
                                    string nombreProd = dr["NombreProducto"].ToString();

                                    if (stockActual < item.Cantidad)
                                    {
                                        throw new Exception($"Stock insuficiente para '{nombreProd}'. Disponible: {stockActual}, solicitado: {item.Cantidad}.");
                                    }
                                }
                            }
                        }

                        // Insertar cabecera en dbo.Ventas
                        string sqlVenta = @"
                            INSERT INTO dbo.Ventas
                                (NumeroVenta, FechaVenta, IdCliente, IdUsuario, Subtotal, Descuento, Impuesto, Total)
                            VALUES
                                (@NumeroVenta, @FechaVenta, @IdCliente, @IdUsuario, @Subtotal, @Descuento, @Impuesto, @Total);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (var cmdVenta = new SqlCommand(sqlVenta, conn, tx))
                        {
                            cmdVenta.Parameters.Add("@NumeroVenta", SqlDbType.NVarChar, 300).Value = venta.NumeroVenta;
                            cmdVenta.Parameters.Add("@FechaVenta", SqlDbType.DateTime).Value = venta.FechaVenta;
                            cmdVenta.Parameters.Add("@IdCliente", SqlDbType.Int).Value = venta.IdCliente;
                            cmdVenta.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = venta.IdUsuario;
                            cmdVenta.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = venta.Subtotal;
                            cmdVenta.Parameters.Add("@Descuento", SqlDbType.Decimal).Value = venta.Descuento;
                            cmdVenta.Parameters.Add("@Impuesto", SqlDbType.Decimal).Value = venta.Impuesto;
                            cmdVenta.Parameters.Add("@Total", SqlDbType.Decimal).Value = venta.Total;

                            idVentaGenerada = Convert.ToInt32(cmdVenta.ExecuteScalar());
                            venta.IdVenta = idVentaGenerada;
                        }

                        // Insertar detalle, restar stock y registrar en MovimientosInventario
                        string sqlDetalle = @"
                            INSERT INTO dbo.DetalleVentas
                                (IdVenta, IdProducto, Cantidad, PrecioUnitario, Subtotal)
                            VALUES
                                (@IdVenta, @IdProducto, @Cantidad, @PrecioUnitario, @Subtotal);";

                        string sqlRestarStock = @"
                            UPDATE dbo.Productos
                            SET Stock = Stock - @Cantidad
                            WHERE IdProducto = @IdProducto;";

                        string sqlMovimiento = @"
                            INSERT INTO dbo.MovimientosInventario
                                (IdProducto, TipoMovimiento, Cantidad, FechaMovimiento, Referencia, Observacion, IdUsuario)
                            VALUES
                                (@IdProducto, @TipoMovimiento, @Cantidad, @FechaMovimiento, @Referencia, @Observacion, @IdUsuario);";

                        foreach (var item in venta.Detalles)
                        {
                            using (var cmdDet = new SqlCommand(sqlDetalle, conn, tx))
                            {
                                cmdDet.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVentaGenerada;
                                cmdDet.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                                cmdDet.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                                cmdDet.Parameters.Add("@PrecioUnitario", SqlDbType.Decimal).Value = item.PrecioUnitario;
                                cmdDet.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = item.Subtotal;
                                cmdDet.ExecuteNonQuery();
                            }

                            using (var cmdUpd = new SqlCommand(sqlRestarStock, conn, tx))
                            {
                                cmdUpd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                                cmdUpd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                                cmdUpd.ExecuteNonQuery();
                            }

                            using (var cmdMov = new SqlCommand(sqlMovimiento, conn, tx))
                            {
                                cmdMov.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                                cmdMov.Parameters.Add("@TipoMovimiento", SqlDbType.NVarChar, 50).Value = "Salida - Venta";
                                cmdMov.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                                cmdMov.Parameters.Add("@FechaMovimiento", SqlDbType.DateTime).Value = venta.FechaVenta;
                                cmdMov.Parameters.Add("@Referencia", SqlDbType.NVarChar, 100).Value = venta.NumeroVenta;
                                cmdMov.Parameters.Add("@Observacion", SqlDbType.NVarChar, 250).Value = $"Pago: {venta.MetodoPago}";
                                cmdMov.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = venta.IdUsuario;
                                cmdMov.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        mensajeError = ex.Message;
                        return false;
                    }
                }
            }
        }

        public List<VentaDTO> ListarHistorialVentas()
        {
            var lista = new List<VentaDTO>();

            string query = @"
                SELECT
                    v.IdVenta,
                    v.NumeroVenta,
                    v.FechaVenta,
                    v.IdCliente,
                    c.Nombre AS NombreCliente,
                    v.IdUsuario,
                    u.NombreUsuario AS NombreUsuario,
                    v.Subtotal,
                    v.Descuento,
                    v.Impuesto,
                    v.Total
                FROM dbo.Ventas v
                INNER JOIN dbo.Clientes c ON v.IdCliente = c.IdCliente
                INNER JOIN dbo.Usuarios u ON v.IdUsuario = u.IdUsuario
                ORDER BY v.FechaVenta DESC, v.IdVenta DESC;";

            using (var conn = new SqlConnection(cadenaConexion))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new VentaDTO
                        {
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            NumeroVenta = dr["NumeroVenta"].ToString(),
                            FechaVenta = Convert.ToDateTime(dr["FechaVenta"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            NombreCliente = dr["NombreCliente"].ToString(),
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NombreUsuario = dr["NombreUsuario"].ToString(),
                            Subtotal = Convert.ToDecimal(dr["Subtotal"]),
                            Descuento = Convert.ToDecimal(dr["Descuento"]),
                            Impuesto = Convert.ToDecimal(dr["Impuesto"]),
                            Total = Convert.ToDecimal(dr["Total"])
                        });
                    }
                }
            }

            return lista;

        }


    }
}
