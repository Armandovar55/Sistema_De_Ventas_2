namespace ProyectoFinal
{
    partial class Proveedores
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
            btnRegresar = new Button();
            btnConsultar = new Button();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            btnDesactivar = new Button();
            btnModificar = new Button();
            btnRegistrar = new Button();
            dgvProveedores = new DataGridView();
            chkEstado = new CheckBox();
            txtBuscar = new TextBox();
            txtDireccion = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            txtNombreContacto = new TextBox();
            txtNombreEmpresa = new TextBox();
            lblBuscar = new Label();
            lblDireccion = new Label();
            lblCorreo = new Label();
            lblTelefono = new Label();
            lblNombreContacto = new Label();
            lblNombreEmpresa = new Label();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).BeginInit();
            SuspendLayout();
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(790, 535);
            btnRegresar.Margin = new Padding(3, 2, 3, 2);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(82, 22);
            btnRegresar.TabIndex = 43;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(507, 313);
            btnConsultar.Margin = new Padding(3, 2, 3, 2);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(98, 22);
            btnConsultar.TabIndex = 42;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(366, 313);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(106, 22);
            btnBuscar.TabIndex = 41;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(790, 221);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(82, 22);
            btnLimpiar.TabIndex = 40;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Location = new Point(790, 149);
            btnDesactivar.Margin = new Padding(3, 2, 3, 2);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(82, 22);
            btnDesactivar.TabIndex = 39;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(790, 83);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(82, 22);
            btnModificar.TabIndex = 38;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(790, 12);
            btnRegistrar.Margin = new Padding(3, 2, 3, 2);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(82, 22);
            btnRegistrar.TabIndex = 37;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // dgvProveedores
            // 
            dgvProveedores.AllowUserToAddRows = false;
            dgvProveedores.AllowUserToDeleteRows = false;
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProveedores.Location = new Point(99, 351);
            dgvProveedores.Margin = new Padding(3, 2, 3, 2);
            dgvProveedores.MultiSelect = false;
            dgvProveedores.Name = "dgvProveedores";
            dgvProveedores.ReadOnly = true;
            dgvProveedores.RowHeadersWidth = 51;
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProveedores.Size = new Size(685, 206);
            dgvProveedores.TabIndex = 36;
            // 
            // chkEstado
            // 
            chkEstado.AutoSize = true;
            chkEstado.Checked = true;
            chkEstado.CheckState = CheckState.Checked;
            chkEstado.Location = new Point(98, 237);
            chkEstado.Margin = new Padding(3, 2, 3, 2);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(60, 19);
            chkEstado.TabIndex = 35;
            chkEstado.Text = "Activo";
            chkEstado.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(194, 313);
            txtBuscar.Margin = new Padding(3, 2, 3, 2);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(110, 23);
            txtBuscar.TabIndex = 34;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(385, 190);
            txtDireccion.Margin = new Padding(3, 2, 3, 2);
            txtDireccion.MaxLength = 250;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(140, 23);
            txtDireccion.TabIndex = 33;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(385, 155);
            txtCorreo.Margin = new Padding(3, 2, 3, 2);
            txtCorreo.MaxLength = 250;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(140, 23);
            txtCorreo.TabIndex = 32;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(385, 121);
            txtTelefono.Margin = new Padding(3, 2, 3, 2);
            txtTelefono.MaxLength = 250;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(140, 23);
            txtTelefono.TabIndex = 31;
            // 
            // txtNombreContacto
            // 
            txtNombreContacto.Location = new Point(385, 89);
            txtNombreContacto.Margin = new Padding(3, 2, 3, 2);
            txtNombreContacto.MaxLength = 250;
            txtNombreContacto.Name = "txtNombreContacto";
            txtNombreContacto.Size = new Size(140, 23);
            txtNombreContacto.TabIndex = 30;
            // 
            // txtNombreEmpresa
            // 
            txtNombreEmpresa.Location = new Point(385, 53);
            txtNombreEmpresa.Margin = new Padding(3, 2, 3, 2);
            txtNombreEmpresa.MaxLength = 250;
            txtNombreEmpresa.Name = "txtNombreEmpresa";
            txtNombreEmpresa.Size = new Size(140, 23);
            txtNombreEmpresa.TabIndex = 29;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(99, 313);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(55, 15);
            lblBuscar.TabIndex = 28;
            lblBuscar.Text = "Empresa:";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(98, 190);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(60, 15);
            lblDireccion.TabIndex = 27;
            lblDireccion.Text = "Direccion:";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(98, 155);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(46, 15);
            lblCorreo.TabIndex = 26;
            lblCorreo.Text = "Correo:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(98, 121);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 25;
            lblTelefono.Text = "Telefono:";
            // 
            // lblNombreContacto
            // 
            lblNombreContacto.AutoSize = true;
            lblNombreContacto.Location = new Point(98, 89);
            lblNombreContacto.Name = "lblNombreContacto";
            lblNombreContacto.Size = new Size(120, 15);
            lblNombreContacto.TabIndex = 24;
            lblNombreContacto.Text = "Nombre de contacto:";
            // 
            // lblNombreEmpresa
            // 
            lblNombreEmpresa.AutoSize = true;
            lblNombreEmpresa.Location = new Point(98, 59);
            lblNombreEmpresa.Name = "lblNombreEmpresa";
            lblNombreEmpresa.Size = new Size(118, 15);
            lblNombreEmpresa.TabIndex = 23;
            lblNombreEmpresa.Text = "Nombre de empresa:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.ForeColor = SystemColors.HotTrack;
            lblTitulo.Location = new Point(385, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(131, 15);
            lblTitulo.TabIndex = 22;
            lblTitulo.Text = "Gestion de proveedores";
            // 
            // Proveedores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 568);
            Controls.Add(btnRegresar);
            Controls.Add(btnConsultar);
            Controls.Add(btnBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnDesactivar);
            Controls.Add(btnModificar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvProveedores);
            Controls.Add(chkEstado);
            Controls.Add(txtBuscar);
            Controls.Add(txtDireccion);
            Controls.Add(txtCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(txtNombreContacto);
            Controls.Add(txtNombreEmpresa);
            Controls.Add(lblBuscar);
            Controls.Add(lblDireccion);
            Controls.Add(lblCorreo);
            Controls.Add(lblTelefono);
            Controls.Add(lblNombreContacto);
            Controls.Add(lblNombreEmpresa);
            Controls.Add(lblTitulo);
            Name = "Proveedores";
            Text = "Proveedores";
            Load += Proveedores_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegresar;
        private Button btnConsultar;
        private Button btnBuscar;
        private Button btnLimpiar;
        private Button btnDesactivar;
        private Button btnModificar;
        private Button btnRegistrar;
        private DataGridView dgvProveedores;
        private CheckBox chkEstado;
        private TextBox txtBuscar;
        private TextBox txtDireccion;
        private TextBox txtCorreo;
        private TextBox txtTelefono;
        private TextBox txtNombreContacto;
        private TextBox txtNombreEmpresa;
        private Label lblBuscar;
        private Label lblDireccion;
        private Label lblCorreo;
        private Label lblTelefono;
        private Label lblNombreContacto;
        private Label lblNombreEmpresa;
        private Label lblTitulo;
    }
}