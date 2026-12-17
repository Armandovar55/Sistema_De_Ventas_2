namespace ProyectoFinal
{
    partial class FrmMovimientosInventario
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
            cboFiltroProducto = new ComboBox();
            label3 = new Label();
            cboTipoMovimiento = new ComboBox();
            label4 = new Label();
            dtpHasta = new DateTimePicker();
            btnFiltrar = new Button();
            btnLimpiar = new Button();
            btnExportarExcel = new Button();
            btnExportarPDF = new Button();
            dgvMovimientos = new DataGridView();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 75);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 0;
            label1.Text = "Filtrar Por Producto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(366, 24);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 1;
            label2.Text = "INVENTARIO";
            label2.Click += label2_Click;
            // 
            // cboFiltroProducto
            // 
            cboFiltroProducto.FormattingEnabled = true;
            cboFiltroProducto.Location = new Point(26, 104);
            cboFiltroProducto.Name = "cboFiltroProducto";
            cboFiltroProducto.Size = new Size(121, 23);
            cboFiltroProducto.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(276, 75);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 3;
            label3.Text = "Movimiento";
            // 
            // cboTipoMovimiento
            // 
            cboTipoMovimiento.FormattingEnabled = true;
            cboTipoMovimiento.Location = new Point(248, 104);
            cboTipoMovimiento.Name = "cboTipoMovimiento";
            cboTipoMovimiento.Size = new Size(121, 23);
            cboTipoMovimiento.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(522, 75);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 5;
            label4.Text = "Fecha";
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(437, 104);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(200, 23);
            dtpHasta.TabIndex = 6;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(757, 145);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(75, 23);
            btnFiltrar.TabIndex = 7;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(757, 222);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 27);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Location = new Point(757, 285);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(75, 63);
            btnExportarExcel.TabIndex = 9;
            btnExportarExcel.Text = "Reporte Inventario Excel";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnExportarPDF
            // 
            btnExportarPDF.Location = new Point(757, 388);
            btnExportarPDF.Name = "btnExportarPDF";
            btnExportarPDF.Size = new Size(75, 66);
            btnExportarPDF.TabIndex = 10;
            btnExportarPDF.Text = "Reporte Inventario PDF";
            btnExportarPDF.UseVisualStyleBackColor = true;
            btnExportarPDF.Click += btnExportarPDF_Click;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(12, 208);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.Size = new Size(662, 326);
            dgvMovimientos.TabIndex = 11;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(757, 511);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmMovimientosInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(909, 568);
            Controls.Add(btnSalir);
            Controls.Add(dgvMovimientos);
            Controls.Add(btnExportarPDF);
            Controls.Add(btnExportarExcel);
            Controls.Add(btnLimpiar);
            Controls.Add(btnFiltrar);
            Controls.Add(dtpHasta);
            Controls.Add(label4);
            Controls.Add(cboTipoMovimiento);
            Controls.Add(label3);
            Controls.Add(cboFiltroProducto);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmMovimientosInventario";
            Text = "FrmMovimientosInventario";
            Load += FrmMovimientosInventario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cboFiltroProducto;
        private Label label3;
        private ComboBox cboTipoMovimiento;
        private Label label4;
        private DateTimePicker dtpHasta;
        private Button btnFiltrar;
        private Button btnLimpiar;
        private Button btnExportarExcel;
        private Button btnExportarPDF;
        private DataGridView dgvMovimientos;
        private Button btnSalir;
    }
}