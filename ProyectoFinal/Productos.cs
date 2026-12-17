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
    public partial class Productos : Form
    {

        ProductoService productoService = new ProductoService();
        CategoriaService categoriaService = new CategoriaService();

        int idProducto = 0;

        public Productos()
        {
            InitializeComponent();


            this.Load += Productos_Load;

            btnRegistrar.Click += btnRegistrar_Click;
            btnModificar.Click += btnModificar_Click;
            btnDesactivar.Click += btnDesactivar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnConsultar.Click += btnConsultar_Click;
            btnConsultarStock.Click += btnConsultarStock_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnRegresar.Click += btnRegresar_Click;

            dgvProductos.CellClick += dgvProductos_CellClick;
        }


        //CARGAR FORMULARIO
        private void Productos_Load(object sender, EventArgs e)
        {

            dgvProductos.Columns.Clear();

            dgvProductos.Columns.Add("IdProducto", "ID");
            dgvProductos.Columns.Add("CodigoProducto", "Codigo");
            dgvProductos.Columns.Add("NombreProducto", "Nombre");
            dgvProductos.Columns.Add("Descripcion", "Descripcion");
            dgvProductos.Columns.Add("PrecioCompra", "Precio compra");
            dgvProductos.Columns.Add("PrecioVenta", "Precio venta");
            dgvProductos.Columns.Add("StockActual", "Stock actual");
            dgvProductos.Columns.Add("StockMinimo", "Stock minimo");
            dgvProductos.Columns.Add("IdCategoria", "ID Categoria");
            dgvProductos.Columns.Add("NombreCategoria", "Categoria");
            dgvProductos.Columns.Add("Estado", "Estado");
            dgvProductos.Columns.Add("FechaRegistro", "Fecha registro");

            dgvProductos.Columns["IdCategoria"].Visible = false;

            chkEstado.Checked = true;

            cargarCategorias();
            cargarProductos();

        }



        //CARGAR CATEGORIAS 

        private void cargarCategorias()
        {
            try
            {
                List<CategoriaDTO> listaCategorias =
                    categoriaService.consultarCategorias();

                List<CategoriaDTO> categoriasActivas =
                    new List<CategoriaDTO>();

                foreach (CategoriaDTO categoria in listaCategorias)
                {
                    if (categoria.Estado == true)
                    {
                        categoriasActivas.Add(categoria);
                    }
                }

                cmbCategoria.DataSource = categoriasActivas;
                cmbCategoria.DisplayMember = "NombreCategoria";
                cmbCategoria.ValueMember = "IdCategoria";

                cmbCategoria.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorias: " + ex.Message);
            }
        }


        //MOSTRAR PRODUCTOS 

        private void mostrarProductos(List<ProductoDTO> listaProductos)
        {
            dgvProductos.Rows.Clear();

            foreach (ProductoDTO producto in listaProductos)
            {
                dgvProductos.Rows.Add(
                    producto.IdProducto,
                    producto.CodigoProducto,
                    producto.NombreProducto,
                    producto.Descripcion,
                    producto.PrecioCompra,
                    producto.PrecioVenta,
                    producto.StockActual,
                    producto.StockMinimo,
                    producto.IdCategoria,
                    producto.NombreCategoria,
                    producto.Estado,
                    producto.FechaRegistro
                );
            }

            dgvProductos.ClearSelection();
        }


        //CARGAR TODOS LOS PRODUCTOS

        private void cargarProductos()
        {
            try
            {
                List<ProductoDTO> listaProductos =
                    productoService.consultarProductos();

                mostrarProductos(listaProductos);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar productos: " + ex.Message);
            }
        }


        //OBTENER DATOS DEL FORMULARIO

        private ProductoDTO obtenerDatos()
        {
            decimal precioCompra;
            decimal precioVenta;
            int stockActual;
            int stockMinimo;

            if (decimal.TryParse(txtPrecioCompra.Text,
                out precioCompra) == false)
            {
                MessageBox.Show("Debe ingresar un precio de compra valido");
                return null;
            }

            if (decimal.TryParse(txtPrecioVenta.Text,
                out precioVenta) == false)
            {
                MessageBox.Show("Debe ingresar un precio de venta valido");
                return null;
            }

            if (int.TryParse(txtStockActual.Text,
                out stockActual) == false)
            {
                MessageBox.Show("Debe ingresar un stock actual valido");
                return null;
            }

            if (int.TryParse(txtStockMinimo.Text,
                out stockMinimo) == false)
            {
                MessageBox.Show("Debe ingresar un stock minimo valido");
                return null;
            }

            if (cmbCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una categoria");
                return null;
            }

            ProductoDTO producto = new ProductoDTO();

            producto.IdProducto = idProducto;
            producto.CodigoProducto = txtCodigoProducto.Text.Trim();
            producto.NombreProducto = txtNombreProducto.Text.Trim();
            producto.Descripcion = txtDescripcion.Text.Trim();
            producto.PrecioCompra = precioCompra;
            producto.PrecioVenta = precioVenta;
            producto.StockActual = stockActual;
            producto.StockMinimo = stockMinimo;
            producto.IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue);
            producto.Estado = chkEstado.Checked;

            return producto;
        }


        //REGISTRAR PRODUCTO

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProducto != 0)
                {
                    MessageBox.Show("Debe limpiar los campos antes de registrar");
                    return;
                }

                ProductoDTO producto = obtenerDatos();

                if (producto == null)
                {
                    return;
                }

                string resultado =
                    productoService.agregarProducto(producto);

                MessageBox.Show(resultado);

                if (resultado == "Producto registrado correctamente")
                {
                    cargarProductos();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar producto: " + ex.Message);
            }
        }


        //MODIFICAR PRODUCTO

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProducto == 0)
                {
                    MessageBox.Show("Debe seleccionar un producto");
                    return;
                }

                ProductoDTO producto = obtenerDatos();

                if (producto == null)
                {
                    return;
                }

                string resultado =
                    productoService.modificarProducto(producto);

                MessageBox.Show(resultado);

                if (resultado == "Producto modificado correctamente")
                {
                    cargarProductos();
                    limpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar producto: " + ex.Message);
            }
        }


        //DESACTIVAR PRODUCTO

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProducto == 0)
                {
                    MessageBox.Show("Debe seleccionar un producto");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "Desea desactivar este producto?",
                    "Confirmacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    string resultado =
                        productoService.desactivarProducto(idProducto);

                    MessageBox.Show(resultado);

                    if (resultado == "Producto desactivado correctamente")
                    {
                        cargarProductos();
                        limpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desactivar producto: " + ex.Message);
            }
        }


        //MOSTRAR DATOS EN LOS CONTROLES

        private void mostrarDatos(ProductoDTO producto)
        {
            idProducto = producto.IdProducto;

            txtCodigoProducto.Text = producto.CodigoProducto;
            txtNombreProducto.Text = producto.NombreProducto;
            txtDescripcion.Text = producto.Descripcion;
            txtPrecioCompra.Text = producto.PrecioCompra.ToString();
            txtPrecioVenta.Text = producto.PrecioVenta.ToString();
            txtStockActual.Text = producto.StockActual.ToString();
            txtStockMinimo.Text = producto.StockMinimo.ToString();

            cmbCategoria.SelectedIndex = -1;
            cmbCategoria.SelectedValue = producto.IdCategoria;

            chkEstado.Checked = producto.Estado;

            txtStockActual.ReadOnly = true;
        }


        //BUSCAR PRODUCTO

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    MessageBox.Show("Debe ingresar el codigo del producto");
                    return;
                }

                ProductoDTO producto =
                    productoService.buscarProducto(txtBuscar.Text.Trim());

                if (producto != null)
                {
                    List<ProductoDTO> listaProductos =
                        new List<ProductoDTO>();

                    listaProductos.Add(producto);

                    mostrarProductos(listaProductos);

                    mostrarDatos(producto);
                }
                else
                {
                    limpiarCampos();
                    dgvProductos.Rows.Clear();

                    MessageBox.Show("No se encontro el producto");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar producto: " + ex.Message);
            }
        }


        //CONSULTAR TODOS LOS PRODUCTOS

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            limpiarCampos();
            cargarProductos();
        }


        //CONSULTAR STOCK BAJO

        private void btnConsultarStock_Click(object sender, EventArgs e)
        {
            try
            {
                limpiarCampos();

                List<ProductoDTO> listaProductos =
                    productoService.consultarStockBajo();

                mostrarProductos(listaProductos);

                if (listaProductos.Count == 0)
                {
                    MessageBox.Show("No hay productos con stock bajo");
                }
                else
                {
                    MessageBox.Show("Productos con stock bajo: " +
                        listaProductos.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar stock: " + ex.Message);
            }
        }


        //SELECCIONAR PRODUCTO 

        private void dgvProductos_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila =
                    dgvProductos.Rows[e.RowIndex];

                idProducto = Convert.ToInt32(fila.Cells[0].Value);

                txtCodigoProducto.Text =
                    Convert.ToString(fila.Cells[1].Value);

                txtNombreProducto.Text =
                    Convert.ToString(fila.Cells[2].Value);

                txtDescripcion.Text =
                    Convert.ToString(fila.Cells[3].Value);

                txtPrecioCompra.Text =
                    Convert.ToString(fila.Cells[4].Value);

                txtPrecioVenta.Text =
                    Convert.ToString(fila.Cells[5].Value);

                txtStockActual.Text =
                    Convert.ToString(fila.Cells[6].Value);

                txtStockMinimo.Text =
                    Convert.ToString(fila.Cells[7].Value);

                cmbCategoria.SelectedIndex = -1;

                cmbCategoria.SelectedValue =
                    Convert.ToInt32(fila.Cells[8].Value);

                chkEstado.Checked =
                    Convert.ToBoolean(fila.Cells[10].Value);

                txtStockActual.ReadOnly = true;
            }
        }


        //LIMPIAR CAMPOS

        private void limpiarCampos()
        {
            idProducto = 0;

            txtCodigoProducto.Clear();
            txtNombreProducto.Clear();
            txtDescripcion.Clear();
            txtPrecioCompra.Clear();
            txtPrecioVenta.Clear();
            txtStockActual.Clear();
            txtStockMinimo.Clear();
            txtBuscar.Clear();

            txtStockActual.ReadOnly = false;

            cmbCategoria.SelectedIndex = -1;

            chkEstado.Checked = true;

            dgvProductos.ClearSelection();

            txtCodigoProducto.Focus();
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

        private void Productos_Load_1(object sender, EventArgs e)
        {

        }
    }
}
