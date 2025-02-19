using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace DocumentsManager.Clases
{
    class ClsQueryEmpleados
    {
        public class Empresas
        {
            public int EmpId { get; set; }
            public string EmpNombre { get; set; }
        }

        public static List<Empresas> CargarComboBoxEmpresas()
        {
            List<Empresas> lista = new List<Empresas>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"empId\", \"empRuc\"||' - '||\"empNombre\" AS NombreDeLaEmpresa ";
            cadenaSql += "FROM \"Empresas\" ";
            //cadenaSql += "ORDER BY SUBSTR(empNombre, POSITION(' - ' IN empNombre))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Empresas pEmpresas = new Empresas
                {
                    EmpId = Convert.ToInt32(dr[0]),
                    EmpNombre = Convert.ToString(dr[1])
                };
                lista.Add(pEmpresas);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 1;
            return lista;
        }

        string cadenaSql;
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public DataTable MostrarDatos()
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"eplId\" AS EplId, \"eplCedula\" AS Cedula, \"eplNombre\" AS NombreDelEmpleado, \"eplFechaEntrada\" AS FechaEntrada, \"eplEstado\" AS Estado, \"eplRucPatronal\" AS RucPatronal, \"empNombre\" AS Patrono ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "INNER JOIN \"Empresas\" ON \"Empleados\".\"eplRucPatronal\" = \"Empresas\".\"empRuc\" "; ;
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
            cadenaSql += "SELECT \"eplId\" AS EplId, \"eplCedula\" AS Cedula, \"eplNombre\" AS NombreDelEmpleado, \"eplFechaEntrada\" AS FechaEntrada, \"eplEstado\" AS Estado, \"eplRucPatronal\" AS RucPatronal, \"empNombre\" AS Patrono ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "INNER JOIN \"Empresas\" ON \"Empleados\".\"eplRucPatronal\" = \"Empresas\".\"empRuc\" "; ;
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

        public bool Insertar(string eplId, string eplCedula, string eplNombre, string eplFechaEntrada, string eplEstado, string eplRucPatronal)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "INSERT INTO \"Empleados\" (";
            cadenaSql += "\"eplId\", ";
            cadenaSql += "\"eplCedula\", ";
            cadenaSql += "\"eplNombre\", ";
            cadenaSql += "\"eplFechaEntrada\", ";
            cadenaSql += "\"eplDiasPendiente\", ";
            cadenaSql += "\"eplRucPatronal\", ";
            cadenaSql += "\"eplEstado\" ";
            cadenaSql += ")";
            cadenaSql += "VALUES('";
            cadenaSql += eplId + "', '";
            cadenaSql += eplCedula + "', '";
            cadenaSql += eplNombre + "', '";
            cadenaSql += eplFechaEntrada.ToString() + "', '";
            cadenaSql += "0" + "', '";
            cadenaSql += eplRucPatronal + "', '";
            cadenaSql += eplEstado + "')";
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

        public bool Actualizar(string eplId, string eplCedula, string eplNombre, DateTime eplFechaEntrada, string eplEstado, string eplRucPatronal)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "UPDATE \"Empleados\" SET ";
            cadenaSql += "\"eplCedula\" = '" + eplCedula + "', ";
            cadenaSql += "\"eplNombre\" = '" + eplNombre + "', ";
            cadenaSql += "\"eplFechaEntrada\" = '" + eplFechaEntrada.ToString() + "', ";
            cadenaSql += "\"eplRucPatronal\" = '" + eplRucPatronal.ToString() + "', ";
            cadenaSql += "\"eplEstado\" = '" + eplEstado + "' ";
            cadenaSql += "WHERE \"eplId\" = '" + eplId + "'";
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
