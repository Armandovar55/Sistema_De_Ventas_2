namespace ProyectoFinal
{
    partial class FrmUsuarios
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
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            chkEstado = new CheckBox();
            dgvUsuarios = new DataGridView();
            txtIdUsuario = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtUsuario = new TextBox();
            txtCorreo = new TextBox();
            txtContrasena = new TextBox();
            cboRol = new ComboBox();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            btnActualizar = new Button();
            btnExportarJson = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(520, 19);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 115);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 169);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 2;
            label3.Text = "Apellido";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(380, 51);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 4;
            label5.Text = "Usuario ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(380, 115);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 5;
            label6.Text = "Correo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(371, 169);
            label7.Name = "label7";
            label7.Size = new Size(71, 15);
            label7.TabIndex = 6;
            label7.Text = "Comtraseña";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(733, 51);
            label8.Name = "label8";
            label8.Size = new Size(24, 15);
            label8.TabIndex = 7;
            label8.Text = "Rol";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(724, 120);
            label9.Name = "label9";
            label9.Size = new Size(42, 15);
            label9.TabIndex = 8;
            label9.Text = "Estado";
            label9.Click += label9_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(47, 54);
            label10.Name = "label10";
            label10.Size = new Size(61, 15);
            label10.TabIndex = 9;
            label10.Text = "ID Usuario";
            // 
            // chkEstado
            // 
            chkEstado.AutoSize = true;
            chkEstado.Location = new Point(778, 120);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(60, 19);
            chkEstado.TabIndex = 10;
            chkEstado.Text = "Activo";
            chkEstado.UseVisualStyleBackColor = true;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(24, 276);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Size = new Size(691, 227);
            dgvUsuarios.TabIndex = 11;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellClick;
            // 
            // txtIdUsuario
            // 
            txtIdUsuario.Location = new Point(123, 51);
            txtIdUsuario.Name = "txtIdUsuario";
            txtIdUsuario.Size = new Size(190, 23);
            txtIdUsuario.TabIndex = 12;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(123, 112);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(190, 23);
            txtNombre.TabIndex = 13;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(123, 166);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(190, 23);
            txtApellido.TabIndex = 14;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(444, 52);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(184, 23);
            txtUsuario.TabIndex = 15;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(443, 112);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(184, 23);
            txtCorreo.TabIndex = 16;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(448, 169);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(179, 23);
            txtContrasena.TabIndex = 17;
            // 
            // cboRol
            // 
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(778, 48);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(173, 23);
            cboRol.TabIndex = 18;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(816, 242);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 57);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar Nuevo";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(816, 395);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 51);
            btnLimpiar.TabIndex = 21;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(816, 504);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 43);
            btnSalir.TabIndex = 22;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(816, 315);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 58);
            btnActualizar.TabIndex = 23;
            btnActualizar.Text = "Actualizar ";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnExportarJson
            // 
            btnExportarJson.Location = new Point(532, 527);
            btnExportarJson.Name = "btnExportarJson";
            btnExportarJson.Size = new Size(75, 50);
            btnExportarJson.TabIndex = 24;
            btnExportarJson.Text = "Exportar Json";
            btnExportarJson.UseVisualStyleBackColor = true;
            btnExportarJson.Click += btnExportarJson_Click;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1038, 601);
            Controls.Add(btnExportarJson);
            Controls.Add(btnActualizar);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(cboRol);
            Controls.Add(txtContrasena);
            Controls.Add(txtCorreo);
            Controls.Add(txtUsuario);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtIdUsuario);
            Controls.Add(dgvUsuarios);
            Controls.Add(chkEstado);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUsuarios";
            Text = "FrmUsuarios";
            Load += FrmUsuarios_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private CheckBox chkEstado;
        private DataGridView dgvUsuarios;
        private TextBox txtIdUsuario;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtUsuario;
        private TextBox txtCorreo;
        private TextBox txtContrasena;
        private ComboBox cboRol;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnSalir;
        private Button btnActualizar;
        private Button btnExportarJson;
    }
}