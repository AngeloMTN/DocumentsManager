using Npgsql;
using System.Data;


namespace DocumentsManager.Clases
{
    class ClsQueryCodigoCuentas
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public DataTable MostrarDatos()
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"cctId\" AS Id, \"cctNombre\" AS Nombre ";
            cadenaSql += "FROM \"CodigoCuentas\" ";
            cadenaSql += "ORDER BY \"cctNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public DataTable Buscar(string nombre)
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"cctId\" AS Id, \"cctNombre\" AS Nombre ";
            cadenaSql += "FROM \"CodigoCuentas\" ";
            if (nombre != "")
            {
                cadenaSql += "WHERE \"cctNombre\" ILIKE '%{0}%' ";
            }
            cadenaSql += "ORDER BY \"cctNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, nombre), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }
        
        public string SecuenciaId()
        {
            conexion.Open();
            string secId = null;
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"cctId\") FROM \"CodigoCuentas\" "), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }
        
        public bool Insertar(string cctId, string cctNombre)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("INSERT INTO \"CodigoCuentas\" VALUES('{0}', '{1}')", new string[] { cctId.Trim(), cctNombre.Trim() }), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Eliminar(string cctId)
        {
            conexion.Open();
            string cadenaSql = "DELETE FROM \"CodigoCuentas\" WHERE \"cctId\" = '" + cctId + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string cctCodigo, string cctNombre)
        {
            conexion.Open();
            string cadenaSql = "UPDATE \"CodigoCuentas\" SET \"cctNombre\" = '" + cctNombre.Trim() + "' WHERE \"cctId\" = '" + cctCodigo.Trim() + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }
    }
}
