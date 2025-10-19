using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace LogicaNegocio
{
    public class UsuarioManejador
    {
        private UsuarioAccesoDatos _usuarioAccesoDatos = new UsuarioAccesoDatos();
        public DataSet Buscar(string criterio)
        {
            return _usuarioAccesoDatos.BuscarUsuarios(criterio);
        }
        public (bool EsValido, string Mensaje, Usuario UsuarioEncontrado) ValidarLogin(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                return (false, "Por favor, ingrese el nombre de usuario y la contraseña.", null);

            DataTable dt = _usuarioAccesoDatos.ValidarCredenciales(usuario, clave);

            if (dt.Rows.Count == 0)
                return (false, "Credenciales incorrectas. Verifique el usuario o la contraseña.", null);

            Usuario user = new Usuario
            {
                Id = Convert.ToInt32(dt.Rows[0]["ID_Usuario"]),
                NombreUsuario = dt.Rows[0]["NombreUsuario"].ToString(),
                Email = dt.Rows[0]["Email"].ToString()
            };

            foreach (DataRow row in dt.Rows)
            {
                Permisos p = new Permisos
                {
                    NombreModulo = row["Nombre_Modulo"].ToString(),
                    PermisoEscritura = Convert.ToBoolean(row["Permiso_Escritura"]),
                    PermisoLeerAbrir = Convert.ToBoolean(row["Permiso_Leer_Abrir"])
                };
                user.Permisos.Add(p);
            }

            return (true, "Inicio de sesión exitoso.", user);
        }
        public void Guardar(Usuario usuario)
        {
            if (usuario.Id == 0)
                _usuarioAccesoDatos.InsertarUsuario(usuario);
            else
                _usuarioAccesoDatos.ActualizarUsuario(usuario);
        }

        public bool Eliminar(int idUsuario)
        {
            return _usuarioAccesoDatos.EliminarUsuario(idUsuario);
        }

    }
}

