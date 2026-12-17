using ProyectoFinal.DTO;
using ProyectoFinal.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class Proveedores : Form
    {

        ProveedorService proveedorService = new ProveedorService();

        int idProveedor = 0;


        public Proveedores()
        {
            InitializeComponent();
            this.Load += Proveedores_Load;

            btnRegistrar.Click += btnRegistrar_Click;
            btnModificar.Click += btnModificar_Click;
            btnDesactivar.Click += btnDesactivar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnConsultar.Click += btnConsultar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnRegresar.Click += btnRegresar_Click;

            dgvProveedores.CellClick += dgvProveedores_CellClick;
        }


        //CARGAR FORMULARIO
        private void Proveedores_Load(object sender, EventArgs e)
        {


            dgvProveedores.Columns.Clear();

            dgvProveedores.Columns.Add("IdProveedor", "ID");
            dgvProveedores.Columns.Add("NombreEmpresa", "Empresa");
            dgvProveedores.Columns.Add("NombreContacto", "Contacto");
            dgvProveedores.Columns.Add("Telefono", "Telefono");
            dgvProveedores.Columns.Add("Correo", "Correo");
            dgvProveedores.Columns.Add("Direccion", "Direccion");
            dgvProveedores.Columns.Add("Estado", "Estado");

            chkEstado.Checked = true;

            cargarProveedores();

        }

        //CARGAR PROVEEDORES 

        private void cargarProveedores()
        {
            try
            {
                dgvProveedores.Rows.Clear();

                List<ProveedorDTO> listaProveedores =
                    proveedorService.consultarProveedores();

                foreach (ProveedorDTO proveedor in listaProveedores)
                {
                    dgvProveedores.Rows.Add(
                        proveedor.IdProveedor,
                        proveedor.NombreEmpresa,
                        proveedor.NombreContacto,
                        proveedor.Telefono,
                        proveedor.Correo,
                        proveedor.Direccion,
                        proveedor.Estado
                    );
                }

                dgvProveedores.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar proveedor: " +
                    ex.Message);
            }
        }


        //REGISTRAR PROVEEDOR

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                ProveedorDTO proveedor = new ProveedorDTO();

                proveedor.NombreEmpresa = txtNombreEmpresa.Text.Trim();
                proveedor.NombreContacto = txtNombreContacto.Text.Trim();
                proveedor.Telefono = txtTelefono.Text.Trim();
                proveedor.Correo = txtCorreo.Text.Trim();
                proveedor.Direccion = txtDireccion.Text.Trim();
                proveedor.Estado = chkEstado.Checked;

                string resultado =
                    proveedorService.agregarProveedor(proveedor);

                MessageBox.Show(resultado);

                if (resultado == "Proveedor registrado correctamente")
                {
                    cargarProveedores();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar proveedor: " +
                    ex.Message);
            }
        }


        //MODIFICAR PROVEEDOR

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProveedor == 0)
                {
                    MessageBox.Show("Debe seleccionar un proveedor");
                    return;
                }

                ProveedorDTO proveedor = new ProveedorDTO();

                proveedor.IdProveedor = idProveedor;
                proveedor.NombreEmpresa = txtNombreEmpresa.Text.Trim();
                proveedor.NombreContacto = txtNombreContacto.Text.Trim();
                proveedor.Telefono = txtTelefono.Text.Trim();
                proveedor.Correo = txtCorreo.Text.Trim();
                proveedor.Direccion = txtDireccion.Text.Trim();
                proveedor.Estado = chkEstado.Checked;

                string resultado =
                    proveedorService.modificarProveedor(proveedor);

                MessageBox.Show(resultado);

                if (resultado == "Proveedor modificado correctamente")
                {
                    cargarProveedores();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar proveedor: " +
                    ex.Message);
            }
        }


        //DESACTIVAR PROVEEDOR

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProveedor == 0)
                {
                    MessageBox.Show("Debe seleccionar un proveedor");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "Desea desactivar este proveedor?",
                    "Confirmacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    string resultado =
                        proveedorService.desactivarProveedor(idProveedor);

                    MessageBox.Show(resultado);

                    if (resultado == "Proveedor desactivado correctamente")
                    {
                        cargarProveedores();
                        limpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar proveedor: " +
                    ex.Message);
            }
        }


        //BUSCAR PROVEEDOR

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    MessageBox.Show("Debe ingresar el nombre de la empresa");
                    return;
                }

                ProveedorDTO proveedor =
                    proveedorService.buscarProveedor(txtBuscar.Text.Trim());

                if (proveedor != null)
                {
                    dgvProveedores.Rows.Clear();

                    dgvProveedores.Rows.Add(
                        proveedor.IdProveedor,
                        proveedor.NombreEmpresa,
                        proveedor.NombreContacto,
                        proveedor.Telefono,
                        proveedor.Correo,
                        proveedor.Direccion,
                        proveedor.Estado
                    );

                    idProveedor = proveedor.IdProveedor;

                    txtNombreEmpresa.Text = proveedor.NombreEmpresa;
                    txtNombreContacto.Text = proveedor.NombreContacto;
                    txtTelefono.Text = proveedor.Telefono;
                    txtCorreo.Text = proveedor.Correo;
                    txtDireccion.Text = proveedor.Direccion;

                    chkEstado.Checked = proveedor.Estado;
                }
                else
                {
                    limpiarCampos();
                    dgvProveedores.Rows.Clear();

                    MessageBox.Show("No se encontro el proveedor");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar proveedor: " +
                    ex.Message);
            }
        }


        //CONSULTAR TODOS LOS PROVEEDORES

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
            cargarProveedores();
        }


        //SELECCIONAR PROVEEDOR

        private void dgvProveedores_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila =
                    dgvProveedores.Rows[e.RowIndex];

                idProveedor =
                    Convert.ToInt32(fila.Cells[0].Value);

                txtNombreEmpresa.Text =
                    Convert.ToString(fila.Cells[1].Value);

                txtNombreContacto.Text =
                    Convert.ToString(fila.Cells[2].Value);

                txtTelefono.Text =
                    Convert.ToString(fila.Cells[3].Value);

                txtCorreo.Text =
                    Convert.ToString(fila.Cells[4].Value);

                txtDireccion.Text =
                    Convert.ToString(fila.Cells[5].Value);

                chkEstado.Checked =
                    Convert.ToBoolean(fila.Cells[6].Value);
            }
        }


        //LIMPIAR CAMPOS

        private void limpiarCampos()
        {
            idProveedor = 0;

            txtNombreEmpresa.Clear();
            txtNombreContacto.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtBuscar.Clear();

            chkEstado.Checked = true;

            dgvProveedores.ClearSelection();

            txtNombreEmpresa.Focus();
        }


        //BOTON LIMPIAR

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
        }


        //BOTON REGRESAR

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Proveedores_Load_1(object sender, EventArgs e)
        {

        }
    }
}
