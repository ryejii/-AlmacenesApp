using MySql.Data.MySqlClient;

namespace AccesoDatos
{
    public class Conexion
    {
        private static readonly string _connectionString ="Server=localhost;Database=almacen3;Uid=root;Pwd=12345;Port=3306;";

        public static MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(_connectionString);
            conexion.Open();
            return conexion;
        }
    }
}

