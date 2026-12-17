namespace ProyectoFinal
{
    partial class FrmCompras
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
            dgvCompras = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            txtIdCompra = new TextBox();
            txtNumeroCompra = new TextBox();
            txtFechaCompra = new TextBox();
            txtSubtotal = new TextBox();
            txtImpuesto = new TextBox();
            txtTotal = new TextBox();
            txtIdProducto = new TextBox();
            txtCantidad = new TextBox();
            cboProveedor = new ComboBox();
            cboUsuario = new ComboBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            btnExportarExcel = new Button();
            btnExportarPDF = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCompras).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(287, 19);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "COMPRAS";
            // 
            // dgvCompras
            // 
            dgvCompras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCompras.Location = new Point(27, 276);
            dgvCompras.Name = "dgvCompras";
            dgvCompras.Size = new Size(719, 264);
            dgvCompras.TabIndex = 1;
            dgvCompras.CellClick += dgvCompras_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 72);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 2;
            label2.Text = "ID Compra";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(165, 72);
            label3.Name = "label3";
            label3.Size = new Size(113, 15);
            label3.TabIndex = 3;
            label3.Text = "Numero de Compra";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(346, 72);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(375, 72);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 5;
            label5.Text = "Fecha ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(548, 72);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 6;
            label6.Text = "Proveedor";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(758, 72);
            label7.Name = "label7";
            label7.Size = new Size(73, 15);
            label7.TabIndex = 7;
            label7.Text = "Colaborador";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(55, 175);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 8;
            label8.Text = "Subtotal";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(174, 175);
            label9.Name = "label9";
            label9.Size = new Size(57, 15);
            label9.TabIndex = 9;
            label9.Text = "Impuesto";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(361, 175);
            label10.Name = "label10";
            label10.Size = new Size(33, 15);
            label10.TabIndex = 10;
            label10.Text = "Total";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(565, 175);
            label11.Name = "label11";
            label11.Size = new Size(56, 15);
            label11.TabIndex = 11;
            label11.Text = "Producto";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(776, 175);
            label12.Name = "label12";
            label12.Size = new Size(55, 15);
            label12.TabIndex = 12;
            label12.Text = "Cantidad";
            // 
            // txtIdCompra
            // 
            txtIdCompra.Location = new Point(27, 99);
            txtIdCompra.Name = "txtIdCompra";
            txtIdCompra.Size = new Size(100, 23);
            txtIdCompra.TabIndex = 13;
            // 
            // txtNumeroCompra
            // 
            txtNumeroCompra.Location = new Point(178, 99);
            txtNumeroCompra.Name = "txtNumeroCompra";
            txtNumeroCompra.Size = new Size(100, 23);
            txtNumeroCompra.TabIndex = 14;
            // 
            // txtFechaCompra
            // 
            txtFechaCompra.Location = new Point(334, 99);
            txtFechaCompra.Name = "txtFechaCompra";
            txtFechaCompra.Size = new Size(118, 23);
            txtFechaCompra.TabIndex = 15;
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(27, 211);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(100, 23);
            txtSubtotal.TabIndex = 16;
            // 
            // txtImpuesto
            // 
            txtImpuesto.Location = new Point(151, 211);
            txtImpuesto.Name = "txtImpuesto";
            txtImpuesto.Size = new Size(100, 23);
            txtImpuesto.TabIndex = 17;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(316, 211);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(136, 23);
            txtTotal.TabIndex = 18;
            // 
            // txtIdProducto
            // 
            txtIdProducto.Location = new Point(495, 211);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.Size = new Size(195, 23);
            txtIdProducto.TabIndex = 19;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(737, 211);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(129, 23);
            txtCantidad.TabIndex = 20;
            // 
            // cboProveedor
            // 
            cboProveedor.FormattingEnabled = true;
            cboProveedor.Location = new Point(514, 99);
            cboProveedor.Name = "cboProveedor";
            cboProveedor.Size = new Size(121, 23);
            cboProveedor.TabIndex = 21;
            // 
            // cboUsuario
            // 
            cboUsuario.FormattingEnabled = true;
            cboUsuario.Location = new Point(710, 99);
            cboUsuario.Name = "cboUsuario";
            cboUsuario.Size = new Size(156, 23);
            cboUsuario.TabIndex = 22;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(821, 289);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(80, 58);
            btnAgregar.TabIndex = 23;
            btnAgregar.Text = "Agregar Compra";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(821, 367);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(80, 63);
            btnModificar.TabIndex = 24;
            btnModificar.Text = "Modificar Compra";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(821, 453);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(80, 46);
            btnLimpiar.TabIndex = 25;
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(821, 517);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(80, 23);
            btnSalir.TabIndex = 26;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Location = new Point(101, 556);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(117, 23);
            btnExportarExcel.TabIndex = 27;
            btnExportarExcel.Text = "Reporte en Excel";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnExportarPDF
            // 
            btnExportarPDF.Location = new Point(548, 556);
            btnExportarPDF.Name = "btnExportarPDF";
            btnExportarPDF.Size = new Size(121, 23);
            btnExportarPDF.TabIndex = 28;
            btnExportarPDF.Text = "Reporte en PDF";
            btnExportarPDF.UseVisualStyleBackColor = true;
            btnExportarPDF.Click += btnExportarPDF_Click;
            // 
            // FrmCompras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 600);
            Controls.Add(btnExportarPDF);
            Controls.Add(btnExportarExcel);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(cboUsuario);
            Controls.Add(cboProveedor);
            Controls.Add(txtCantidad);
            Controls.Add(txtIdProducto);
            Controls.Add(txtTotal);
            Controls.Add(txtImpuesto);
            Controls.Add(txtSubtotal);
            Controls.Add(txtFechaCompra);
            Controls.Add(txtNumeroCompra);
            Controls.Add(txtIdCompra);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvCompras);
            Controls.Add(label1);
            Name = "FrmCompras";
            Text = " ";
            Load += FrmCompras_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCompras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvCompras;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox txtIdCompra;
        private TextBox txtNumeroCompra;
        private TextBox txtFechaCompra;
        private TextBox txtSubtotal;
        private TextBox txtImpuesto;
        private TextBox txtTotal;
        private TextBox txtIdProducto;
        private TextBox txtCantidad;
        private ComboBox cboProveedor;
        private ComboBox cboUsuario;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnLimpiar;
        private Button btnSalir;
        private Button btnExportarExcel;
        private Button btnExportarPDF;
    }
}