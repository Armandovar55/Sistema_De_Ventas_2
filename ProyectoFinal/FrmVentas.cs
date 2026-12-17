using ClosedXML.Excel;
using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class FrmVentas : Form
    {

        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();
        private readonly ClienteDAO clienteDAO = new ClienteDAO();
        private readonly ProductoDAO productoDAO = new ProductoDAO();

        private bool calculandoTotales = false;

        private readonly List<VentaHistorialItemDTO> historialVentas = new List<VentaHistorialItemDTO>();

        public FrmVentas()
        {
            InitializeComponent();
            this.Load += FrmVentas_Load;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            txtPrecioUnitario.TextChanged += ActualizarSubtotalLinea;
            txtCantidad.TextChanged += ActualizarSubtotalLinea;
            txtCantidad.SelectedIndexChanged += ActualizarSubtotalLinea;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            txtDescuento.TextChanged += (s, e) => CalcularTotalesVenta();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {

            ConfigurarControles();
            CargarCombos();
            ConfigurarGridDetalle();
            CalcularTotalesVenta();

        }

        private void ConfigurarControles()
        {


            txtPrecioUnitario.DropDownStyle = ComboBoxStyle.DropDownList;
            txtPrecioUnitario.Enabled = false;


            txtSubtotalLinea.DropDownStyle = ComboBoxStyle.DropDownList;
            txtSubtotalLinea.Enabled = false;

            txtSubtotal.ReadOnly = true;
            txtImpuesto.ReadOnly = true;
            txtTotal.ReadOnly = true;

            dtpFechaVenta.Value = DateTime.Now;
            CargarCantidades();
            //txtCantidad.Text = "1";
            txtDescuento.Text = "0.00";
            txtSubtotalLinea.Text = "0.00";
        }

        private void CargarCantidades()
        {
            txtCantidad.DropDownStyle = ComboBoxStyle.DropDownList;
            txtCantidad.DataSource = Enumerable.Range(1, 50).ToList();
            txtCantidad.SelectedIndex = 0;
        }

        private void CargarCombos()
        {
            // Usuarios empleados sin duplicados
            var empleados = usuarioDAO.ListarUsuariosEmpleados()
                .Select(u => new
                {
                    u.IdUsuario,
                    NombreCompleto = $"{u.IdUsuario} - {u.Nombre} {u.Apellido} ({u.NombreRol})"
                })
                .ToList();

            cboUsuario.DisplayMember = "NombreCompleto";
            cboUsuario.ValueMember = "IdUsuario";
            cboUsuario.DataSource = empleados;
            cboUsuario.SelectedIndex = -1;

            //  Clientes activos
            var clientes = clienteDAO.consultarClientes()
                .Where(c => c.Estado)
                .Select(c => new
                {
                    c.IdCliente,
                    Descripcion = $"{c.Identificacion} - {c.NombreCompleto}"
                })
                .ToList();

            cboCliente.DisplayMember = "Descripcion";
            cboCliente.ValueMember = "IdCliente";
            cboCliente.DataSource = clientes;
            cboCliente.SelectedIndex = -1;

            //  Métodos de pago
            cboMetodoPago.DisplayMember = "Texto";
            cboMetodoPago.ValueMember = "Codigo";
            cboMetodoPago.DataSource = new List<MetodoPagoItem>
            {
                new MetodoPagoItem { Codigo = "EFECTIVO", Texto = "Efectivo" },
                new MetodoPagoItem { Codigo = "TARJETA", Texto = "Tarjeta" },
                new MetodoPagoItem { Codigo = "TRANSFERENCIA", Texto = "Transferencia" },
                new MetodoPagoItem { Codigo = "SINPE", Texto = "SINPE Móvil" }
            };
            cboMetodoPago.SelectedIndex = -1;

            //  Productos activos
            var productos = productoDAO.consultarProductos()
                .Where(p => p.Estado)
                .ToList();

            cboProducto.DisplayMember = "NombreProducto"; // Ajusta a la propiedad real del DTO
            cboProducto.ValueMember = "IdProducto";
            cboProducto.DataSource = productos;
            cboProducto.SelectedIndex = -1;
        }




        private void ConfigurarGridDetalle()
        {
            dgvDetalleVenta.Columns.Clear();
            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.MultiSelect = false;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalleVenta.Columns.Add("IdProducto", "ID");
            dgvDetalleVenta.Columns["IdProducto"].Visible = false;

            dgvDetalleVenta.Columns.Add("Producto", "Producto");
            dgvDetalleVenta.Columns.Add("Cantidad", "Cantidad");
            dgvDetalleVenta.Columns.Add("PrecioUnitario", "Precio Unitario");
            dgvDetalleVenta.Columns.Add("Subtotal", "Subtotal");

            dgvDetalleVenta.Columns["Cantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDetalleVenta.Columns["PrecioUnitario"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDetalleVenta.Columns["Subtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvDetalleVenta.Columns["PrecioUnitario"].DefaultCellStyle.Format = "N2";
            dgvDetalleVenta.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
        }



        private void txtSubtotalLinea_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (decimal.TryParse(txtPrecioUnitario.Text, out decimal precio) &&
            int.TryParse(txtCantidad.Text, out int cantidad) &&
            cantidad > 0)
            {
                decimal subtotalLinea = precio * cantidad;
                txtSubtotalLinea.Text = subtotalLinea.ToString("N2");
            }
            else
            {
                txtSubtotalLinea.Text = "0.00";
            }
        }

        private void CalcularTotalesVenta()
        {
            if (calculandoTotales) return;

            try
            {
                calculandoTotales = true;

                decimal subtotal = 0m;
                if (dgvDetalleVenta.Columns.Contains("Subtotal"))
                {
                    foreach (DataGridViewRow row in dgvDetalleVenta.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (decimal.TryParse(row.Cells["Subtotal"].Value?.ToString(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal subFila))
                        {
                            subtotal += subFila;
                        }
                    }
                }

                decimal.TryParse(txtDescuento.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal descuento);
                if (descuento < 0m) descuento = 0m;
                if (descuento > subtotal) descuento = subtotal;

                decimal baseImponible = subtotal - descuento;
                const decimal porcentajeImpuesto = 0.13m;
                decimal impuesto = Math.Round(baseImponible * porcentajeImpuesto, 2);
                decimal total = Math.Round(baseImponible + impuesto, 2);

                txtSubtotal.Text = subtotal.ToString("N2", CultureInfo.CurrentCulture);
                txtImpuesto.Text = impuesto.ToString("N2", CultureInfo.CurrentCulture);
                txtTotal.Text = total.ToString("N2", CultureInfo.CurrentCulture);
            }
            finally
            {
                calculandoTotales = false;
            }
        }


        private void ActualizarSubtotalLinea(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioUnitario.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precio) &&
                int.TryParse(txtCantidad.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int cantidad) &&
                precio >= 0 &&
                cantidad > 0)
            {
                decimal subtotalLinea = Math.Round(precio * cantidad, 2);
                txtSubtotalLinea.Text = subtotalLinea.ToString("N2", CultureInfo.CurrentCulture);
            }
            else
            {
                txtSubtotalLinea.Text = "0.00";
            }
        }


        private void txtSubtotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cboProducto.SelectedItem is ProductoDTO producto) // Ajusta al tipo real del DTO
            {
                txtPrecioUnitario.Text = producto.PrecioVenta.ToString("N2", CultureInfo.CurrentCulture); // Ajusta nombre de propiedad de precio
            }
            else
            {
                txtPrecioUnitario.Text = "0.00";
            }

        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {

            if (!(cboProducto.SelectedItem is ProductoDTO producto))
            {
                MessageBox.Show("Selecciona un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingresa una cantidad válida mayor a cero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            decimal precioUnitario = producto.PrecioVenta; // Ajusta a la propiedad real de  DTO
            decimal subtotalLinea = Math.Round(precioUnitario * cantidad, 2);

            dgvDetalleVenta.Rows.Add(
                producto.IdProducto,
                producto.NombreProducto,
                cantidad,
                precioUnitario,
                subtotalLinea
            );

            txtCantidad.Text = "1";
            CalcularTotalesVenta();


        }



        private sealed class MetodoPagoItem
        {
            public string Codigo { get; set; }
            public string Texto { get; set; }
        }



        // Reportes en excel
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvDetalleVenta.Rows.Count == 0)
            {
                MessageBox.Show("No hay líneas en el detalle de la venta para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Factura_Venta_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Factura");

                        // Título y datos de cabecera
                        ws.Cell(1, 1).Value = "COMPROBANTE DE VENTA / FACTURA";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 14;

                        ws.Cell(2, 1).Value = "Cliente:";
                        ws.Cell(2, 2).Value = cboCliente.Text;
                        ws.Cell(3, 1).Value = "Atendido por:";
                        ws.Cell(3, 2).Value = cboUsuario.Text;

                        ws.Cell(2, 4).Value = "Fecha:";
                        ws.Cell(2, 5).Value = dtpFechaVenta.Value.ToString("dd/MM/yyyy HH:mm");
                        ws.Cell(3, 4).Value = "Método de pago:";
                        ws.Cell(3, 5).Value = cboMetodoPago.Text;

                        // Encabezados de detalle 
                        int filaEncabezado = 5;
                        int colIndex = 1;
                        foreach (DataGridViewColumn col in dgvDetalleVenta.Columns)
                        {
                            if (!col.Visible) continue;
                            var celda = ws.Cell(filaEncabezado, colIndex);
                            celda.Value = col.HeaderText;
                            celda.Style.Font.Bold = true;
                            celda.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                            celda.Style.Font.FontColor = XLColor.White;
                            colIndex++;
                        }

                        // Filas del detalle
                        int rowIndex = filaEncabezado + 1;
                        foreach (DataGridViewRow row in dgvDetalleVenta.Rows)
                        {
                            if (row.IsNewRow) continue;

                            colIndex = 1;
                            foreach (DataGridViewColumn col in dgvDetalleVenta.Columns)
                            {
                                if (!col.Visible) continue;
                                ws.Cell(rowIndex, colIndex).Value = row.Cells[col.Index].Value?.ToString() ?? string.Empty;
                                colIndex++;
                            }
                            rowIndex++;
                        }

                        // Totales al pie del detalle
                        rowIndex++;
                        ws.Cell(rowIndex, 3).Value = "Subtotal:";
                        ws.Cell(rowIndex, 4).Value = txtSubtotal.Text;

                        rowIndex++;
                        ws.Cell(rowIndex, 3).Value = "Descuento:";
                        ws.Cell(rowIndex, 4).Value = txtDescuento.Text;

                        rowIndex++;
                        ws.Cell(rowIndex, 3).Value = "Impuesto (13%):";
                        ws.Cell(rowIndex, 4).Value = txtImpuesto.Text;

                        rowIndex++;
                        ws.Cell(rowIndex, 3).Value = "Total:";
                        ws.Cell(rowIndex, 3).Style.Font.Bold = true;
                        ws.Cell(rowIndex, 4).Value = txtTotal.Text;
                        ws.Cell(rowIndex, 4).Style.Font.Bold = true;

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Factura en Excel generada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar factura a Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        // Reportes en pdf 
        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (dgvDetalleVenta.Rows.Count == 0)
            {
                MessageBox.Show("No hay líneas en el detalle de la venta para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Factura_Venta_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

                    var columnasVisibles = dgvDetalleVenta.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    var filasDatos = dgvDetalleVenta.Rows
                        .Cast<DataGridViewRow>()
                        .Where(r => !r.IsNewRow)
                        .ToList();

                    string clienteTexto = cboCliente.Text;
                    string usuarioTexto = cboUsuario.Text;
                    string metodoPagoTexto = cboMetodoPago.Text;
                    string fechaTexto = dtpFechaVenta.Value.ToString("dd/MM/yyyy HH:mm");
                    string subtotalTexto = txtSubtotal.Text;
                    string descuentoTexto = txtDescuento.Text;
                    string impuestoTexto = txtImpuesto.Text;
                    string totalTexto = txtTotal.Text;

                    QuestPDF.Fluent.Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(QuestPDF.Helpers.PageSizes.Letter);
                            page.Margin(28);
                            page.DefaultTextStyle(x => x.FontSize(10));

                            page.Header().Column(col =>
                            {
                                col.Item().Text("FACTURA DE VENTA").FontSize(16).Bold().FontColor(QuestPDF.Helpers.Colors.Blue.Darken3);
                                col.Item().Text($"Fecha: {fechaTexto}  |  Método de pago: {metodoPagoTexto}").FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                                col.Item().PaddingTop(4).Text($"Cliente: {clienteTexto}").Bold();
                                col.Item().Text($"Usuario / Cajero: {usuarioTexto}");
                                col.Item().PaddingTop(8);
                            });

                            page.Content().Column(col =>
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        foreach (var _ in columnasVisibles)
                                            columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        foreach (var col in columnasVisibles)
                                        {
                                            header.Cell()
                                                .Background(QuestPDF.Helpers.Colors.Blue.Darken3)
                                                .Padding(5)
                                                .Text(col.HeaderText)
                                                .FontColor(QuestPDF.Helpers.Colors.White)
                                                .Bold();
                                        }
                                    });

                                    foreach (var row in filasDatos)
                                    {
                                        foreach (var col in columnasVisibles)
                                        {
                                            string valor = row.Cells[col.Index].Value?.ToString() ?? string.Empty;
                                            table.Cell()
                                                .BorderBottom(0.5f)
                                                .BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                                .Padding(4)
                                                .Text(valor);
                                        }
                                    }
                                });

                                col.Item().PaddingTop(14).AlignRight().Column(tot =>
                                {
                                    tot.Item().Text($"Subtotal: {subtotalTexto}");
                                    tot.Item().Text($"Descuento: {descuentoTexto}");
                                    tot.Item().Text($"Impuesto (13%): {impuestoTexto}");
                                    tot.Item().PaddingTop(4).Text($"TOTAL: {totalTexto}").FontSize(12).Bold();
                                });
                            });

                            page.Footer().AlignRight().Text(x =>
                            {
                                x.Span("Página ");
                                x.CurrentPageNumber();
                                x.Span(" de ");
                                x.TotalPages();
                            });
                        });
                    })
                    .GeneratePdf(sfd.FileName);

                    MessageBox.Show("Factura PDF generada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar factura a PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCompra_Click(object sender, EventArgs e)
        {

            if (dgvDetalleVenta.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Agrega al menos un producto a la venta antes de pagar.",
                    "Venta vacía",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cboUsuario.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Selecciona el usuario que atiende la venta.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cboCliente.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Selecciona un cliente.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cboMetodoPago.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Selecciona un método de pago.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            CalcularTotalesVenta();

            decimal.TryParse(txtSubtotal.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal subtotal);
            decimal.TryParse(txtDescuento.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal descuento);
            decimal.TryParse(txtImpuesto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal impuesto);
            decimal.TryParse(txtTotal.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal total);

            int lineas = dgvDetalleVenta.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);

            var ventaGuardada = new VentaHistorialItemDTO
            {
                Fecha = dtpFechaVenta.Value,
                Cliente = cboCliente.Text,
                Usuario = cboUsuario.Text,
                MetodoPago = cboMetodoPago.Text,
                CantidadLineas = lineas,
                Subtotal = subtotal,
                Descuento = descuento,
                Impuesto = impuesto,
                Total = total
            };

            historialVentas.Add(ventaGuardada);

            MessageBox.Show(
                $"La venta se pagó correctamente por un total de {total:N2} y se guardó en el historial.",
                "Pago realizado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            LimpiarVenta();

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {


            LimpiarVenta();

        }

        private void LimpiarVenta()
        {
            cboCliente.SelectedIndex = -1;
            cboMetodoPago.SelectedIndex = -1;
            cboProducto.SelectedIndex = -1;
            dtpFechaVenta.Value = DateTime.Now;

            txtPrecioUnitario.Text = "0.00";

            if (txtCantidad.Items.Count > 0)
                txtCantidad.SelectedIndex = 0;
            //txtCantidad.Text = "1";
            txtSubtotalLinea.Text = "0.00";
            txtDescuento.Text = "0.00";

            dgvDetalleVenta.Rows.Clear();
            CalcularTotalesVenta();
        }

        private void txtCantidad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void RefrescarGrillaHistorial()
        {
            dgvDetalleVenta.DataSource = null;
            dgvDetalleVenta.AutoGenerateColumns = true;
            dgvDetalleVenta.DataSource = historialVentas.ToList();
        }
        /*
        private void FormatearColumnasHistorial()
        {
            if (dgvDetalleVenta.Columns["Fecha"] != null)
                dgvDetalleVenta.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            string[] columnasNumericas = { "Subtotal", "Descuento", "Impuesto", "Total" };
            foreach (string col in columnasNumericas)
            {
                if (dgvDetalleVenta.Columns[col] != null)
                {
                    dgvDetalleVenta.Columns[col].DefaultCellStyle.Format = "N2";
                    dgvDetalleVenta.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }
        */

        private void btnHistorialVentas_Click(object sender, EventArgs e)
        {

            if (historialVentas.Count == 0)
            {
                MessageBox.Show(
                    "Aún no hay ventas registradas en el historial.",
                    "Historial de ventas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            RefrescarGrillaHistorial();
            dgvDetalleVenta.Visible = true; 
            dgvDetalleVenta.BringToFront();

            
            if (historialVentas.Count == 0)
            {
                MessageBox.Show(
                    "Aún no hay ventas registradas en el historial.",
                    "Historial de ventas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var lineasResumen = historialVentas.Select((venta, indice) =>
                $"#{indice + 1} | {venta.Fecha:dd/MM/yyyy HH:mm} | {venta.MetodoPago}\n" +
                $"Cliente: {venta.Cliente}\n" +
                $"Atendido por: {venta.Usuario}\n" +
                $"Artículos/líneas: {venta.CantidadLineas} | Subtotal: {venta.Subtotal:N2} | Desc.: {venta.Descuento:N2} | Imp. (13%): {venta.Impuesto:N2}\n" +
                $"Total pagado: {venta.Total:N2}"
            );

            string detalleHistorial = string.Join(
                "\n--------------------------------------------------\n",
                lineasResumen
            );


            // Emnsaje de Historial 
            MessageBox.Show(
                detalleHistorial,
                $"Historial de ventas ({historialVentas.Count})",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information

            );

        }
    }
}
