using Npgsql;
using System.Collections.Generic;
using System;
using System.Data;
using static DocumentsManager.Clases.ClsQueryActivosFijos;


namespace DocumentsManager.Clases
{
    class ClsQueryEmpresas
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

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
            cadenaSql += "ORDER BY SUBSTR(\"empNombre\", POSITION(' - ' IN \"empNombre\"))";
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
            //cb.SelectedIndex = 0;
            return lista;
        }

        public DataTable MostrarDatos()
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"empId\" AS Id, \"empRuc\" AS Ruc, \"empNombre\" AS NombreDeLaEmpresa ";
            cadenaSql += "FROM \"Empresas\" ";
            cadenaSql += "ORDER BY \"empNombre\" ";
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
            cadenaSql += "SELECT \"empId\" AS Id, \"empNombre\" AS NombreDeLaEmpresa ";
            cadenaSql += "FROM \"Empresas\" ";
            if (nombre != "")
            {
                cadenaSql += "WHERE \"empNombre\" ILIKE '%{0}%' ";
            }
            cadenaSql += "ORDER BY \"empNombre\" ";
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
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"empId\") FROM \"Empresas\""), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }

        public bool Insertar(string empId, string empRuc, string empNombre)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("INSERT INTO \"Empresas\" VALUES('{0}', '{1}', '{2}')", new string[] { empId, empRuc, empNombre }), conexion);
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
            string cadenaSql = "DELETE FROM \"Empresas\" WHERE \"empId\" = " + empId;
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string empId, string empRuc, string empNombre)
        {
            string cadenaSql = null;

            conexion.Open();
            cadenaSql += "UPDATE \"Empresas\" SET ";
            cadenaSql += "\"empRuc\" = '" + empRuc + "', ";
            cadenaSql += "\"empNombre\" = '" + empNombre + "' ";
            cadenaSql += " WHERE \"empId\" = " + empId;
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
