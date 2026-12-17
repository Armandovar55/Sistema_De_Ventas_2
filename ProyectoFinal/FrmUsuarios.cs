using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class FrmUsuarios : Form
    {

        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();

        public FrmUsuarios()
        {
            InitializeComponent();
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            InicializarFormulario();

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void InicializarFormulario()
        {
            CargarRoles();
            CargarUsuarios();
            LimpiarCampos();
        }




        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            InicializarFormulario();

        }

        private void CargarRoles()
        {
            DataTable dt = usuarioDAO.ListarRolesActivos();
            cboRol.DataSource = null;
            cboRol.DisplayMember = "NombreRol";
            cboRol.ValueMember = "IdRol";
            cboRol.DataSource = dt;
            if (dt.Rows.Count > 0) cboRol.SelectedIndex = 0;
        }

        private void CargarUsuarios()
        {
            /*
            dgvUsuarios.AutoGenerateColumns = true;
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = usuarioDAO.ListarUsuarios();
            */

            /*
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;

            try
            {
                var lista = usuarioDAO.ListarUsuarios();
                //MessageBox.Show($"Usuarios devueltos por DAO: {lista.Count}");

                dgvUsuarios.AutoGenerateColumns = true;
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
            */

            /*
            if (dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.Index < 0) return;
            var fila = dgvUsuarios.CurrentRow;

            if (fila.DataBoundItem is UsuarioDTO u)
            {
                txtIdUsuario.Text = u.IdUsuario.ToString();
                txtNombre.Text = u.Nombre;
                txtApellido.Text = u.Apellido;
                txtUsuario.Text = u.UsuarioLogin;
                txtCorreo.Text = u.Correo;
                chkEstado.Checked = u.Estado;
                txtContrasena.Clear();

                if (u.IdRol > 0 && cboRol.DataSource != null)
                {
                    cboRol.SelectedValue = u.IdRol;
                }
            }
            else
            {
                txtIdUsuario.Text = fila.Cells["IdUsuario"]?.Value?.ToString() ?? string.Empty;
                txtNombre.Text = fila.Cells["Nombre"]?.Value?.ToString() ?? string.Empty;
                txtApellido.Text = fila.Cells["Apellido"]?.Value?.ToString() ?? string.Empty;
                txtUsuario.Text = fila.Cells["UsuarioLogin"]?.Value?.ToString() ?? string.Empty;
                txtCorreo.Text = fila.Cells["Correo"]?.Value?.ToString() ?? string.Empty;
            }*/

            try
            {
                var lista = usuarioDAO.ListarUsuarios();
                dgvUsuarios.DataSource = null;
                dgvUsuarios.AutoGenerateColumns = true;
                dgvUsuarios.DataSource = lista;
                dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvUsuarios.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
        }



        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Complete Nombre, Apellido, Usuario y Contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new UsuarioDTO
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                UsuarioLogin = txtUsuario.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Contrasena = txtContrasena.Text,
                Estado = chkEstado.Checked,
                IdRol = cboRol.SelectedValue != null ? Convert.ToInt32(cboRol.SelectedValue) : 0
            };

            if (usuarioDAO.RegistrarUsuario(nuevo, out string error))
            {
                MessageBox.Show("Usuario registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("No se pudo registrar: " + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        //--- Cargar FilsaSeleccionadas
        private void CargarFilaSeleccionada()
        {



            /*
            if (dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.Index < 0) return;

            var fila = dgvUsuarios.CurrentRow;

            if (fila.DataBoundItem is UsuarioDTO u)
            {
                txtIdUsuario.Text = u.IdUsuario.ToString();
                txtNombre.Text = u.Nombre;
                txtApellido.Text = u.Apellido;
                txtUsuario.Text = u.UsuarioLogin;
                txtCorreo.Text = u.Correo;
                chkEstado.Checked = u.Estado;
                txtContrasena.Clear();

                if (u.IdRol > 0 && cboRol.DataSource != null)
                {
                    cboRol.SelectedValue = u.IdRol;
                }
            }
           /*else
            {
                txtIdUsuario.Text = fila.Cells["IdUsuario"]?.Value?.ToString() ?? string.Empty;
                txtNombre.Text = fila.Cells["Nombre"]?.Value?.ToString() ?? string.Empty;
                txtApellido.Text = fila.Cells["Apellido"]?.Value?.ToString() ?? string.Empty;
                txtUsuario.Text = fila.Cells["UsuarioLogin"]?.Value?.ToString() ?? string.Empty;
                txtCorreo.Text = fila.Cells["Correo"]?.Value?.ToString() ?? string.Empty;
            }*/

            if (dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.Index < 0) return;

            if (dgvUsuarios.CurrentRow.DataBoundItem is UsuarioDTO u)
            {
                txtIdUsuario.Text = u.IdUsuario.ToString();
                txtNombre.Text = u.Nombre ?? string.Empty;
                txtApellido.Text = u.Apellido ?? string.Empty;
                txtUsuario.Text = u.UsuarioLogin ?? string.Empty;
                txtCorreo.Text = u.Correo ?? string.Empty;
                chkEstado.Checked = u.Estado;
                txtContrasena.Clear();

                if (cboRol.DataSource is DataTable dt && dt.Rows.Count > 0)
                {
                    bool existeRol = dt.AsEnumerable().Any(r => Convert.ToInt32(r["IdRol"]) == u.IdRol);
                    if (existeRol)
                        cboRol.SelectedValue = u.IdRol;
                    else
                        cboRol.SelectedIndex = 0;
                }
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarFilaSeleccionada();
            /*
            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is UsuarioDTO u)
            {
                txtIdUsuario.Text = u.IdUsuario.ToString();
                txtNombre.Text = u.Nombre;
                txtApellido.Text = u.Apellido;
                txtUsuario.Text = u.UsuarioLogin;
                txtCorreo.Text = u.Correo;
                chkEstado.Checked = u.Estado;
                if (u.IdRol > 0) cboRol.SelectedValue = u.IdRol;
            }*/
        }

        private void LimpiarCampos()
        {
            txtIdUsuario.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtUsuario.Clear();
            txtCorreo.Clear();
            txtContrasena.Clear();
            chkEstado.Checked = true;
            if (cboRol.Items.Count > 0) cboRol.SelectedIndex = 0;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmUsuarios_Load_1(object sender, EventArgs e)
        {

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {

            bool esEdicion = int.TryParse(txtIdUsuario.Text.Trim(), out int idUsuario) && idUsuario > 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                (!esEdicion && string.IsNullOrWhiteSpace(txtContrasena.Text)))
            {
                MessageBox.Show("Complete Nombre, Apellido, Usuario y Contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new UsuarioDTO
            {
                IdUsuario = esEdicion ? idUsuario : 0,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                UsuarioLogin = txtUsuario.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Contrasena = txtContrasena.Text,
                Estado = chkEstado.Checked,
                IdRol = cboRol.SelectedValue != null ? Convert.ToInt32(cboRol.SelectedValue) : 0
            };

            bool ok;
            string error;

            if (esEdicion)
                ok = usuarioDAO.ActualizarUsuario(dto, out error);
            else
                ok = usuarioDAO.RegistrarUsuario(dto, out error);

            if (ok)
            {
                MessageBox.Show(esEdicion ? "Usuario actualizado correctamente." : "Usuario registrado correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("No se pudo guardar: " + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // Funcion para Crear Archivo Json
        private void ExportarEmpleadosJson()
        {
            try
            {
                var empleados = usuarioDAO.ListarUsuariosEmpleados();

                if (empleados == null || empleados.Count == 0)
                {
                    MessageBox.Show("No hay usuarios con rol Empleado para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Title = "Guardar archivo JSON de empleados";
                    dialog.Filter = "Archivos JSON (*.json)|*.json";
                    dialog.FileName = $"usuarios_empleados_{DateTime.Now:yyyyMMdd}.json";

                    if (dialog.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    var opciones = new JsonSerializerOptions
                    {
                        WriteIndented = true
                    };

                    string json = JsonSerializer.Serialize(empleados, opciones);
                    File.WriteAllText(dialog.FileName, json);

                    MessageBox.Show(
                        $"Archivo JSON generado correctamente ({empleados.Count} empleado(s)).",
                        "Exportación exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el JSON: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarJson_Click(object sender, EventArgs e)
        {


            ExportarEmpleadosJson();

        }

     
    }
}
