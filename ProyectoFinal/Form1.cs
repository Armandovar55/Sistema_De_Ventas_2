namespace ProyectoFinal
{
    public partial class FrmPrincipal : Form
    {
        private Form formularioActivo = null;





        public FrmPrincipal()
        {
            InitializeComponent();
        }



        //------



        //------




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            FrmCompras frmCompras = new FrmCompras();
            frmCompras.StartPosition = FormStartPosition.CenterScreen;
            frmCompras.Show();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnInventario_Click(object sender, EventArgs e)
        {

            FrmMovimientosInventario frm = new FrmMovimientosInventario();
            frm.Show();

        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {


            /* Esta funcion permite abrir EL formulario de usuarios Sin que 
             Quede abuierto el formulario y así no poder abrir mas formularios
            tem de seguridad
             */

            using (var frm = new FrmUsuarios())
            {
                frm.ShowDialog();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            clientes.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Categorias categorias = new Categorias();
            categorias.ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {

            Productos productos = new Productos();
            productos.ShowDialog();

        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {

            Proveedores proveedores = new Proveedores();
            proveedores.ShowDialog();

        }

        private void btnVentas_Click(object sender, EventArgs e)
        {

            FrmVentas frmVentas = new FrmVentas();
            frmVentas.ShowDialog();

        }
    }
}
