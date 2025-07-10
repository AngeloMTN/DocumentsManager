using Npgsql;
using System.Data;

namespace DocumentsManager.Clases
{
    class ClsQueryCarpetas
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public DataSet CargarNodosCarpetas(string opcion)
        {
            string cadenaSql = null;
            conexion.Open();
            cadenaSql += "SELECT \"carIdPadre\", \"carIdHijo\", \"carNombre\" ";
            cadenaSql += "FROM \"Carpetas\" ";
            if (opcion == "add")
            {
                cadenaSql += "ORDER BY \"carIdPadre\", \"carIdHijo\", \"carNombre\" ";
            }
            else
            {
                cadenaSql += "ORDER BY \"carNombre\" ";
            }
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "Nodos");
            conexion.Close();
            return ds;
        }

        public bool Insertar(string carIdPadre, string carIdHijo, string carNombre)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("INSERT INTO \"Carpetas\" VALUES('{0}', '{1}', '{2}')", new string[] { carIdPadre.Trim(), carIdHijo.Trim(), carNombre.Trim() }), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Eliminar(string carIdPadre, string carIdHijo)
        {
            conexion.Open();
            string cadenaSql = "DELETE FROM \"Carpetas\" WHERE \"carIdPadre\" = " + "'" + carIdPadre + "' AND \"carIdHijo\" = " + "'" + carIdHijo + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string carIdPadre, string carIdHijo, string carNombre)
        {
            conexion.Open();
            string cadenaSql = "UPDATE \"Carpetas\" SET \"carNombre\" = '" + carNombre.Trim() + "' WHERE \"carIdPadre\" = '" + carIdPadre.Trim() + "' AND \"carIdHijo\" = '" + carIdHijo.Trim() + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public int Relacionados(string carId)
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"carIdHijo\" FROM \"Documentos\" WHERE \"carIdHijo\" = '{0}' ";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, carId), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            int nroFilas = ds.Tables["tabla"].Rows.Count;
            conexion.Close();
            return nroFilas;
        }

        public string Secuencial(string chek)
        {
            conexion.Open();
            string secId = null;
            string cadenaSql = null;

            if (chek == "Raiz")
            {
                cadenaSql += "SELECT max(\"carIdHijo\") FROM \"Carpetas\" WHERE \"carIdPadre\" = 0";
            }
            else
            {
                cadenaSql += "SELECT max(\"carIdHijo\") FROM \"Carpetas\" WHERE \"carIdPadre\" > 0";
            }
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }

    }
}
