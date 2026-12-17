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
    

    public partial class Categorias : Form
    {

        CategoriaService categoriaService = new CategoriaService();

        int idCategoria = 0;

        public Categorias()
        {
            InitializeComponent();

            this.Load += Categorias_Load;

            btnRegistrar.Click += btnRegistrar_Click;
            btnModificar.Click += btnModificar_Click;
            btnDesactivar.Click += btnDesactivar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnConsultar.Click += btnConsultar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnRegresar.Click += btnRegresar_Click;

            dgvCategorias.CellClick += dgvCategorias_CellClick;
        }



        //CARGAR FORMULARIO
        private void Categorias_Load(object sender, EventArgs e)
        {

            dgvCategorias.Columns.Clear();

            dgvCategorias.Columns.Add("IdCategoria", "ID");
            dgvCategorias.Columns.Add("NombreCategoria", "Nombre");
            dgvCategorias.Columns.Add("Descripcion", "Descripcion");
            dgvCategorias.Columns.Add("Estado", "Estado");

            chkEstado.Checked = true;

            cargarCategorias();

        }

        //CARGAR CATEGORIAS 

        private void cargarCategorias()
        {
            try
            {
                dgvCategorias.Rows.Clear();

                List<CategoriaDTO> listaCategorias =
                    categoriaService.consultarCategorias();

                foreach (CategoriaDTO categoria in listaCategorias)
                {
                    dgvCategorias.Rows.Add(
                        categoria.IdCategoria,
                        categoria.NombreCategoria,
                        categoria.Descripcion,
                        categoria.Estado
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar categorias: " + ex.Message);
            }
        }


        //REGISTRAR CATEGORIA

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                CategoriaDTO categoria = new CategoriaDTO();

                categoria.NombreCategoria = txtNombreCategoria.Text.Trim();
                categoria.Descripcion = txtDescripcion.Text.Trim();
                categoria.Estado = chkEstado.Checked;

                string resultado =
                    categoriaService.agregarCategoria(categoria);

                MessageBox.Show(resultado);

                if (resultado == "Categoria registrada correctamente")
                {
                    cargarCategorias();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar categoria: " + ex.Message);
            }
        }


        //MODIFICAR CATEGORIA

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idCategoria == 0)
                {
                    MessageBox.Show("Debe seleccionar una categoria");
                    return;
                }

                CategoriaDTO categoria = new CategoriaDTO();

                categoria.IdCategoria = idCategoria;
                categoria.NombreCategoria = txtNombreCategoria.Text.Trim();
                categoria.Descripcion = txtDescripcion.Text.Trim();
                categoria.Estado = chkEstado.Checked;

                string resultado =
                    categoriaService.modificarCategoria(categoria);

                MessageBox.Show(resultado);

                if (resultado == "Categoria modificada correctamente")
                {
                    cargarCategorias();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar categoria: " + ex.Message);
            }
        }


        //DESACTIVAR CATEGORIA

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idCategoria == 0)
                {
                    MessageBox.Show("Debe seleccionar una categoria");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "Desea desactivar esta categoria?",
                    "Confirmacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    string resultado =
                        categoriaService.desactivarCategoria(idCategoria);

                    MessageBox.Show(resultado);

                    if (resultado == "Categoria desactivada correctamente")
                    {
                        cargarCategorias();
                        limpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar categoria: " + ex.Message);
            }
        }


        //BUSCAR CATEGORIA

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    MessageBox.Show("Debe ingresar el nombre de la categoria");
                    return;
                }

                CategoriaDTO categoria =
                    categoriaService.buscarCategoria(txtBuscar.Text.Trim());

                if (categoria != null)
                {
                    dgvCategorias.Rows.Clear();

                    dgvCategorias.Rows.Add(
                        categoria.IdCategoria,
                        categoria.NombreCategoria,
                        categoria.Descripcion,
                        categoria.Estado
                    );

                    idCategoria = categoria.IdCategoria;

                    txtNombreCategoria.Text = categoria.NombreCategoria;
                    txtDescripcion.Text = categoria.Descripcion;
                    chkEstado.Checked = categoria.Estado;
                }
                else
                {
                    limpiarCampos();
                    dgvCategorias.Rows.Clear();

                    MessageBox.Show("No se encontro la categoria");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar categoria: " + ex.Message);
            }
        }


        //CONSULTAR TODAS LAS CATEGORIAS

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
            cargarCategorias();
        }


        //SELECCIONAR CATEGORIA 

        private void dgvCategorias_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCategorias.Rows[e.RowIndex];

                idCategoria = Convert.ToInt32(fila.Cells[0].Value);

                txtNombreCategoria.Text = Convert.ToString(fila.Cells[1].Value);
                txtDescripcion.Text = Convert.ToString(fila.Cells[2].Value);

                chkEstado.Checked = Convert.ToBoolean(fila.Cells[3].Value);
            }
        }


        //LIMPIAR CAMPOS

        private void limpiarCampos()
        {
            idCategoria = 0;

            txtNombreCategoria.Clear();
            txtDescripcion.Clear();
            txtBuscar.Clear();

            chkEstado.Checked = true;

            dgvCategorias.ClearSelection();

            txtNombreCategoria.Focus();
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

        private void Categorias_Load_1(object sender, EventArgs e)
        {

        }
    }
}
