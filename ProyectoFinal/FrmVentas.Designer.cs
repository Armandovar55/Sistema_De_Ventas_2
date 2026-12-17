namespace ProyectoFinal
{
    partial class FrmVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            cboUsuario = new ComboBox();
            label3 = new Label();
            cboCliente = new ComboBox();
            label4 = new Label();
            dtpFechaVenta = new DateTimePicker();
            label5 = new Label();
            cboMetodoPago = new ComboBox();
            label6 = new Label();
            cboProducto = new ComboBox();
            label7 = new Label();
            txtCantidad = new ComboBox();
            label8 = new Label();
            txtPrecioUnitario = new ComboBox();
            label9 = new Label();
            txtSubtotalLinea = new ComboBox();
            btnAgregarProducto = new Button();
            dgvDetalleVenta = new DataGridView();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            txtSubtotal = new TextBox();
            txtDescuento = new TextBox();
            txtImpuesto = new TextBox();
            txtTotal = new TextBox();
            btnCompra = new Button();
            btnExportarFacturaExcel = new Button();
            btnExportarFacturaPDF = new Button();
            btnHistorialVentas = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(492, 9);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 0;
            label1.Text = "VENTA FLEX";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 62);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 1;
            label2.Text = "Atendido por";
            // 
            // cboUsuario
            // 
            cboUsuario.FormattingEnabled = true;
            cboUsuario.Location = new Point(130, 59);
            cboUsuario.Name = "cboUsuario";
            cboUsuario.Size = new Size(145, 23);
            cboUsuario.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 104);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 3;
            label3.Text = "Cliente";
            // 
            // cboCliente
            // 
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(130, 104);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(145, 23);
            cboCliente.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 151);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 5;
            label4.Text = "Fecha";
            // 
            // dtpFechaVenta
            // 
            dtpFechaVenta.Location = new Point(130, 145);
            dtpFechaVenta.Name = "dtpFechaVenta";
            dtpFechaVenta.Size = new Size(212, 23);
            dtpFechaVenta.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(342, 62);
            label5.Name = "label5";
            label5.Size = new Size(95, 15);
            label5.TabIndex = 7;
            label5.Text = "Metodo de Pago";
            // 
            // cboMetodoPago
            // 
            cboMetodoPago.FormattingEnabled = true;
            cboMetodoPago.Location = new Point(457, 59);
            cboMetodoPago.Name = "cboMetodoPago";
            cboMetodoPago.Size = new Size(144, 23);
            cboMetodoPago.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(399, 112);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 9;
            label6.Text = "Producto";
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(461, 109);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(195, 23);
            cboProducto.TabIndex = 10;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(399, 151);
            label7.Name = "label7";
            label7.Size = new Size(55, 15);
            label7.TabIndex = 11;
            label7.Text = "Cantidad";
            // 
            // txtCantidad
            // 
            txtCantidad.FormattingEnabled = true;
            txtCantidad.Location = new Point(471, 148);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(92, 23);
            txtCantidad.TabIndex = 12;
            txtCantidad.SelectedIndexChanged += txtCantidad_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(683, 112);
            label8.Name = "label8";
            label8.Size = new Size(81, 15);
            label8.TabIndex = 13;
            label8.Text = "Precio Unidad";
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.FormattingEnabled = true;
            txtPrecioUnitario.Location = new Point(770, 109);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(116, 23);
            txtPrecioUnitario.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(635, 156);
            label9.Name = "label9";
            label9.Size = new Size(51, 15);
            label9.TabIndex = 15;
            label9.Text = "Subtotal";
            // 
            // txtSubtotalLinea
            // 
            txtSubtotalLinea.FormattingEnabled = true;
            txtSubtotalLinea.Location = new Point(702, 153);
            txtSubtotalLinea.Name = "txtSubtotalLinea";
            txtSubtotalLinea.Size = new Size(132, 23);
            txtSubtotalLinea.TabIndex = 16;
            txtSubtotalLinea.SelectedIndexChanged += txtSubtotalLinea_SelectedIndexChanged;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Location = new Point(932, 85);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(75, 52);
            btnAgregarProducto.TabIndex = 17;
            btnAgregarProducto.Text = "Agregar";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // dgvDetalleVenta
            // 
            dgvDetalleVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVenta.Location = new Point(47, 211);
            dgvDetalleVenta.Name = "dgvDetalleVenta";
            dgvDetalleVenta.Size = new Size(805, 293);
            dgvDetalleVenta.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(966, 211);
            label10.Name = "label10";
            label10.Size = new Size(51, 15);
            label10.TabIndex = 19;
            label10.Text = "Subtotal";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(960, 302);
            label11.Name = "label11";
            label11.Size = new Size(63, 15);
            label11.TabIndex = 20;
            label11.Text = "Descuento";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(966, 385);
            label12.Name = "label12";
            label12.Size = new Size(57, 15);
            label12.TabIndex = 21;
            label12.Text = "Impuesto";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(974, 476);
            label13.Name = "label13";
            label13.Size = new Size(33, 15);
            label13.TabIndex = 22;
            label13.Text = "Total";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(932, 241);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(115, 23);
            txtSubtotal.TabIndex = 23;
            txtSubtotal.TextChanged += txtSubtotal_TextChanged;
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(932, 331);
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(115, 23);
            txtDescuento.TabIndex = 24;
            // 
            // txtImpuesto
            // 
            txtImpuesto.Location = new Point(932, 416);
            txtImpuesto.Name = "txtImpuesto";
            txtImpuesto.Size = new Size(115, 23);
            txtImpuesto.TabIndex = 25;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(932, 514);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(115, 23);
            txtTotal.TabIndex = 26;
            txtTotal.TextChanged += txtTotal_TextChanged;
            // 
            // btnCompra
            // 
            btnCompra.Location = new Point(791, 538);
            btnCompra.Name = "btnCompra";
            btnCompra.Size = new Size(95, 71);
            btnCompra.TabIndex = 27;
            btnCompra.Text = "Pagar";
            btnCompra.UseVisualStyleBackColor = true;
            btnCompra.Click += btnCompra_Click;
            // 
            // btnExportarFacturaExcel
            // 
            btnExportarFacturaExcel.Location = new Point(625, 538);
            btnExportarFacturaExcel.Name = "btnExportarFacturaExcel";
            btnExportarFacturaExcel.Size = new Size(75, 71);
            btnExportarFacturaExcel.TabIndex = 28;
            btnExportarFacturaExcel.Text = "Factura Excel";
            btnExportarFacturaExcel.UseVisualStyleBackColor = true;
            btnExportarFacturaExcel.Click += btnExportarExcel_Click;
            // 
            // btnExportarFacturaPDF
            // 
            btnExportarFacturaPDF.Location = new Point(526, 538);
            btnExportarFacturaPDF.Name = "btnExportarFacturaPDF";
            btnExportarFacturaPDF.Size = new Size(75, 71);
            btnExportarFacturaPDF.TabIndex = 29;
            btnExportarFacturaPDF.Text = "Factura PDF";
            btnExportarFacturaPDF.UseVisualStyleBackColor = true;
            btnExportarFacturaPDF.Click += btnExportarPDF_Click;
            // 
            // btnHistorialVentas
            // 
            btnHistorialVentas.Location = new Point(74, 538);
            btnHistorialVentas.Name = "btnHistorialVentas";
            btnHistorialVentas.Size = new Size(77, 71);
            btnHistorialVentas.TabIndex = 30;
            btnHistorialVentas.Text = "Historial Ventas";
            btnHistorialVentas.UseVisualStyleBackColor = true;
            btnHistorialVentas.Click += btnHistorialVentas_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(178, 538);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(74, 71);
            btnLimpiar.TabIndex = 31;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(984, 592);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(118, 32);
            btnSalir.TabIndex = 32;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1212, 663);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnHistorialVentas);
            Controls.Add(btnExportarFacturaPDF);
            Controls.Add(btnExportarFacturaExcel);
            Controls.Add(btnCompra);
            Controls.Add(txtTotal);
            Controls.Add(txtImpuesto);
            Controls.Add(txtDescuento);
            Controls.Add(txtSubtotal);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(dgvDetalleVenta);
            Controls.Add(btnAgregarProducto);
            Controls.Add(txtSubtotalLinea);
            Controls.Add(label9);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(label8);
            Controls.Add(txtCantidad);
            Controls.Add(label7);
            Controls.Add(cboProducto);
            Controls.Add(label6);
            Controls.Add(cboMetodoPago);
            Controls.Add(label5);
            Controls.Add(dtpFechaVenta);
            Controls.Add(label4);
            Controls.Add(cboCliente);
            Controls.Add(label3);
            Controls.Add(cboUsuario);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmVentas";
            Text = "FrmVentas";
            Load += FrmVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cboUsuario;
        private Label label3;
        private ComboBox cboCliente;
        private Label label4;
        private DateTimePicker dtpFechaVenta;
        private Label label5;
        private ComboBox cboMetodoPago;
        private Label label6;
        private ComboBox cboProducto;
        private Label label7;
        private ComboBox txtCantidad;
        private Label label8;
        private ComboBox txtPrecioUnitario;
        private Label label9;
        private ComboBox txtSubtotalLinea;
        private Button btnAgregarProducto;
        private DataGridView dgvDetalleVenta;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private TextBox txtSubtotal;
        private TextBox txtDescuento;
        private TextBox txtImpuesto;
        private TextBox txtTotal;
        private Button btnCompra;
        private Button btnExportarFacturaExcel;
        private Button btnExportarFacturaPDF;
        private Button btnHistorialVentas;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}