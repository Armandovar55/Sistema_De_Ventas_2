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
    public partial class Clientes : Form
    {

        ClienteService clienteService = new ClienteService();

        int idCliente = 0;

        public Clientes()
        {
            InitializeComponent();
            this.Load += Clientes_Load;
            this.dgvClientes.CellClick += dgvClientes_CellClick;
        }

        private void Clientes_Load(object sender, EventArgs e)
        {

            dgvClientes.Columns.Clear();

            dgvClientes.Columns.Add("IdCliente", "ID");
            dgvClientes.Columns.Add("Identificacion", "Identificacion");
            dgvClientes.Columns.Add("NombreCompleto", "Nombre completo");
            dgvClientes.Columns.Add("Telefono", "Telefono");
            dgvClientes.Columns.Add("Correo", "Correo");
            dgvClientes.Columns.Add("Direccion", "Direccion");
            dgvClientes.Columns.Add("Estado", "Estado");
            dgvClientes.Columns.Add("FechaRegistro", "Fecha de registro");

            chkEstado.Checked = true;

            cargarClientes();

        }

        //CARGAR CLIENTES 

        private void cargarClientes()
        {
            try
            {
                dgvClientes.Rows.Clear();

                List<ClienteDTO> listaClientes =
                    clienteService.consultarClientes();

                foreach (ClienteDTO cliente in listaClientes)
                {
                    dgvClientes.Rows.Add(
                        cliente.IdCliente,
                        cliente.Identificacion,
                        cliente.NombreCompleto,
                        cliente.Telefono,
                        cliente.Correo,
                        cliente.Direccion,
                        cliente.Estado,
                        cliente.FechaRegistro
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar cliente: " + ex.Message);
            }
        }


        //REGISTRAR CLIENTES

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                ClienteDTO cliente = new ClienteDTO();

                cliente.Identificacion = txtIdentificacion.Text.Trim();
                cliente.NombreCompleto = txtNombre.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                cliente.Correo = txtCorreo.Text.Trim();
                cliente.Direccion = txtDireccion.Text.Trim();
                cliente.Estado = chkEstado.Checked;

                string resultado = clienteService.agregarCliente(cliente);

                MessageBox.Show(resultado);

                if (resultado == "Cliente registrado correctamente")
                {
                    cargarClientes();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cliente: " + ex.Message);
            }
        }


        //MODIFICAR CLIENTES

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idCliente == 0)
                {
                    MessageBox.Show("Debe seleccionar un cliente");
                    return;
                }

                ClienteDTO cliente = new ClienteDTO();

                cliente.IdCliente = idCliente;
                cliente.Identificacion = txtIdentificacion.Text.Trim();
                cliente.NombreCompleto = txtNombre.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                cliente.Correo = txtCorreo.Text.Trim();
                cliente.Direccion = txtDireccion.Text.Trim();
                cliente.Estado = chkEstado.Checked;

                string resultado = clienteService.modificarCliente(cliente);

                MessageBox.Show(resultado);

                if (resultado == "Cliente modificado correctamente")
                {
                    cargarClientes();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar cliente: " + ex.Message);
            }
        }


        //DESACTIVAR CLIENTE

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idCliente == 0)
                {
                    MessageBox.Show("Debe seleccionar un cliente");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "Desea desactivar este cliente?",
                    "Confirmacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    string resultado =
                        clienteService.desactivarCliente(idCliente);

                    MessageBox.Show(resultado);

                    if (resultado == "Cliente desactivado correctamente")
                    {
                        cargarClientes();
                        limpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar cliente: " + ex.Message);
            }
        }


        //BUSCAR CLIENTE

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    MessageBox.Show("Debe ingresar el numero de identificacion");
                    return;
                }

                ClienteDTO cliente =
                    clienteService.buscarCliente(txtBuscar.Text.Trim());

                if (cliente != null)
                {
                    dgvClientes.Rows.Clear();

                    dgvClientes.Rows.Add(
                        cliente.IdCliente,
                        cliente.Identificacion,
                        cliente.NombreCompleto,
                        cliente.Telefono,
                        cliente.Correo,
                        cliente.Direccion,
                        cliente.Estado,
                        cliente.FechaRegistro
                    );

                    idCliente = cliente.IdCliente;

                    txtIdentificacion.Text = cliente.Identificacion;
                    txtNombre.Text = cliente.NombreCompleto;
                    txtTelefono.Text = cliente.Telefono;
                    txtCorreo.Text = cliente.Correo;
                    txtDireccion.Text = cliente.Direccion;
                    chkEstado.Checked = cliente.Estado;
                }
                else
                {
                    limpiarCampos();
                    dgvClientes.Rows.Clear();

                    MessageBox.Show("No se encontro el cliente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar cliente: " + ex.Message);
            }
        }


        //CONSULTAR TODOS LOS CLIENTES

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
            cargarClientes();
        }


        //SELECCIONAR CLIENTE

        private void dgvClientes_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                idCliente = Convert.ToInt32(fila.Cells[0].Value);

                txtIdentificacion.Text = fila.Cells[1].Value.ToString();
                txtNombre.Text = fila.Cells[2].Value.ToString();
                txtTelefono.Text = fila.Cells[3].Value.ToString();
                txtCorreo.Text = fila.Cells[4].Value.ToString();
                txtDireccion.Text = fila.Cells[5].Value.ToString();

                chkEstado.Checked = Convert.ToBoolean(fila.Cells[6].Value);
            }
        }


        //LIMPIAR CAMPOS

        private void limpiarCampos()
        {
            idCliente = 0;

            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtBuscar.Clear();

            chkEstado.Checked = true;

            dgvClientes.ClearSelection();

            txtIdentificacion.Focus();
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

        private void Clientes_Load_1(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
