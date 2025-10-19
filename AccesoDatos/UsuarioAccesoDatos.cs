using Entidades;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace AccesoDatos
{
    public class UsuarioAccesoDatos
    {
        public DataTable ValidarCredenciales(string nombreUsuario, string clave)
        {
            using (MySqlConnection con = Conexion.ObtenerConexion())
            {
                string query = @"SELECT
                                    u.Id AS ID_Usuario,
                                    u.NombreUsuario,
                                    u.Email,
                                    m.nombre AS Nombre_Modulo,
                                    up.permiso_escritura AS Permiso_Escritura,
                                    up.permiso_leer_abrir AS Permiso_Leer_Abrir
                                FROM usuarios u
                                JOIN usuarios_permisos up ON u.Id = up.usuario_id
                                JOIN modulos m ON up.modulo_id = m.id
                                WHERE u.NombreUsuario = @usuario AND u.Clave = @clave
                                ORDER BY u.NombreUsuario, m.nombre;";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataSet BuscarUsuarios(string criterio)
        {
            string query = $"SELECT Id, NombreUsuario, Email FROM usuarios WHERE NombreUsuario LIKE '%{criterio}%' ORDER BY NombreUsuario;";

            using (MySqlConnection con = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, con);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();

                da.Fill(ds, "usuarios");

                return ds;
            }
        }

        public int InsertarUsuario(Usuario usuario)
        {
            string query = @"INSERT INTO usuarios (NombreUsuario, Clave, Email) 
                     VALUES (@nombreUsuario, @clave, @email);
                     SELECT LAST_INSERT_ID();"; // Obtiene el ID generado

            using (MySqlConnection con = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombreUsuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@clave", usuario.Clave);
                cmd.Parameters.AddWithValue("@email", usuario.Email);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public bool EliminarUsuario(int idUsuario)
        {
            string query = "DELETE FROM usuarios WHERE Id = @id;";

            using (MySqlConnection con = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idUsuario);

                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }
        public bool ActualizarUsuario(Usuario usuario)
        {
            string query = @"UPDATE usuarios 
                     SET NombreUsuario = @nombreUsuario, 
                         Clave = @clave, 
                         Email = @correo 
                     WHERE Id = @id;";

            using (MySqlConnection con = Conexion.ObtenerConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombreUsuario", usuario.NombreUsuario);
                cmd.Parameters.AddWithValue("@clave", usuario.Clave);
                cmd.Parameters.AddWithValue("@correo", usuario.Email);
                cmd.Parameters.AddWithValue("@id", usuario.Id);

                int filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas > 0;
            }
        }

    }
}
