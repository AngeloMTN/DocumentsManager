using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DocumentsManager.Clases
{
    class ClsQueryDocumentos
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public string ConsultaSql()
        {
            string cadenaSql = null;
            cadenaSql += "SELECT ";
            cadenaSql += "\"docId\" AS DocId, ";
            cadenaSql += "TRIM(\"docNombre\") AS NombreDelDocumento, ";
            cadenaSql += "TRIM(\"docReferencia\") AS ReferenciaDelDocumento, ";
            cadenaSql += "TRIM(\"docUbicacionFisica\") AS UbicacionFisica, ";
            cadenaSql += "\"docFecha\" AS FechaDoc, ";
            cadenaSql += "\"docArchivo\" AS Archivo, ";
            cadenaSql += "\"docEstado\" AS Estado, ";
            cadenaSql += "\"carIdHijo\" AS CarpetaHijo, ";
            cadenaSql += "\"docExtencion\" AS Extencion ";
            cadenaSql += "FROM \"Documentos\" ";
            return cadenaSql;
        }

        public DataTable MostrarDatos()
        {
            conexion.Open();
            string cadenaSql = ConsultaSql();
            cadenaSql += "ORDER BY \"docNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public DataTable Buscar(string nombre, string filtroEstado)
        {
            conexion.Open();
            string cadenaSql = ConsultaSql();
            if (nombre != "" && filtroEstado != "<<< TODOS >>>")
               cadenaSql += "WHERE (\"docNombre\" ILIKE '%{0}%' OR \"docReferencia\" ILIKE '%{0}%') AND \"docEstado\" ILIKE '{1}%' ";
            else
            {
                if (nombre == "" && filtroEstado != "<<< TODOS >>>")
                    cadenaSql += "WHERE \"docEstado\" ILIKE '%{1}%' ";
                else
                { 
                    if (nombre != "" && filtroEstado == "<<< TODOS >>>")
                        cadenaSql += "WHERE (\"docNombre\" ILIKE '%{0}%' OR \"docReferencia\" ILIKE '%{0}%') ";
                }
            }

            cadenaSql += "ORDER BY \"docNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, nombre, filtroEstado), conexion);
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
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"docId\") FROM \"Documentos\""), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }

        public bool Insertar(string docId,
                             DateTime docFecha,
                             string docNombre,
                             string docReferencia,
                             string docUbicacionFisica,
                             string docArchivo,
                             string docEstado,
                             string nodHHnew,
                             string extencion)
        {
            string cadenaSql = null;
            conexion.Open();
            cadenaSql += "INSERT INTO \"Documentos\"( ";
            cadenaSql += "\"docId\", ";
            cadenaSql += "\"docFecha\", ";
            cadenaSql += "\"docNombre\", ";
            cadenaSql += "\"docReferencia\", ";
            cadenaSql += "\"docUbicacionFisica\", ";
            cadenaSql += "\"docArchivo\", ";
            cadenaSql += "\"docEstado\", ";
            cadenaSql += "\"carIdHijo\", ";
            cadenaSql += "\"docExtencion\") ";
            cadenaSql += "VALUES('";
            cadenaSql += docId.Trim() + "', '";
            cadenaSql += Convert.ToString(docFecha) + "', '";
            cadenaSql += docNombre.Trim() + "', '";
            cadenaSql += docReferencia.Trim() + "', '";
            cadenaSql += docUbicacionFisica.Trim() + "', '";
            cadenaSql += docArchivo.Trim() + "', '";
            cadenaSql += docEstado.Trim() + "', '";
            cadenaSql += nodHHnew.Trim() + "', '";
            cadenaSql += extencion.Trim() + "')";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Eliminar(string docId)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("DELETE FROM \"Documentos\" WHERE \"docId\" = '{0}'", docId), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string docId,
                               DateTime docFecha,
                               string docNombre,
                               string docReferencia,
                               string docUbicacionFisica,
                               string docEstado,
                               string nodHHnew)
        {
            string cadenaSql = null;
            conexion.Open();
            cadenaSql += "UPDATE \"Documentos\" SET ";
            cadenaSql += "\"docFecha\" = '" + Convert.ToString(docFecha) + "', ";
            cadenaSql += "\"docNombre\" = '" + docNombre.Trim() + "', ";
            cadenaSql += "\"docReferencia\" = '" + docReferencia.Trim().Trim() + "', ";
            cadenaSql += "\"docUbicacionFisica\" = '" + docUbicacionFisica.Trim() + "', ";
            cadenaSql += "\"docEstado\" = '" + docEstado.Trim() + "', ";
            cadenaSql += "\"carIdHijo\" = '" + nodHHnew.Trim() + "' ";
            cadenaSql += "WHERE \"docId\" = '" + docId.Trim() + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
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

        public bool InsertarMasivo(string docId,
                     DateTime docFecha,
                     string docNombre,
                     string docReferencia,
                     string docUbicacionFisica,
                     string docArchivo,
                     string docEstado,
                     string nodHHnew,
                     string docExtencion)
        {
            string cadenaSql = null;
            conexion.Open();
            cadenaSql += "INSERT INTO \"Documentos\"( ";
            cadenaSql += "\"docId\", ";
            cadenaSql += "\"docFecha\", ";
            cadenaSql += "\"docNombre\", ";
            cadenaSql += "\"docReferencia\", ";
            cadenaSql += "\"docUbicacionFisica\", ";
            cadenaSql += "\"docArchivo\", ";
            cadenaSql += "\"docEstado\", ";
            cadenaSql += "\"carIdHijo\", ";
            cadenaSql += "\"docExtencion\") ";
            cadenaSql += "VALUES('";
            cadenaSql += docId.Trim() + "', '";
            cadenaSql += Convert.ToString(docFecha) + "', '";
            cadenaSql += docNombre.Trim() + "', '";
            cadenaSql += docReferencia.Trim() + "', '";
            cadenaSql += docUbicacionFisica.Trim() + "', '";
            cadenaSql += docArchivo.Trim() + "', '";
            cadenaSql += docEstado.Trim() + "', '";
            cadenaSql += nodHHnew.Trim() + "', '";
            cadenaSql += docExtencion.Trim() + "')";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public DataSet CargarNodosCarpetas()
        {
            conexion.Open();

            string cadenaSql = null;
            cadenaSql += "SELECT \"carIdPadre\", \"carIdHijo\", \"carNombre\" ";
            cadenaSql += "FROM \"Carpetas\" ";
            cadenaSql += "ORDER BY \"carNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "Nodos");
            conexion.Close();
            return ds;
        }

        public DataTable BuscarNodosCarpetas(string nh)
        {
            conexion.Open();
            string cadenaSql = ConsultaSql();
            cadenaSql += "WHERE \"carIdHijo\" = '{0}' ";
            cadenaSql += "ORDER BY \"docNombre\"";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, nh), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }
    }
}
