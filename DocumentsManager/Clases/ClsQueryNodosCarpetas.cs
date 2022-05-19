using Npgsql;
using System;
using System.Data;


namespace DocumentsManager.Clases
{
    class ClsQueryNodosCarpetas
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public DataSet CargarNodosCarpetas()
        {
            string cadenaSql = null;
            conexion.Open();
            cadenaSql += "SELECT \"nodIdPadre\", \"nodIdHijo\", \"nodNombre\" ";
            cadenaSql += "FROM \"Nodos\" ";
            cadenaSql += "ORDER BY \"nodNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "Nodos");
            conexion.Close();
            return ds;
        }
    }
}
