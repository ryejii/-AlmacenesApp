using Entidades;
using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlmacenesApp
{
    public partial class FrmDatosUsuarios : Form
    {
        private UsuarioManejador _usuarioManejador;
        private Usuario _usuarioActual;
       

        public FrmDatosUsuarios(Usuario usuario)
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
            _usuarioActual = usuario;
            this.Load += FrmDatosUsuarios_Load;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                _usuarioActual.NombreUsuario = TxtNombre.Text.Trim();
                _usuarioActual.Clave = TxtClave.Text;
                _usuarioActual.Email = TxtEmail.Text.Trim();

                if (string.IsNullOrWhiteSpace(_usuarioActual.NombreUsuario) || string.IsNullOrWhiteSpace(_usuarioActual.Clave))
                {
                    MessageBox.Show("El nombre de usuario y la clave son obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _usuarioManejador.Guardar(_usuarioActual);

                MessageBox.Show("Usuario guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmDatosUsuarios_Load(object sender, EventArgs e)
        {
            if (_usuarioActual != null && _usuarioActual.Id > 0)
            {
                // Cargar datos en los TextBox
                TxtNombre.Text = _usuarioActual.NombreUsuario;
                TxtEmail.Text = _usuarioActual.Email;
                TxtClave.Text = _usuarioActual.Clave; // si decides mostrarla
            }
        }
    }
}
