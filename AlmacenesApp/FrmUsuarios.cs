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
using Entidades;

namespace AlmacenesApp
{
    public partial class FrmUsuarios : Form
    {
        private UsuarioManejador _manejador;
        public static Usuario usuario = new Usuario
        {
            Id = 0,
            NombreUsuario = "",
            Clave = "",
            Email = ""
        }; 
        public FrmUsuarios()
        {
            InitializeComponent();
            _manejador = new UsuarioManejador();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
             Usuario nuevoUsuario = new Usuario
             {
               Id = 0,
              NombreUsuario = "",
             Clave = "",
             Email = ""
            };
            FrmDatosUsuarios fdu = new FrmDatosUsuarios(nuevoUsuario);
            fdu.ShowDialog();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string criterioBusqueda = TxtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(criterioBusqueda))
            {
                // Si el campo de búsqueda está vacío, puedes optar por mostrar todos los usuarios
                // o mostrar una advertencia. Aquí mostramos una advertencia.
                MessageBox.Show("Ingrese un nombre o parte de un nombre para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Llamar al manejador para buscar usuarios
                // Asumiendo que 'um' es tu UsuarioManejador
                DataSet dsResultado = _manejador.Buscar(criterioBusqueda);

                // 3. Mostrar el resultado en el DataGridView
                if (dsResultado != null && dsResultado.Tables.Count > 0)
                {
                    // Asigna la primera tabla del DataSet como fuente de datos del DtgDatos
                    DtgDatos.DataSource = dsResultado.Tables[0];

                    // Ajusta las columnas para que el contenido se vea completo
                    DtgDatos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
                else
                {
                    // Si no hay resultados, limpia el DataGridView y notifica
                    DtgDatos.DataSource = null;
                    MessageBox.Show("No se encontraron usuarios con ese criterio.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al buscar usuarios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (DtgDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el ID del usuario seleccionado
            int idUsuario = Convert.ToInt32(DtgDatos.SelectedRows[0].Cells["Id"].Value);
            string nombreUsuario = DtgDatos.SelectedRows[0].Cells["NombreUsuario"].Value.ToString();

            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar al usuario '{nombreUsuario}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    bool eliminado = _manejador.Eliminar(idUsuario);

                    if (eliminado)
                    {
                        MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Opcional: refrescar la lista de usuarios
                        BtnBuscar_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el usuario. Verifique que exista.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DtgDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar si el clic no es en una fila válida
            if (e.RowIndex < 0)
                return;

            // Obtener los valores de la fila seleccionada
            int id = Convert.ToInt32(DtgDatos.Rows[e.RowIndex].Cells["Id"].Value);
            string nombre = DtgDatos.Rows[e.RowIndex].Cells["NombreUsuario"].Value.ToString();
            string email = DtgDatos.Rows[e.RowIndex].Cells["Email"].Value.ToString();

            // Crear objeto usuario con los datos actuales
            Usuario usuarioSeleccionado = new Usuario
            {
                Id = id,
                NombreUsuario = nombre,
                Email = email,
                Clave = "" // Puedes dejarlo vacío o manejarlo desde la BD si lo deseas
            };

            // Abrir el formulario de edición
            FrmDatosUsuarios frm = new FrmDatosUsuarios(usuarioSeleccionado);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Si guardó cambios, refrescar la lista
                BtnBuscar_Click(null, null);
            }
        }
    }
}
