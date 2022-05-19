using Npgsql;
using System;
using System.Data;

namespace DocumentsManager.Clases
{
    class ClsQueryEmpleados
    {
        string cadenaSql;
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public DataTable MostrarDatos()
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"eplId\" AS EmpId, \"eplCedula\" AS Cedula, \"eplNombre\" AS NombreDelEmpleado, \"eplFechaEntrada\" AS FechaEntrada, \"eplEstado\" AS Estado ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "ORDER BY \"eplNombre\" ";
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
            cadenaSql += "SELECT \"eplId\" AS EmpId, \"eplCedula\" AS Cedula, \"eplNombre\" AS NombreDelEmpleado, \"eplFechaEntrada\" AS FechaEntrada, \"eplEstado\" AS Estado ";
            cadenaSql += "FROM \"Empleados\" ";
            if (nombre != "")
            {
                cadenaSql += "WHERE \"eplNombre\" ILIKE '%{0}%' ";
            }
            cadenaSql += "ORDER BY \"eplNombre\" ";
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
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"eplId\") FROM \"Empleados\" "), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }

        public bool Insertar(string empId, string empCedula, string empNombre, string empFechaEntrada, string empEstado)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "INSERT INTO \"Empleados\" (";
            cadenaSql += "\"eplId\", ";
            cadenaSql += "\"eplCedula\", ";
            cadenaSql += "\"eplNombre\", ";
            cadenaSql += "\"eplFechaEntrada\", ";
            cadenaSql += "\"eplEstado\" ";
            cadenaSql += ")";
            cadenaSql += "VALUES('";
            cadenaSql += empId + "', '";
            cadenaSql += empCedula + "', '";
            cadenaSql += empNombre + "', '";
            cadenaSql += empFechaEntrada.ToString() + "', '";
            cadenaSql += empEstado + "')";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Eliminar(string empId)
        {
            conexion.Open();
            string cadenaSql = "DELETE FROM \"Empleados\" WHERE \"eplId\" = " + empId;
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string empId, string empCedula, string empNombre, DateTime empFechaEntrada, string empEstado)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "UPDATE \"Empleados\" SET ";
            cadenaSql += "\"eplCedula\" = '" + empCedula + "', ";
            cadenaSql += "\"eplNombre\" = '" + empNombre + "', ";
            cadenaSql += "\"eplFechaEntrada\" = '" + empFechaEntrada.ToString() + "', ";
            cadenaSql += "\"eplEstado\" = '" + empEstado + "' ";
            cadenaSql += "WHERE \"eplId\" = '" + empId + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public int ValidarRelacionados(string empCedula)
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"preCedula\" FROM \"PrestamosEmpleados\" WHERE \"preCedula\" = '{0}' ";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, empCedula), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            int nroFilas = ds.Tables["tabla"].Rows.Count;

            cadenaSql = null;
            cadenaSql += "SELECT \"vacCedula\" FROM \"Vacaciones\" WHERE \"vacCedula\" = '{0}' ";
            NpgsqlCommand cmdV = new NpgsqlCommand(string.Format(cadenaSql, empCedula), conexion);
            NpgsqlDataAdapter daV = new NpgsqlDataAdapter(cmdV);
            ds = new DataSet();
            daV.Fill(ds, "tabla");
            nroFilas += ds.Tables["tabla"].Rows.Count;
            conexion.Close();
            return nroFilas;
        }
    }
}
