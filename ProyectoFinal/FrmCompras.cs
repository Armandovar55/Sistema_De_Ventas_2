using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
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
    public partial class FrmCompras : Form
    {

        private readonly CompraDAO compraDAO = new CompraDAO();
        private readonly ProveedorDAO proveedorDAO = new ProveedorDAO();
        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();



        public FrmCompras()
        {
            InitializeComponent();
        }

        private void FrmCompras_Load(object sender, EventArgs e)
        {

            // Constructor para calcular el total
            txtSubtotal.TextChanged += CalcularTotalDesdeCampos;
            txtImpuesto.TextChanged += CalcularTotalDesdeCampos;
            txtTotal.ReadOnly = true;


            txtIdCompra.ReadOnly = true;
            CargarCombos();
            LimpiarCampos();
            CargarComprasEndgvCompras();

        }
        // Opcion de prueba
        private sealed class ComboItem
        {
            public int Id { get; set; }
            public string Texto { get; set; }
        }

        private void CargarCombos()
        {

            var proveedores = proveedorDAO.consultarProveedores();
  

            cboProveedor.DisplayMember = "NombreEmpresa";
            cboProveedor.ValueMember = "IdProveedor";
            cboProveedor.DataSource = proveedores;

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

        }


        // Calcular Procentaje de impuesto
        private bool calculandoTotal = false;
        private void RecalcularDesdePorcentaje(object sender, EventArgs e)
        {
            if (calculandoTotal) return;

            try
            {
                calculandoTotal = true;

                decimal subtotal = 0m;
                decimal porcentajeImpuesto = 0m;

                decimal.TryParse(
                    txtSubtotal.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out subtotal
                );

                decimal.TryParse(
                    txtImpuesto.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out porcentajeImpuesto
                );

                // 1. Extraer el monto del porcentaje sobre el subtotal
                decimal montoImpuesto = Math.Round(subtotal * (porcentajeImpuesto / 100m), 2);

                // 2. Sumar el monto extraído al subtotal para obtener el total
                decimal total = subtotal + montoImpuesto;

                txtTotal.Text = total.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                calculandoTotal = false;
            }
        }



        // Calcular total
        private void CalcularTotalDesdeCampos(object sender, EventArgs e)
        {




            if (calculandoTotal) return;

            try
            {
                calculandoTotal = true;

                decimal subtotal = 0m;
                decimal porcentajeImpuesto = 0m;

                decimal.TryParse(
                    txtSubtotal.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out subtotal
                );

                decimal.TryParse(
                    txtImpuesto.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out porcentajeImpuesto
                );

                // Se extrae el porcentaje sobre el subtotal y lo suma para obtener el total
                decimal montoImpuesto = Math.Round(subtotal * (porcentajeImpuesto / 100m), 2);
                decimal total = subtotal + montoImpuesto;

                txtTotal.Text = total.ToString("0.00", CultureInfo.CurrentCulture);
            }
            finally
            {
                calculandoTotal = false;
            }

        }

        // Consultar las compras desde la Base de Datos usando CompraDAO y las muesta en el Data Griv de Compra

        private void CargarComprasEndgvCompras()
        {


            try
            {
                List<CompraDTO> listaCompras = compraDAO.ListarCompras();
                dgvCompras.DataSource = null;
                dgvCompras.DataSource = listaCompras;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al consultar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Al hacer clic o seleccionar una fila en dgvCompras, cargar los datos en los txt
        private void dgvCompras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCompras.CurrentRow != null)
            {
                CompraDTO fila = dgvCompras.CurrentRow.DataBoundItem as CompraDTO;
                if (fila != null)
                {
                    txtIdCompra.Text = fila.IdCompra.ToString();
                    txtNumeroCompra.Text = fila.NumeroCompra;
                    txtFechaCompra.Text = fila.FechaCompra.ToString("yyyy-MM-dd HH:mm:ss");
                    //cboProveedor.Text = fila.IdProveedor.ToString();
                    //cboUsuario.Text = fila.IdUsuario.ToString();
                    if (cboProveedor.DataSource != null)
                        cboProveedor.SelectedValue = fila.IdProveedor;
                    else
                        cboProveedor.Text = fila.IdProveedor.ToString(CultureInfo.InvariantCulture);

                    if (cboUsuario.DataSource != null)
                        cboUsuario.SelectedValue = fila.IdUsuario;
                    else
                        cboUsuario.Text = fila.IdUsuario.ToString(CultureInfo.InvariantCulture);
                    txtSubtotal.Text = fila.Subtotal.ToString("0.00");
                    txtImpuesto.Text = fila.Impuesto.ToString("0.00");
                    txtTotal.Text = fila.Total.ToString("0.00");
                    txtIdProducto.Text = fila.IdProducto?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
                    txtCantidad.Text = fila.Cantidad?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
                }
            }
        }


        // Agrega una nueva compra desde los txt, registra su detalle y actualiza inventario.
        private void btnAgregar_Click(object sender, EventArgs e)
        {

            try
            {
                CompraDTO nuevaCompra = ObtenerCompraDesdeTextBoxes(esModificacion: false);
                DetalleCompraDTO detalle = ObtenerDetalleDesdeTextBoxes(nuevaCompra.Subtotal);

                int idGenerado = compraDAO.RegistrarCompraCompleta(nuevaCompra, detalle);

                MessageBox.Show(
                    $"Compra registrada correctamente con ID: {idGenerado}. Inventario actualizado.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CargarComprasEndgvCompras();
                LimpiarCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Verifica que los campos numéricos (IDs, cantidad, subtotal, impuesto y total) y la fecha tengan un formato válido.",
                    "Formato inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al agregar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modifica la compra seleccionada usando los valores actuales de los txt.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdCompra.Text))
                {
                    MessageBox.Show(
                        "Selecciona primero una compra de la tabla para modificarla.",
                        "Sin selección",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                CompraDTO compraModificada = ObtenerCompraDesdeTextBoxes(esModificacion: true);
                bool actualizado = compraDAO.ActualizarCompra(compraModificada);

                if (actualizado)
                {
                    MessageBox.Show(
                        "Compra modificada correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    CargarComprasEndgvCompras();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(
                        "No se encontró la compra para actualizar.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Revisa el formato de los números y la fecha antes de modificar.",
                    "Formato inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al modificar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Se construye un CompraDTO validando los txt de la tabla Compras.

        private CompraDTO ObtenerCompraDesdeTextBoxes(bool esModificacion)
        {


            if (string.IsNullOrWhiteSpace(txtNumeroCompra.Text))
                throw new Exception("El número de compra es obligatorio.");

            DateTime fechaCompra = string.IsNullOrWhiteSpace(txtFechaCompra.Text)
                ? DateTime.Now
                : DateTime.Parse(txtFechaCompra.Text.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.None);

            int idProveedor;
            if (cboProveedor.DataSource != null)
            {
                if (cboProveedor.SelectedValue == null || cboProveedor.SelectedValue is DataRowView)
                    throw new Exception("Selecciona un proveedor válido.");
                idProveedor = Convert.ToInt32(cboProveedor.SelectedValue, CultureInfo.CurrentCulture);
            }
            else
            {
                idProveedor = int.Parse(cboProveedor.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture);
            }

            int idUsuario;
            if (cboUsuario.DataSource != null)
            {
                if (cboUsuario.SelectedValue == null || cboUsuario.SelectedValue is DataRowView)
                    throw new Exception("Selecciona un usuario válido.");
                idUsuario = Convert.ToInt32(cboUsuario.SelectedValue, CultureInfo.CurrentCulture);
            }
            else
            {
                idUsuario = int.Parse(cboUsuario.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture);
            }

            if (idProveedor <= 0 || idUsuario <= 0)
                throw new Exception("El ID de proveedor y el ID de usuario deben ser mayores a cero.");

            decimal subtotal = Math.Round(
                decimal.Parse(txtSubtotal.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture),
                2
            );
            decimal porcentajeImpuesto = decimal.Parse(
                txtImpuesto.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture
            );

            decimal montoImpuesto = Math.Round(subtotal * (porcentajeImpuesto / 100m), 2);
            decimal total = Math.Round(subtotal + montoImpuesto, 2);

            CompraDTO dto = new CompraDTO
            {
                NumeroCompra = txtNumeroCompra.Text.Trim(),
                FechaCompra = fechaCompra,
                IdProveedor = idProveedor,
                IdUsuario = idUsuario,
                Subtotal = subtotal,
                Impuesto = montoImpuesto,
                Total = total
            };

            if (esModificacion)
            {
                dto.IdCompra = int.Parse(txtIdCompra.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture);
            }

            return dto;
        }

        /// Lee producto y cantidad (si se completan) para guardar detalle y sumar al inventario.

        private DetalleCompraDTO ObtenerDetalleDesdeTextBoxes(decimal subtotalCompra)
        {
            if (string.IsNullOrWhiteSpace(txtIdProducto.Text) || string.IsNullOrWhiteSpace(txtCantidad.Text))
                return null;

            int idProducto = int.Parse(txtIdProducto.Text.Trim());
            int cantidad = int.Parse(txtCantidad.Text.Trim());

            if (idProducto <= 0 || cantidad <= 0)
                throw new Exception("El ID de producto y la cantidad deben ser mayores a cero.");

            decimal precioUnitario = Math.Round(subtotalCompra / cantidad, 2);

            return new DetalleCompraDTO
            {
                IdProducto = idProducto,
                Cantidad = cantidad,
                PrecioCompra = precioUnitario,
                Subtotal = subtotalCompra
            };
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdCompra.Clear();
            txtNumeroCompra.Clear();
            txtFechaCompra.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if (cboProveedor.DataSource != null)
                cboProveedor.SelectedIndex = -1;
            else
                cboProveedor.Text = string.Empty;

            if (cboUsuario.DataSource != null)
                cboUsuario.SelectedIndex = -1;
            else
                cboUsuario.Text = string.Empty;
            //cboProveedor.SelectedIndex = -1;
            //cboProveedor.Text = String.Empty;
            //cboUsuario.SelectedIndex = -1;
            //cboUsuario.Text = String.Empty;
            txtSubtotal.Text = "0.00";
            txtImpuesto.Text = "0.00";
            txtTotal.Text = "0.00";
            txtIdProducto.Clear();
            txtCantidad.Clear();
            txtNumeroCompra.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

            this.Close();

        }



        // generar reporte EN Excel
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {

            if (dgvCompras.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos de compras para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Reporte_Compras_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Compras");

                        // Título del reporte
                        ws.Cell(1, 1).Value = "REPORTE DE COMPRAS";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 14;

                        // Encabezados (fila 3)
                        int colIndex = 1;
                        foreach (DataGridViewColumn col in dgvCompras.Columns)
                        {
                            if (!col.Visible) continue;
                            var celda = ws.Cell(3, colIndex);
                            celda.Value = col.HeaderText;
                            celda.Style.Font.Bold = true;
                            celda.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                            celda.Style.Font.FontColor = XLColor.White;
                            colIndex++;
                        }

                        // Filas de datos 
                        int rowIndex = 4;
                        foreach (DataGridViewRow row in dgvCompras.Rows)
                        {
                            if (row.IsNewRow) continue;

                            colIndex = 1;
                            foreach (DataGridViewColumn col in dgvCompras.Columns)
                            {
                                if (!col.Visible) continue;
                                object valor = row.Cells[col.Index].Value;
                                ws.Cell(rowIndex, colIndex).Value = valor != null ? valor.ToString() : string.Empty;
                                colIndex++;
                            }
                            rowIndex++;
                        }

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Reporte en Excel generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {


            if (dgvCompras.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos de compras para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Reporte_Compras_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    QuestPDF.Settings.License = LicenseType.Community;

                    var columnasVisibles = dgvCompras.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    var filasDatos = dgvCompras.Rows
                        .Cast<DataGridViewRow>()
                        .Where(r => !r.IsNewRow)
                        .ToList();

                    QuestPDF.Fluent.Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(QuestPDF.Helpers.PageSizes.Letter.Landscape());
                            page.Margin(24);
                            page.DefaultTextStyle(x => x.FontSize(9));

                            page.Header().Column(col =>
                            {
                                col.Item().Text("REPORTE GENERAL DE COMPRAS").FontSize(14).Bold().FontColor(Colors.Blue.Darken3);
                                col.Item().Text($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8).FontColor(Colors.Grey.Darken1);
                                col.Item().PaddingTop(8);
                            });

                            page.Content().Table(table =>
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
                                            .Background(Colors.Blue.Darken3)
                                            .Padding(5)
                                            .Text(col.HeaderText)
                                            .FontColor(Colors.White)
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
                                            .BorderColor(Colors.Grey.Lighten2)
                                            .Padding(4)
                                            .Text(valor);
                                    }
                                }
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

                    MessageBox.Show("Reporte PDF generado correctamente con QuestPDF.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
