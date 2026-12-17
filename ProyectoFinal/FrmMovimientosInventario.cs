using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using QuestPDF.Helpers;
using ProyectoFinal.DAO;


namespace ProyectoFinal
{
    public partial class FrmMovimientosInventario : Form
    {
        public FrmMovimientosInventario()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        

        private readonly MovimientoInventarioDAO movimientoDAO = new MovimientoInventarioDAO();
        private void FrmMovimientosInventario_Load(object sender, EventArgs e)
        {

            // cargas Los datos al abrir el formulario


            cboTipoMovimiento.Items.Clear();
            cboTipoMovimiento.Items.AddRange(new object[]
            {
        "Todos",
        "Entrada - Compra",
        "Salida - Venta",
        "Ajuste Entrada",
        "Ajuste Salida"
            });
            cboTipoMovimiento.SelectedIndex = 0;

            CargarMovimientos();
            CargarProductosFiltro();
        }

        private void CargarProductosFiltro()
        {
            DataTable dt = movimientoDAO.ListarProductosFiltro();

            cboFiltroProducto.DataSource = null;
            cboFiltroProducto.DisplayMember = "NombreProducto";
            cboFiltroProducto.ValueMember = "IdProducto";
            cboFiltroProducto.DataSource = dt;
            cboFiltroProducto.SelectedIndex = 0;
        }


        private void CargarMovimientos()
        {
            /*
            string tipoSeleccionado = cboTipoMovimiento.SelectedItem?.ToString();
            string tipoFiltro = (string.IsNullOrWhiteSpace(tipoSeleccionado) || tipoSeleccionado == "Todos")
                ? null
                : tipoSeleccionado;

            List<MovimientoInventarioDTO> lista = _movimientoDAO.ListarMovimientos(
                idProducto: null,
                tipoMovimiento: tipoFiltro
            );

            dgvMovimientos.DataSource = null;
            dgvMovimientos.DataSource = lista;

            */

            int? idProductoFiltro = null;
            if (cboFiltroProducto.DataSource != null &&
                cboFiltroProducto.SelectedValue != null &&
                !(cboFiltroProducto.SelectedValue is DataRowView))
            {
                int idProd = Convert.ToInt32(cboFiltroProducto.SelectedValue);
                if (idProd > 0)
                    idProductoFiltro = idProd;
            }

            string tipoSeleccionado = cboTipoMovimiento.SelectedItem?.ToString();
            string tipoFiltro = (string.IsNullOrWhiteSpace(tipoSeleccionado) || tipoSeleccionado == "Todos")
                ? null
                : tipoSeleccionado;

            var lista = movimientoDAO.ListarMovimientos(
                idProducto: idProductoFiltro,
                tipoMovimiento: tipoFiltro
            );

            dgvMovimientos.DataSource = null;
            dgvMovimientos.DataSource = lista;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cboTipoMovimiento.SelectedIndex = 0;
            CargarMovimientos();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {


            if (dgvMovimientos.Rows.Count == 0)
            {
                MessageBox.Show("No hay movimientos para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Reporte_Inventario_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Movimientos");

                        ws.Cell(1, 1).Value = "REPORTE DE MOVIMIENTOS DE INVENTARIO";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 14;

                        var columnasVisibles = dgvMovimientos.Columns
                            .Cast<DataGridViewColumn>()
                            .Where(c => c.Visible)
                            .ToList();

                        int colIndex = 1;
                        foreach (var col in columnasVisibles)
                        {
                            var celda = ws.Cell(3, colIndex);
                            celda.Value = col.HeaderText;
                            celda.Style.Font.Bold = true;
                            celda.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                            celda.Style.Font.FontColor = XLColor.White;
                            colIndex++;
                        }

                        int rowIndex = 4;
                        foreach (DataGridViewRow row in dgvMovimientos.Rows)
                        {
                            if (row.IsNewRow) continue;

                            colIndex = 1;
                            foreach (var col in columnasVisibles)
                            {
                                object valor = row.Cells[col.Index].Value;
                                ws.Cell(rowIndex, colIndex).Value = valor != null ? valor.ToString() : string.Empty;
                                colIndex++;
                            }
                            rowIndex++;
                        }

                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Reporte de inventario en Excel generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {


            if (dgvMovimientos.Rows.Count == 0)
            {
                MessageBox.Show("No hay movimientos para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                sfd.FileName = $"Reporte_Inventario_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    QuestPDF.Settings.License = LicenseType.Community;

                    var columnasVisibles = dgvMovimientos.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    var filasDatos = dgvMovimientos.Rows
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
                                col.Item().Text("REPORTE DE MOVIMIENTOS DE INVENTARIO").FontSize(14).Bold().FontColor(QuestPDF.Helpers.Colors.Blue.Darken3);
                                col.Item().Text($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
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

                    MessageBox.Show("Reporte de inventario en PDF generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void btnSalir_Click(object sender, EventArgs e)
        {

            this.Close();

        }
    }
}
