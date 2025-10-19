using LogicaNegocio;
using System;
using System.Windows.Forms;

namespace AlmacenesApp
{
    public partial class frmLogin : Form
    {
        private UsuarioManejador _usuarioManejador = new UsuarioManejador();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            var resultado = _usuarioManejador.ValidarLogin(txtUsuario.Text, txtPassword.Text);

            if (resultado.EsValido)
            {
                FrmMenuPrincipal menu = new FrmMenuPrincipal(resultado.UsuarioEncontrado);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
