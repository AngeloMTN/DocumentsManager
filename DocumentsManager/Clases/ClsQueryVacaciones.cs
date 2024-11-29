using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace DocumentsManager.Clases
{
    class ClsQueryVacaciones
    {
        string cadenaSql;
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public class Empleados
        {
            public int EmpId { get; set; }
            public string EmpNombre { get; set; }
        }

        public class PeriodoVacaciones
        {
            public int PerId { get; set; }
            public string PerDesdeHasta { get; set; }
        }

        public string ConsultaSqlResumenVacaciones()
        {
            string cadenaSql = null;
            cadenaSql += "SELECT ";
            cadenaSql += "\"eplId\" AS EmpId, ";
            cadenaSql += "TRIM(\"eplCedula\") AS Cedula, ";
            cadenaSql += "TRIM(\"eplNombre\") AS Nombre, ";
            cadenaSql += "\"eplFechaEntrada\" AS Entrada, ";
            cadenaSql += "\"eplAniosAntiguedad\" AS Antiguedad, ";
            cadenaSql += "\"eplDiasPendiente\" AS DiasPendiente ";
            cadenaSql += "FROM \"Empleados\" ";
            return cadenaSql;
        }

        public string ConsultaSqlVacaciones()
        {
            string cadenaSql = null;
            cadenaSql += "SELECT ";
            cadenaSql += "\"Vacaciones\".\"vacId\" AS RegId, ";
            cadenaSql += "\"Vacaciones\".\"vacCedula\" AS Cedula, ";
            cadenaSql += "\"Empleados\".\"eplNombre\" AS Nombre, ";
            cadenaSql += "\"Empleados\".\"eplFechaEntrada\" AS FechaEntrada, ";
            cadenaSql += "\"Vacaciones\".\"vacFechaSalida\" AS Salida, ";
            cadenaSql += "\"Vacaciones\".\"vacFechaRetorno\" AS Retorno, ";
            cadenaSql += "\"Vacaciones\".\"vacDiasPendiente\" AS Pendiente, ";
            cadenaSql += "\"Vacaciones\".\"vacDiasTomados\" AS Tomados, ";
            cadenaSql += "\"Vacaciones\".\"vacDiasSaldo\" AS Saldo, ";
            cadenaSql += "\"Vacaciones\".\"vacObservaciones\" AS Observaciones ";
            cadenaSql += "FROM \"Vacaciones\" ";
            cadenaSql += "INNER JOIN \"Empleados\" ON \"Vacaciones\".\"vacCedula\" = \"Empleados\".\"eplCedula\" ";

            return cadenaSql;
        }

        ////public string ConsultaSqlPeriodosVacaciones()
        ////{
        ////    string cadenaSql = null;
        ////    cadenaSql += "SELECT \"perDesdeHasta\" AS Periodo, ";
        ////    cadenaSql += "\"perDiasPorAnio\" AS DiasXAnio, ";
        ////    cadenaSql += "\"perDiasPorTomar\" AS DiasXTomar, ";
        ////    cadenaSql += "\"perDiasPorTomar\" * 0 AS Solicita, ";
        ////    cadenaSql += "\"perObservaciones\" AS Observaciones ";
        ////    cadenaSql += "FROM \"VacacionesPeriodos\" ";
        ////    return cadenaSql;
        ////}

        ////public string ConsultaSqlPeriodosDiasAdi()
        ////{
        ////    string cadenaSql = null;
        ////    cadenaSql += "SELECT \"perId\" AS Id, ";
        ////    cadenaSql += "\"perDesdeHasta\" AS Periodo, "; 
        ////    cadenaSql += "\"perDiasPorAnio\" AS DiasXAnio, ";
        ////    cadenaSql += "\"perDiasPorTomar\" AS DiasXTomar, ";
        ////    cadenaSql += "\"perObservaciones\" AS Observaciones ";
        ////    cadenaSql += "FROM \"VacacionesPeriodos\" ";
        ////    return cadenaSql;
        ////}

        public string ConsultaSqlDetalleVacaciones()
        {
            string cadenaSql = null;
            cadenaSql += "SELECT \"dtvPeriodo\" AS Periodo, ";
            cadenaSql += "\"dtvDiasPorAnio\" AS DiasXAnio, ";
            cadenaSql += "\"dtvDiasPorTomar\" AS DiasXTomar, ";
            cadenaSql += "\"dtvDiasTomados\" AS DiasTomados, ";
            cadenaSql += "\"dtvObservaciones\" AS Observaciones ";
            cadenaSql += "FROM \"VacacionesDetalle\" ";
            return cadenaSql;
        }

        public string ConsultaSqlSolicitud()
        {
            string cadenaSql = null;
            cadenaSql += "SELECT \"Vacaciones\".\"vacId\", ";
            cadenaSql += "\"Empleados\".\"eplCedula\", ";
            cadenaSql += "\"Empleados\".\"eplNombre\", ";
            cadenaSql += "\"Empleados\".\"eplFechaEntrada\", ";
            cadenaSql += "\"Empleados\".\"eplAniosAntiguedad\", ";
            cadenaSql += "\"Vacaciones\".\"vacCedula\", ";
            cadenaSql += "\"Vacaciones\".\"vacFechaSalida\", ";
            cadenaSql += "\"Vacaciones\".\"vacFechaRetorno\", ";
            cadenaSql += "\"Vacaciones\".\"vacDiasPendiente\", ";
            cadenaSql += "ABS(\"Vacaciones\".\"vacDiasTomados\") AS vacDiasTomados, ";
            cadenaSql += "\"Vacaciones\".\"vacDiasSaldo\", ";
            cadenaSql += "\"Vacaciones\".\"vacObservaciones\", ";
            cadenaSql += "\"Empresas\".\"empRuc\", ";
            cadenaSql += "\"Empresas\".\"empNombre\", ";
            cadenaSql += "\"Vacaciones\".\"vacFechaProceso\" ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "JOIN \"Vacaciones\" ON \"Empleados\".\"eplCedula\" = \"Vacaciones\".\"vacCedula\" ";
            cadenaSql += "JOIN \"Empresas\" ON \"Empleados\".\"eplRucPatronal\" = \"Empresas\".\"empRuc\" ";
            return cadenaSql;
        }


        public DataTable MostrarDatosResumenVacaciones()
        {
            conexion.Open();
            string cadenaSql = ConsultaSqlResumenVacaciones();
            cadenaSql += "ORDER BY \"eplNombre\" ";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public DataTable MostrarDatosVacaciones()
        {
            conexion.Open();
            string cadenaSql = ConsultaSqlVacaciones();
            cadenaSql += "WHERE \"vacId\" > 0 ";
            cadenaSql += "ORDER BY \"eplNombre\", \"vacId\" DESC";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        ////public DataTable MostrarDatosPeriodosVacaciones(string cedula)
        ////{
        ////    conexion.Open();
        ////    string cadenaSql = ConsultaSqlPeriodosVacaciones();
        ////    cadenaSql += "WHERE \"perCedula\" = '" + cedula + "' AND \"perDiasPorTomar\" <> 0 ";
        ////    cadenaSql += "ORDER BY \"perId\" ";
        ////    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        ////    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
        ////    ds = new DataSet();
        ////    da.Fill(ds, "tabla");
        ////    conexion.Close();
        ////    return ds.Tables["tabla"];
        ////}

        ////public DataTable MostrarDatosPeriodoDiasAdi(string cedula)
        ////{
        ////    conexion.Open();
        ////    string cadenaSql = ConsultaSqlPeriodosDiasAdi();
        ////    cadenaSql += "WHERE \"perCedula\" = '" + cedula + "' AND \"perDiasPorTomar\" > 0";
        ////    //cadenaSql += "WHERE perCedula = '" + cedula + "'";
        ////    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        ////    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
        ////    ds = new DataSet();
        ////    da.Fill(ds, "tabla");
        ////    conexion.Close();
        ////    return ds.Tables["tabla"];
        ////}

        public DataTable MostrarDatosDetalleVacaciones(string dtvId)
        {
            conexion.Open();
            string cadenaSql = ConsultaSqlDetalleVacaciones();
            cadenaSql += "WHERE \"vacId\" = '" + dtvId + "'";
            //cadenaSql += "ORDER BY perId ";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public DataTable MostrarSolicitud(int idSolicitud)
        {
            conexion.Open();
            string cadenaSql = ConsultaSqlSolicitud();
            cadenaSql += "WHERE \"Vacaciones\".\"vacId\" = " + idSolicitud;
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];

            //using (var command = new NpgsqlCommand())
            //{
            //    string cadenaSql = ConsultaSqlSolicitud();

            //    cadenaSql += "WHERE \"Vacaciones\".\"vacId\" = " + idSolicitud;

            //    //command.Connection = conexion;
            //    //command.CommandText = cadenaSql;
            //    //command.CommandText = @"SELECT Vacaciones.vacId,
            //    //                        Empleados.eplCedula,
            //    //                        Empleados.eplNombre,
            //    //                        Empleados.eplFechaEntrada,
            //    //                        Empleados.eplAniosAntiguedad,
            //    //                        Empleados.eplDiasPendiente,
            //    //                        Vacaciones.vacCedula,
            //    //                        Vacaciones.vacFechaSalida,
            //    //                        Vacaciones.vacFechaRetorno,
            //    //                        Vacaciones.vacObservaciones,
            //    //                        Vacaciones.vacFechaProceso,
            //    //                        VacacionesDetalle.dtvPeriodo,
            //    //                        VacacionesDetalle.dtvDiasPorAnio,
            //    //                        VacacionesDetalle.dtvDiasPorTomar,
            //    //                        VacacionesDetalle.dtvDiasTomados
            //    //                        FROM Empleados
            //    //                        JOIN Vacaciones ON Empleados.eplCedula = Vacaciones.vacCedula
            //    //                        JOIN VacacionesDetalle ON VacacionesDetalle.vacId = Vacaciones.vacId
            //    //                        WHERE Vacaciones.vacId = @idSolicitud
            //    //                        ";

            //    command.Parameters.Add("@idSolicitud", (NpgsqlTypes.NpgsqlDbType)SqlDbType.Int).Value = idSolicitud;
            //    command.CommandType = CommandType.Text;
            //    var reader = command.ExecuteReader();
            //    var tabla = new DataTable();
            //    tabla.Load(reader);
            //    reader.Dispose();
            //    return tabla;
            //}

            //cadenaSql = ConsultarSolicitud();
            //cadenaSql += "WHERE Vacaciones.vacId = '{0}'";
            //cadenaSql += "ORDER BY eplNombre ";
            //NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, solicitudId), conexion);
            //NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            //ds = new DataSet();
            //da.Fill(ds, "tabla");
            //conexion.Close();
            //return ds.Tables["tabla"];
        }

        public DataTable Buscar(string nombre)
        {
            conexion.Open();
            string cadenaSql = ConsultaSqlResumenVacaciones();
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

        public DataTable BuscarVacaciones(string cedula)
        {
            conexion.Open();
            string cadenaSql = ConsultaSqlVacaciones();
            if (cedula != "")
            {
                cadenaSql += "WHERE \"vacCedula\" ILIKE '%{0}%' ";
            }
            cadenaSql += "ORDER BY \"eplNombre\", \"vacId\" DESC";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, cedula), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public string BuscarUnicoRegistroVacaciones(string cedula)
        {
            conexion.Open();
            string datos = null;
            string cadenaSql = "SELECT * FROM \"Vacaciones\" WHERE \"vacCedula\" = '" + cedula + "' ORDER BY \"vacId\" DESC";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                datos = dr[0].ToString() + "|" + dr[1].ToString() + "|" + dr[7].ToString();
                break;
            }

            dr.Close();
            conexion.Close();
            return datos;
        }

        public string SecuenciaIdVacaciones()
        {
            conexion.Open();
            string secId = null;
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"vacId\") FROM \"Vacaciones\" "), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            if (secId == "")
                secId = "0";

            dr.Close();
            conexion.Close();
            return secId;
        }


        //public string SecuenciaIdVacacionesDetalle()
        //{
        //    conexion.Open();
        //    string secId = null;
        //    NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"dtvId\") FROM \"VacacionesDetalle\" "), conexion);
        //    NpgsqlDataReader dr = cmd.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        secId = dr[0].ToString();
        //    }
        //    if (secId == "")
        //        secId = "0";

        //    dr.Close();
        //    conexion.Close();
        //    return secId;
        //}

        //public string SecuenciaIdVacacionesPeriodo()
        //{
        //    conexion.Open();
        //    string secId = null;
        //    NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"perId\") FROM \"VacacionesPeriodos\" "), conexion);
        //    NpgsqlDataReader dr = cmd.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        secId = dr[0].ToString();
        //    }
        //    if (secId == "")
        //        secId = "0";

        //    dr.Close();
        //    conexion.Close();
        //    return secId;
        //}

        public void LimpiarCampos(Control ctr, GroupBox gb2, GroupBox gb5)
        {
            foreach (var txt in ctr.Controls)
            {
                switch (txt)
                {
                    case TextBox _:
                        ((TextBox)txt).Clear();
                        break;
                    case ComboBox _:
                        ((ComboBox)txt).SelectedIndex = 0;
                        break;
                }
            }

            foreach (var combo in gb2.Controls)
            {
                switch (combo)
                {
                    case TextBox _:
                        ((TextBox)combo).Clear();
                        break;
                    case ComboBox _:
                        ((ComboBox)combo).SelectedIndex = 0;
                        break;
                }
            }

            foreach (var combo in gb5.Controls)
            {
                switch (combo)
                {
                    case TextBox _:
                        ((TextBox)combo).Clear();
                        break;
                        //case ComboBox _:
                        //    ((ComboBox)combo).SelectedIndex = 0;
                        //    break;
                }
            }

        }

        public static List<Empleados> CargarComboBoxRegistroNombre()
        {
            List<Empleados> lista = new List<Empleados>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"eplId\", \"eplCedula\"||' - '||\"eplNombre\" AS NombreDelEmpleado ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "ORDER BY SUBSTRING(\"eplNombre\", POSITION(' - ' IN \"eplNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Empleados pEmpleados = new Empleados
                {
                    EmpId = Convert.ToInt32(dr[0]),
                    EmpNombre = Convert.ToString(dr[1])
                };
                lista.Add(pEmpleados);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }

        ////public static List<PeriodoVacaciones> CargarComboBoxPeriodo(string cedula)
        ////{
        ////    List<PeriodoVacaciones> lista = new List<PeriodoVacaciones>();
        ////    NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        ////    conexion.Open();
        ////    string cadenaSql = null;
        ////    cadenaSql += "SELECT \"perId\", \"perDesdeHasta\" AS Periodo ";
        ////    cadenaSql += "FROM \"VacacionesPeriodos\" ";
        ////    cadenaSql += "WHERE \"perCedula\" = '" + cedula + "' ";
        ////    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        ////    NpgsqlDataReader dr = cmd.ExecuteReader();
        ////    while (dr.Read())
        ////    {
        ////        PeriodoVacaciones pPeriodos = new PeriodoVacaciones
        ////        {
        ////            PerId = Convert.ToInt32(dr[0]),
        ////            PerDesdeHasta = Convert.ToString(dr[1])
        ////        };
        ////        lista.Add(pPeriodos);
        ////    }
        ////    dr.Close();
        ////    conexion.Close();
        ////    return lista;
        ////}

        public static List<Empleados> CargarComboBoxFiltroRegistroNombre()
        {
            List<Empleados> lista = new List<Empleados>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"eplId\", \"eplCedula\"||' - '||\"eplNombre\" AS NombreDelEmpleado ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "ORDER BY SUBSTR(\"eplNombre\", POSITION(' - ' IN \"eplNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Empleados pEmpleados = new Empleados
                {
                    EmpId = Convert.ToInt32(dr[0]),
                    EmpNombre = Convert.ToString(dr[1])
                };
                lista.Add(pEmpleados);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }

        ////public static List<PeriodoVacaciones> CargarComboBoxPeriodoVacaciones(string cedula)
        ////{
        ////    List<PeriodoVacaciones> lista = new List<PeriodoVacaciones>();
        ////    NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        ////    conexion.Open();
        ////    string cadenaSql = null;
        ////    cadenaSql += "SELECT \"perId\", \"perDesdeHasta\"||' | '||\"perDiasPorTomar\" AS DiasPorTomar ";
        ////    cadenaSql += "FROM \"VacacionesPeriodos\" ";
        ////    cadenaSql += "WHERE \"perCedula\" = '" + cedula + "' AND \"perDiasPorTomar\" > 0 ";
        ////    cadenaSql += "ORDER BY \"perId\" ";
        ////    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        ////    NpgsqlDataReader dr = cmd.ExecuteReader();
        ////    while (dr.Read())
        ////    {
        ////        PeriodoVacaciones pPeriodoVacaciones = new PeriodoVacaciones
        ////        {
        ////            PerId = Convert.ToInt32(dr[0]),
        ////            PerDesdeHasta = Convert.ToString(dr[1])
        ////        };
        ////        lista.Add(pPeriodoVacaciones);
        ////    }
        ////    dr.Close();
        ////    conexion.Close();
        ////    return lista;
        ////}

        public bool InsertarVacaciones(string secId,
                                       string vacCedula,
                                       DateTime vacFechaSalida,
                                       DateTime vacFechaRetorno,
                                       string vacDiasPendiente,
                                       string vacDiasTomados,
                                       string vacObservaciones,
                                       Decimal totalDP, 
                                       bool diasAdi)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "INSERT INTO \"Vacaciones\" (";
            cadenaSql += "\"vacId\", ";
            cadenaSql += "\"vacCedula\", ";
            cadenaSql += "\"vacFechaSalida\", ";
            cadenaSql += "\"vacFechaRetorno\", ";
            cadenaSql += "\"vacDiasPendiente\", ";
            cadenaSql += "\"vacDiasTomados\", ";
            cadenaSql += "\"vacDiasSaldo\", ";
            cadenaSql += "\"vacObservaciones\", ";
            cadenaSql += "\"vacFechaProceso\" ";
            cadenaSql += ") ";
            cadenaSql += "VALUES('";
            cadenaSql += secId + "', '";
            cadenaSql += vacCedula + "', '";

            if (diasAdi)
            {
                cadenaSql += Convert.ToDateTime("1900/01/01") + "', '";
                cadenaSql += Convert.ToDateTime("1900/01/01") + "', '";
            }
            else
            {
                cadenaSql += vacFechaSalida.ToString() + "', '";
                cadenaSql += vacFechaRetorno.ToString() + "', '";
            }

            cadenaSql += vacDiasPendiente + "', '";

            if (diasAdi)
            {
                cadenaSql += Convert.ToDecimal(vacDiasTomados) + "', '";
                cadenaSql += totalDP + "', '";
            }
            else
            {
                cadenaSql += Convert.ToDecimal(vacDiasTomados) * -1 + "', '";
                cadenaSql += totalDP + "', '";
            }
            cadenaSql += vacObservaciones + "', '";
            cadenaSql += DateTime.Today + "'";
            cadenaSql += "); ";
            cadenaSql += "UPDATE \"Empleados\" SET ";
            cadenaSql += "\"eplDiasPendiente\" = " + Convert.ToDecimal(totalDP);
            cadenaSql += " WHERE \"eplCedula\" = '" + vacCedula + "';";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }


        ////public bool InsertarVacacionesDetalle(string dtvId,
        ////                                      string secId,
        ////                                      string dtvPeriodo,
        ////                                      string dtvDiasPorAnio,
        ////                                      string dtvDiasPorTomar,
        ////                                      string dtvDiasTomados,
        ////                                      string cedula)
        ////{
        ////    conexion.Open();
        ////    cadenaSql = null;
        ////    cadenaSql += "INSERT INTO \"VacacionesDetalle\" (";
        ////    cadenaSql += "\"dtvId\", ";
        ////    cadenaSql += "\"vacId\", ";
        ////    cadenaSql += "\"dtvPeriodo\", ";
        ////    cadenaSql += "\"dtvDiasPorAnio\", ";
        ////    cadenaSql += "\"dtvDiasPorTomar\", ";
        ////    cadenaSql += "\"dtvDiasTomados\" ";
        ////    cadenaSql += ") ";
        ////    cadenaSql += "VALUES('";
        ////    cadenaSql += dtvId + "', '";
        ////    cadenaSql += secId + "', '";
        ////    cadenaSql += dtvPeriodo + "', '";
        ////    cadenaSql += dtvDiasPorAnio + "', '";
        ////    cadenaSql += dtvDiasPorTomar + "', '";
        ////    cadenaSql += dtvDiasTomados + "'";
        ////    cadenaSql += "); ";
        ////    cadenaSql += "UPDATE \"VacacionesPeriodos\" SET ";
        ////    cadenaSql += "\"perDiasPorTomar\" = \"perDiasPorTomar\" - '" + Convert.ToInt32(dtvDiasTomados) + "' ";
        ////    cadenaSql += "WHERE \"perDesdeHasta\" = '" + dtvPeriodo + "' AND ";
        ////    cadenaSql += "\"perCedula\" = '" + cedula + "';" ;
        ////    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        ////    int filasAfectadas = cmd.ExecuteNonQuery();
        ////    conexion.Close();
        ////    if (filasAfectadas > 0)
        ////        return true;
        ////    else
        ////        return false;
        ////}

        //public bool InsertarVacacionesPeriodos(string perId,
        //                               string perDesdeHasta,
        //                               string perCedula,
        //                               string perDiasPorAnio,
        //                               string perDiasPorTomar,
        //                               string perObservaciones)
        //{
        //    conexion.Open();
        //    cadenaSql = null;
        //    cadenaSql += "INSERT INTO \"VacacionesPeriodos\" (";
        //    cadenaSql += "\"perId\", ";
        //    cadenaSql += "\"perDesdeHasta\", ";
        //    cadenaSql += "\"perCedula\", ";
        //    cadenaSql += "\"perDiasPorAnio\", ";
        //    cadenaSql += "\"perDiasPorTomar\", ";
        //    cadenaSql += "\"perObservaciones\" ";
        //    cadenaSql += ") ";
        //    cadenaSql += "VALUES('";
        //    cadenaSql += perId + "', '";
        //    cadenaSql += perDesdeHasta + "', '";
        //    cadenaSql += perCedula + "', '";
        //    cadenaSql += perDiasPorAnio + "', '";
        //    cadenaSql += perDiasPorTomar + "', '";
        //    cadenaSql += perObservaciones + "'";
        //    cadenaSql += "); ";
        //    cadenaSql += "UPDATE \"Empleados\" SET ";
        //    cadenaSql += "\"eplDiasPendiente\" = \"eplDiasPendiente\" + " + perDiasPorTomar + " WHERE \"eplCedula\" = '" + perCedula + "'; ";
        //    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        //    int filasAfectadas = cmd.ExecuteNonQuery();
        //    conexion.Close();
        //    if (filasAfectadas > 0)
        //        return true;
        //    else
        //        return false;
        //}

        public bool Actualizar(string vacId,
                       //DateTime vacFechaSalida,
                       //DateTime vacFechaRetorno,
                       string vacObservaciones)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "UPDATE \"Vacaciones\" SET ";
            //cadenaSql += "\"vacFechaSalida\" = '" + vacFechaSalida.ToString() + "', ";
            //cadenaSql += "\"vacFechaRetorno\" = '" + vacFechaRetorno.ToString() + "', ";
            cadenaSql += "\"vacObservaciones\" = '" + vacObservaciones + "' ";
            cadenaSql += "WHERE \"vacId\" = '" + vacId + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        //public bool ActualizarVacacionesPeriodos(string perId,
        //               string perDesdeHasta,
        //               string perDiasPorAnio,
        //               string perDiasPorTomar,
        //               string perObservaciones,
        //               int diasAdiOld,
        //               string cedula)
        //{
        //    conexion.Open();
        //    cadenaSql = null;
        //    cadenaSql += "UPDATE \"VacacionesPeriodos\" SET ";
        //    cadenaSql += "\"perDesdeHasta\" = '" + perDesdeHasta + "', ";
        //    cadenaSql += "\"perDiasPorAnio\" = '" + perDiasPorAnio + "', ";
        //    cadenaSql += "\"perDiasPorTomar\" = '" + perDiasPorTomar + "', ";
        //    cadenaSql += "\"perObservaciones\" = '" + perObservaciones + "' ";
        //    cadenaSql += "WHERE \"perId\" = '" + perId + "'; ";
        //    cadenaSql += "UPDATE \"Empleados\" SET \"eplDiasPendiente\" = \"eplDiasPendiente\" + " + perDiasPorTomar + " - " + diasAdiOld + " WHERE \"eplCedula\" = '" + cedula + "'; ";
        //    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        //    int filasAfectadas = cmd.ExecuteNonQuery();
        //    conexion.Close();
        //    if (filasAfectadas > 0)
        //        return true;
        //    else
        //        return false;
        //}

        ////public bool EliminarDiasAdicionales(string perId, string cedula, Int32 diasAdi)
        ////{
        ////    conexion.Open();
        ////    cadenaSql = null;
        ////    cadenaSql += "DELETE FROM \"VacacionesPeriodos\" WHERE \"perId\" = " + perId + "; ";
        ////    cadenaSql += "UPDATE \"Empleados\" SET \"eplDiasPendiente\" = \"eplDiasPendiente\" - " + diasAdi + " WHERE \"eplCedula\" = '" + cedula + "'; ";
        ////    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
        ////    int filasAfectadas = cmd.ExecuteNonQuery();
        ////    conexion.Close();
        ////    if (filasAfectadas > 0)
        ////        return true;
        ////    else
        ////        return false;
        ////}

        public void RecalcularVacaciones()
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql = "UPDATE \"Empleados\" SET \"eplAniosAntiguedad\" = Age(\"eplFechaEntrada\") ";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            _ = cmd.ExecuteNonQuery();
            conexion.Close();
        }
    }
}
