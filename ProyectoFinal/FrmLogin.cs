using ProyectoFinal.DAO;
using ProyectoFinal.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
        }


        //----------

        private UsuarioDTO AutenticarUsuario()
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Ingrese su usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            try
            {
                UsuarioDTO usuarioValidado = usuarioDAO.ValidarLogin(usuario, contrasena);

                if (usuarioValidado == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos, o usuario inactivo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                    return null;
                }

                return usuarioValidado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar el acceso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }


        // ---------

        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();
        private void btnIngresar_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Ingrese su usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UsuarioDTO usuarioValidado = usuarioDAO.ValidarLogin(txtUsuario.Text, txtContrasena.Text);

            if (usuarioValidado == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos, o usuario inactivo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Bienvenido/a {usuarioValidado.Nombre} {usuarioValidado.Apellido} ({usuarioValidado.NombreRol}).", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            using (var menu = new FrmPrincipal()) // Cambia FrmPrincipal por el nombre de tu menú principal
            {
                menu.ShowDialog();
            }
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {


            using (var frm = new FrmUsuarios())
            {
                frm.ShowDialog();
            }
        }
    }
}
