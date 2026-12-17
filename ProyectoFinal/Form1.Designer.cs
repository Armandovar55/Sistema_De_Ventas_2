namespace ProyectoFinal
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            btnCompras = new Button();
            btnVentas = new Button();
            btnInventario = new Button();
            btnUsuario = new Button();
            btnProductos = new Button();
            btnProveedores = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(345, 51);
            label1.Name = "label1";
            label1.Size = new Size(129, 15);
            label1.TabIndex = 0;
            label1.Text = "SISTEMA - VENTA FLEX";
            label1.Click += label1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Control;
            button2.Location = new Point(140, 179);
            button2.Name = "button2";
            button2.Size = new Size(164, 23);
            button2.TabIndex = 2;
            button2.Text = "Clientes";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Control;
            button3.Location = new Point(140, 246);
            button3.Name = "button3";
            button3.Size = new Size(164, 23);
            button3.TabIndex = 3;
            button3.Text = "Categorías";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // btnCompras
            // 
            btnCompras.BackColor = SystemColors.Control;
            btnCompras.Location = new Point(510, 179);
            btnCompras.Name = "btnCompras";
            btnCompras.Size = new Size(163, 23);
            btnCompras.TabIndex = 9;
            btnCompras.Text = "Compras";
            btnCompras.UseVisualStyleBackColor = false;
            btnCompras.Click += btnCompras_Click;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(510, 317);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(164, 23);
            btnVentas.TabIndex = 10;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnInventario
            // 
            btnInventario.BackColor = SystemColors.Control;
            btnInventario.Location = new Point(510, 246);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(163, 23);
            btnInventario.TabIndex = 11;
            btnInventario.Text = "Inventario";
            btnInventario.UseVisualStyleBackColor = false;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnUsuario
            // 
            btnUsuario.BackColor = SystemColors.Control;
            btnUsuario.Location = new Point(140, 120);
            btnUsuario.Name = "btnUsuario";
            btnUsuario.Size = new Size(164, 23);
            btnUsuario.TabIndex = 12;
            btnUsuario.Text = "Usuario - Empleado";
            btnUsuario.UseVisualStyleBackColor = false;
            btnUsuario.Click += btnUsuario_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = SystemColors.Control;
            btnProductos.Location = new Point(140, 317);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(164, 23);
            btnProductos.TabIndex = 13;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnProveedores
            // 
            btnProveedores.BackColor = SystemColors.Control;
            btnProveedores.Location = new Point(515, 120);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(158, 23);
            btnProveedores.TabIndex = 14;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = false;
            btnProveedores.Click += btnProveedores_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(895, 514);
            Controls.Add(btnProveedores);
            Controls.Add(btnProductos);
            Controls.Add(btnUsuario);
            Controls.Add(btnInventario);
            Controls.Add(btnVentas);
            Controls.Add(btnCompras);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Name = "FrmPrincipal";
            Text = "Form1";
            Load += FrmPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button2;
        private Button button3;
        private Button btnCompras;
        private Button btnVentas;
        private Button btnInventario;
        private Button btnUsuario;
        private Button btnProductos;
        private Button btnProveedores;
    }
}
