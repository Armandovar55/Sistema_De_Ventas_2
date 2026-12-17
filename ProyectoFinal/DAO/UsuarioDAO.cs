using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using ProyectoFinal.DTO;


namespace ProyectoFinal.DAO
{
    internal class UsuarioDAO
    {

        private readonly string cadenaConexion = "Server=localhost\\SQLEXPRESS; Database=DB_SistemaVentas; Trusted_Connection=True; TrustServerCertificate=True;";
        /*private readonly string cadenaConexion = "Server=localhost\\SQLEXPRESS; Database=DB_SistemaVentas; Trusted_Connection=True; TrustServerCertificate=True;";*/


        public DataTable ListarRolesActivos()
        {
            DataTable dt = new DataTable();
            string query = "SELECT IdRol, NombreRol FROM dbo.Roles WHERE Estado = 1 ORDER BY NombreRol;";

            using (var conn = new SqlConnection(cadenaConexion))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    dt.Load(dr);
                }
            }
            return dt;
        }


        public UsuarioDTO ValidarLogin(string usuarioLogin, string contrasena)
        {
            string query = @"
                SELECT TOP 1
                    u.IdUsuario,
                    u.NombreUsuario,
                    u.Apellido,
                    u.Usuario,
                    u.Correo,
                    u.Estado,
                    u.FechaCreacion,
                    ur.IdRol,
                    r.NombreRol
                FROM dbo.Usuarios u
                LEFT JOIN dbo.UsuarioRol ur ON u.IdUsuario = ur.IdUsuario
                LEFT JOIN dbo.Roles r ON ur.IdRol = r.IdRol
                WHERE u.Usuario = @Usuario
                  AND u.Contrasena = @Contrasena
                  AND u.Estado = 1;";

            using (var conn = new SqlConnection(cadenaConexion))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuarioLogin.Trim();
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 100).Value = contrasena;

                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;

                    return new UsuarioDTO
                    {
                        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                        Nombre = dr["NombreUsuario"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        UsuarioLogin = dr["Usuario"].ToString(),
                        Correo = dr["Correo"] == DBNull.Value ? string.Empty : dr["Correo"].ToString(),
                        Estado = Convert.ToBoolean(dr["Estado"]),
                        FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"]),
                        IdRol = dr["IdRol"] == DBNull.Value ? 0 : Convert.ToInt32(dr["IdRol"]),
                        NombreRol = dr["NombreRol"] == DBNull.Value ? "Sin rol" : dr["NombreRol"].ToString()
                    };
                }
            }
        }

        public bool RegistrarUsuario(UsuarioDTO usuario, out string mensajeError)
        {
            mensajeError = string.Empty;

            using (var conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Validar que no exista el mismo nombre de usuario (UNIQUE)
                        string sqlExiste = "SELECT COUNT(1) FROM dbo.Usuarios WHERE Usuario = @Usuario;";
                        using (var cmdExiste = new SqlCommand(sqlExiste, conn, tx))
                        {
                            cmdExiste.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuario.UsuarioLogin.Trim();
                            int existe = Convert.ToInt32(cmdExiste.ExecuteScalar());
                            if (existe > 0)
                            {
                                mensajeError = "Ese nombre de usuario ya existe. Elige otro.";
                                tx.Rollback();
                                return false;
                            }
                        }

                        string sqlInsertUsuario = @"
                            INSERT INTO dbo.Usuarios
                                (NombreUsuario, Apellido, Usuario, Correo, Contrasena, Estado, FechaCreacion)
                            VALUES
                                (@NombreUsuario, @Apellido, @Usuario, @Correo, @Contrasena, @Estado, GETDATE());
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int idNuevoUsuario;
                        using (var cmdInsert = new SqlCommand(sqlInsertUsuario, conn, tx))
                        {
                            cmdInsert.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 100).Value = usuario.Nombre.Trim();
                            cmdInsert.Parameters.Add("@Apellido", SqlDbType.NVarChar, 100).Value = usuario.Apellido.Trim();
                            cmdInsert.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuario.UsuarioLogin.Trim();
                            cmdInsert.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value =
                                string.IsNullOrWhiteSpace(usuario.Correo) ? (object)DBNull.Value : usuario.Correo.Trim();
                            cmdInsert.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 100).Value = usuario.Contrasena;
                            cmdInsert.Parameters.Add("@Estado", SqlDbType.Bit).Value = usuario.Estado;

                            idNuevoUsuario = Convert.ToInt32(cmdInsert.ExecuteScalar());
                        }

                        if (usuario.IdRol > 0)
                        {
                            string sqlRol = @"
                                INSERT INTO dbo.UsuarioRol (IdUsuario, IdRol)
                                VALUES (@IdUsuario, @IdRol);";

                            using (var cmdRol = new SqlCommand(sqlRol, conn, tx))
                            {
                                cmdRol.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idNuevoUsuario;
                                cmdRol.Parameters.Add("@IdRol", SqlDbType.Int).Value = usuario.IdRol;
                                cmdRol.ExecuteNonQuery();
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

        public List<UsuarioDTO> ListarUsuarios()
        {
            var lista = new List<UsuarioDTO>();

            string query = @"
                SELECT
                    u.IdUsuario,
                    u.NombreUsuario,
                    u.Apellido,
                    u.Usuario,
                    u.Correo,
                    u.Estado,
                    u.FechaCreacion,
                    ur.IdRol,
                    r.NombreRol
                FROM dbo.Usuarios u
                LEFT JOIN dbo.UsuarioRol ur ON u.IdUsuario = ur.IdUsuario
                LEFT JOIN dbo.Roles r ON ur.IdRol = r.IdRol
                ORDER BY u.IdUsuario DESC;";

            using (var conn = new SqlConnection(cadenaConexion))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new UsuarioDTO
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            Nombre = dr["NombreUsuario"].ToString(),
                            Apellido = dr["Apellido"].ToString(),
                            UsuarioLogin = dr["Usuario"].ToString(),
                            Correo = dr["Correo"] == DBNull.Value ? string.Empty : dr["Correo"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"]),
                            IdRol = dr["IdRol"] == DBNull.Value ? 0 : Convert.ToInt32(dr["IdRol"]),
                            NombreRol = dr["NombreRol"] == DBNull.Value ? "Sin rol" : dr["NombreRol"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        // Funcion de Actualziar DAO
        public bool ActualizarUsuario(UsuarioDTO usuario, out string mensajeError)
        {
            mensajeError = string.Empty;

            using (var conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlUpdate = @"
                    UPDATE dbo.Usuarios
                    SET NombreUsuario = @NombreUsuario,
                        Apellido = @Apellido,
                        Usuario = @Usuario,
                        Correo = @Correo,
                        Estado = @Estado
                    WHERE IdUsuario = @IdUsuario;";

                        using (var cmdUpd = new SqlCommand(sqlUpdate, conn, tx))
                        {
                            cmdUpd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = usuario.IdUsuario;
                            cmdUpd.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 100).Value = usuario.Nombre.Trim();
                            cmdUpd.Parameters.Add("@Apellido", SqlDbType.NVarChar, 100).Value = usuario.Apellido.Trim();
                            cmdUpd.Parameters.Add("@Usuario", SqlDbType.NVarChar, 50).Value = usuario.UsuarioLogin.Trim();
                            cmdUpd.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value =
                                string.IsNullOrWhiteSpace(usuario.Correo) ? (object)DBNull.Value : usuario.Correo.Trim();
                            cmdUpd.Parameters.Add("@Estado", SqlDbType.Bit).Value = usuario.Estado;
                            cmdUpd.ExecuteNonQuery();
                        }

                        // Actualizar contraseña solo si el usuario escribió una nueva
                        if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                        {
                            string sqlPass = "UPDATE dbo.Usuarios SET Contrasena = @Contrasena WHERE IdUsuario = @IdUsuario;";
                            using (var cmdPass = new SqlCommand(sqlPass, conn, tx))
                            {
                                cmdPass.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = usuario.IdUsuario;
                                cmdPass.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 100).Value = usuario.Contrasena;
                                cmdPass.ExecuteNonQuery();
                            }
                        }

                        // Sincronizar rol en UsuarioRol
                        if (usuario.IdRol > 0)
                        {
                            string sqlDelRol = "DELETE FROM dbo.UsuarioRol WHERE IdUsuario = @IdUsuario;";
                            using (var cmdDel = new SqlCommand(sqlDelRol, conn, tx))
                            {
                                cmdDel.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = usuario.IdUsuario;
                                cmdDel.ExecuteNonQuery();
                            }

                            string sqlInsRol = "INSERT INTO dbo.UsuarioRol (IdUsuario, IdRol) VALUES (@IdUsuario, @IdRol);";
                            using (var cmdInsRol = new SqlCommand(sqlInsRol, conn, tx))
                            {
                                cmdInsRol.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = usuario.IdUsuario;
                                cmdInsRol.Parameters.Add("@IdRol", SqlDbType.Int).Value = usuario.IdRol;
                                cmdInsRol.ExecuteNonQuery();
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

        // Funcion apra Generar Archivo Json
        public List<UsuarioDTO> ListarUsuariosEmpleados()
        {
            var rolesIncluidos = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Administrador",
        "Cajero",
        "Bodega"
    };

            return ListarUsuarios()
                .Where(u => !string.IsNullOrWhiteSpace(u.NombreRol) && rolesIncluidos.Contains(u.NombreRol.Trim()))
                .GroupBy(u => u.IdUsuario)
                .Select(g =>
                {
                    var u = g.First();
                    return new UsuarioDTO
                    {
                        IdUsuario = u.IdUsuario,
                        Nombre = u.Nombre,
                        Apellido = u.Apellido,
                        UsuarioLogin = u.UsuarioLogin,
                        Correo = u.Correo,
                        Estado = u.Estado,
                        FechaCreacion = u.FechaCreacion,
                        IdRol = u.IdRol,
                        NombreRol = u.NombreRol,
                        Contrasena = string.Empty // Nunca exportar contraseñas
                    };
                })
                .ToList();
        }

    }
}
