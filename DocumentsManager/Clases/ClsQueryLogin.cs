using Npgsql;
using System.Data;


namespace DocumentsManager.Clases
{
    class ClsQueryLogin
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();

        public string Buscar(string usuId, string usuClave)
        {
            conexion.Open();
            string cadenaSql = null;
            string user = null;

            cadenaSql += "SELECT \"usuId\", \"usuNombre\" FROM \"Usuarios\" WHERE \"usuId\" = '" + usuId + "' AND \"usuClave\" = '"+ usuClave + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql), conexion);
            NpgsqlDataReader reader;
            reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = reader.GetString(0);
            }
            conexion.Close();
            return user;
        }
    }
}
