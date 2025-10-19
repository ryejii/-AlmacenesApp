using Entidades;
using System;
using System.Windows.Forms;

namespace AlmacenesApp
{
    public partial class FrmMenuPrincipal : Form
    {
        private Usuario _usuario;

        public FrmMenuPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;
        }

      
       
        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Entró a Productos");
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Entró a Usuarios");
            FrmUsuarios frmUsuarios = new FrmUsuarios();
            frmUsuarios.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Saliendo del sistema...");
            Application.Exit();
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {

            lblUsuario.Text = _usuario.NombreUsuario;
            salirToolStripMenuItem.Enabled = true;
            salirToolStripMenuItem.Visible = true;

            Console.WriteLine("Estado de salir al final del Load: " + salirToolStripMenuItem.Enabled);

            if (_usuario.NombreUsuario.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                productosToolStripMenuItem.Enabled = true;
                usuariosToolStripMenuItem.Enabled = true;
            }

            foreach (var permiso in _usuario.Permisos)
            {
                if (permiso.NombreModulo.Equals("productos", StringComparison.OrdinalIgnoreCase))
                    productosToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;

                if (permiso.NombreModulo.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                    usuariosToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
            }
        }
    }
}
