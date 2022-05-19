using System.Data;
using System.Collections.Generic;
using System;
using System.IO;
using System.Windows.Forms;
using Npgsql;

namespace DocumentsManager.Clases
{
    class ClsQueryMovimientos
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public object CmbCodigoCuentas { get; private set; }

        public class CodigoCuentas
        {
            public int CctId { get; set; }
            public string CctNombre { get; set; }
        }

        public static List<CodigoCuentas> CargarComboBox()
        {
            List<CodigoCuentas> lista = new List<CodigoCuentas>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"cctId\", \"cctId\" + ' - ' + \"cctNombre\" AS Nombre ";
            cadenaSql += "FROM \"CodigoCuentas\" ";
            cadenaSql += "ORDER BY SUBSTR(\"cctNombre\", POSITION(' - ' IN \"cctNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                CodigoCuentas pCodigoCuentas = new CodigoCuentas
                {
                    CctId = Convert.ToInt32(dr[0]),
                    CctNombre = Convert.ToString(dr[1])
                };
                lista.Add(pCodigoCuentas);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }

        public DataTable Buscar(string nombre, string codcta, DateTime fechaDesde, DateTime fechaHasta, string chek)
        {
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"Movimientos\".\"movId\" AS Id, ";
            cadenaSql += "\"Movimientos\".\"movCodigo\" AS Codigo, ";
            cadenaSql += "\"Movimientos\".\"movFecha\" AS Fecha, ";
            cadenaSql += "SUBSTRING(\"Movimientos\".\"movBanco\",1,50) AS Banco, ";
            cadenaSql += "\"Movimientos\".\"movCuenta\" AS Cuenta, ";
            cadenaSql += "SUBSTRING(\"Movimientos\".\"movBeneficiario\",1,50) AS Beneficiario, ";
            cadenaSql += "\"Movimientos\".\"movValor\" AS Valor, ";
            cadenaSql += "SUBSTRING(\"Movimientos\".\"movEstado\",1,50) AS Estado, ";
            cadenaSql += "SUBSTRING(\"Movimientos\".\"movReferencia\",1,50) AS Referencia, ";
            cadenaSql += "\"Movimientos\".\"movIdOrden\" AS IdOrden, ";
            cadenaSql += "\"Movimientos\".\"cctId\" + ' - ' + \"CodigoCuentas\".\"cctNombre\" AS CodigoCuenta, ";
            cadenaSql += "SUBSTRING(\"Movimientos\".\"movDescripcion\",1,100) AS Descripcion, ";
            cadenaSql += "\"Movimientos\".\"movNroRefBco\" AS NroRefBanco, ";
            cadenaSql += "\"Movimientos\".\"movCedula\" AS Cedula ";
            cadenaSql += "FROM \"Movimientos\" ";
            cadenaSql += "LEFT JOIN \"CodigoCuentas\" ON \"Movimientos\".\"cctId\" = \"CodigoCuentas\".\"cctId\" ";
            cadenaSql += "WHERE \"Movimientos\".\"movFecha\" BETWEEN '{2}' AND '{3}' ";

            if (nombre != "" && codcta != "000")
            {
                if (chek == "Ben")
                {
                    cadenaSql += "AND \"Movimientos\".\"movBeneficiario\" ILIKE '%{0}%' AND \"Movimientos\".\"cctId\" ILIKE '%{1}%' ";
                }
                if (chek == "Ced")
                {
                    cadenaSql += "AND \"Movimientos\".\"movCedula\" ILIKE '%{0}%' AND \"Movimientos\".\"cctId\" ILIKE '%{1}%' ";
                }
                if (chek == "Ref")
                {
                    cadenaSql += "AND (\"Movimientos\".\"cctId\" ILIKE '%{0}%' OR \"Movimientos\".\"movDescripcion\" ILIKE '%{0}%') AND \"Movimientos\".\"cctId\" ILIKE '%{1}%'";
                }
            }
            if (nombre != "" && codcta == "000")
            {
                if (chek == "Ben")
                {
                    cadenaSql += "AND \"Movimientos\".\"movBeneficiario\" ILIKE '%{0}%' ";
                }
                if (chek == "Ced")
                {
                    cadenaSql += "AND \"Movimientos\".\"movCedula\" ILIKE '%{0}%' ";
                }
                if (chek == "Ref")
                {
                    cadenaSql += "AND (\"Movimientos\".\"movReferencia\" ILIKE '%{0}%' OR \"Movimientos\".\"movDescripcion\" ILIKE '%{0}%') ";
                }
            }
            if (nombre == "" && codcta != "000")
            {
                cadenaSql += "AND \"Movimientos\".\"cctId\" ILIKE '%{1}%' ";
            }
            cadenaSql += "ORDER BY \"Movimientos\".\"movId\"";

            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, nombre, codcta, fechaDesde, fechaHasta), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            ds.Dispose();
            da.Dispose();
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public string SecuenciaId()
        {
            conexion.Open();
            string secId = null;
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"movId\") FROM \"Movimientos\""), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }

        public bool Insertar(string movCodigo, string movFecha, string movBanco, string movCuenta, string movBeneficiario,
                             string movValor, string movEstado, string movReferencia, string cctId, string movDescripcion)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(
                "INSERT INTO \"Movimientos\" VALUES('{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}')", new string[]
                { movCodigo, movFecha, movBanco, movCuenta, movBeneficiario, movValor, movEstado, movReferencia, cctId, movDescripcion}), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Eliminar(string movCodigo)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("DELETE FROM \"Movimientos\" WHERE \"movCodigo\" = '{0}'", movCodigo), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string movId, string cctId, string movReferencia, string movDescripcion)
        {
            conexion.Open();
            string cadenaSql = "UPDATE \"Movimientos\" " +
            "SET \"cctId\" = '{1}', \"movReferencia\" = '{2}', \"movDescripcion\" = '{3}' " +
            "WHERE \"movId\" = '{0}'";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, new string[] { movId.Trim(), cctId.PadLeft(3,'0') , movReferencia.Trim(), movDescripcion.Trim() }), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public string LeerArchivo(string nombreArchivo)
        {
            //Cuenta el numero de filas
            StreamReader sr = new StreamReader(nombreArchivo);
            int iCOunt = 0;
            while (sr.Peek() != -1)
            {
                sr.ReadLine();
                iCOunt++;
            }
            string rpta = Convert.ToString(iCOunt);
            //

            string[] lineas = File.ReadAllLines(nombreArchivo);
            double totalValor = 0;
            foreach (var linea in lineas)
            {
                var valores = linea.Split(';');
                totalValor += Double.Parse(valores[5]);
            }
            return rpta + "|" + totalValor;
        }

        public void CargarArchivo(string nombreArchivo)
        {
            string secId = SecuenciaId();

            if (secId == "")
                secId = "0";

            int newSecId = Int16.Parse(secId);
            string[] lineas = File.ReadAllLines(nombreArchivo);
            conexion.Open();

            foreach (var linea in lineas)
            {
                var valores = linea.Split(';');
                newSecId += 1;
                string cadenaSql = "INSERT INTO \"Movimientos\" (\"movId\", \"movCodigo\", \"movFecha\", \"movBanco\", \"movCuenta\", \"movBeneficiario\", \"movValor\", \"movEstado\", \"movReferencia\", \"movIdOrden\", \"cctId\", \"movDescripcion\") " +
                                                    "VALUES (" + newSecId + ",'" + valores[0] + "','" + valores[1] + "','" + valores[2] + "','" + valores[3] + "','" + valores[4] + "'," + valores[5] + ",'" + valores[6] + "','" + valores[7] + "','" + valores[8] + "','" + valores[9] + "','" + valores[10] + "'); ";
                NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
                cmd.ExecuteNonQuery();
            }
            conexion.Close();
        }

        public void LimpiarCampos(Control ctr, GroupBox gb)
        {
            foreach (var txt in ctr.Controls)
            {
                if (txt is TextBox)
                    ((TextBox)txt).Clear();
                else if (txt is ComboBox)
                    ((ComboBox)txt).SelectedIndex = 0;
            }
            foreach (var combo in gb.Controls)
            {
                if (combo is TextBox)
                    ((TextBox)combo).Clear();
                else if (combo is ComboBox)
                    ((ComboBox)combo).SelectedIndex = 0;
            }
        }
    }
}
