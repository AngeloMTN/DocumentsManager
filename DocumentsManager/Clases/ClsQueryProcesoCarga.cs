using System.Data;
using System;
using System.IO;
using System.Windows.Forms;
using Npgsql;

namespace DocumentsManager.Clases
{
    class ClsQueryProcesoCarga
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public string ValidarArchivo(string nombreArchivo)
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

            //Revisa el año y mes del arcjivo de carga
            if (iCOunt <= 1)
            {
                return "ArchivoVacio";
            }
            string[] lineas = File.ReadAllLines(nombreArchivo);
            int fila = 0;
            string periodo = "";
            foreach (var linea in lineas)
            {
                if (fila != 0)
                {
                    var valores = linea.Split(';');
                    periodo = DateTime.Parse(valores[0]).Year.ToString() + DateTime.Parse(valores[0]).Month.ToString().PadLeft(2, '0');
                    break;
                }
                else
                {
                    fila += 1;
                }
            }

            //Revisar si ya existe cargado el periodo en la BDD
            conexion.Open();
            string cadenaSQL = null;
            cadenaSQL += "SELECT \"movFecha\" FROM \"Movimientos\" WHERE \"movCodigo\" = '" + periodo + "'";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSQL), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            da.Dispose();
            cmd.Dispose();
            conexion.Close();

            int filasRecuperadas = ds.Tables[0].Rows.Count;
            return filasRecuperadas > 0 ? "YaExiste" : rpta;
        }

        public string LeerArchivo(DataGridView DgvMovimientos, DataGridView DgvBusqueda, string nombreArchivo)
        {
            /*
            //Cuenta el numero de filas
            StreamReader sr = new StreamReader(nombreArchivo);
            int iCOunt = 0;
            while (sr.Peek() != -1)
            {
                sr.ReadLine();
                iCOunt++;
            }
            string rpta = Convert.ToString(iCOunt-1);
            */

            string[] lineas = File.ReadAllLines(nombreArchivo);
            double totalValor = 0;
            double totalValorOk = 0;
            int fila = 0;
            int filaOk = 0;
            int regErr = 0;
            foreach (var linea in lineas)
            {
                if (fila != 0)
                {
                    var valores = linea.Split(';');
                    if (nombreArchivo.Contains("Movimientos.csv"))
                    {
                        if (valores[5].Trim() != "PROCESO OK")
                            regErr += 1;
                        else
                        {
                            totalValorOk += double.Parse(valores[4]);
                            filaOk += 1;
                        }
                        totalValor += double.Parse(valores[4]);

                        if (valores[8].Trim() == "")
                        {
                            valores[8] = "000";
                        }
                        else
                        {
                            string cct = valores[8].Trim();
                            int cctLargo = Convert.ToInt32(cct.Length);
                            if (cctLargo > 3)
                            {
                                valores[8] = "000";
                            }
                        }

                        DgvMovimientos.Rows.Add(valores);
                    }
                    else
                        DgvBusqueda.Rows.Add(valores);

                    fila += 1;
                }
                else
                {
                    fila += 1;
                }
            }

            //Se resta 1 a la fila porque el archivo tiene cabecera
            fila -= 1;

            //Llenar la cedula en el grid de movimientos
            for (int i = 0; i < DgvMovimientos.Rows.Count - 1; i++)
            {
                string datoNroRefBco = DgvMovimientos.Rows[i].Cells[10].Value.ToString();
                //Buscamos en el grid de busqueda
                for (int j = 0; j < DgvBusqueda.Rows.Count - 1; j++)
                {
                    if (DgvBusqueda.Rows[j].Cells[5].Value.ToString() == datoNroRefBco)
                    {
                        string datoEncontrado = DgvBusqueda.Rows[j].Cells[6].Value.ToString();
                        DgvMovimientos.Rows[i].Cells[11].Value = datoEncontrado;
                        break;
                    }
                }
            }

            //Llenar los registros no encontrados
            for (int i = 0; i < DgvMovimientos.Rows.Count - 1; i++)
            {
                if (DgvMovimientos.Rows[i].Cells[11].Value.ToString() == "")
                {
                    string datoNombre = DgvMovimientos.Rows[i].Cells[3].Value.ToString();
                    string datoValor = DgvMovimientos.Rows[i].Cells[4].Value.ToString();
                    //Buscamos en el grid de busqueda
                    for (int j = 0; j < DgvBusqueda.Rows.Count - 1; j++)
                    {
                        if (DgvBusqueda.Rows[j].Cells[1].Value.ToString() == datoNombre && DgvBusqueda.Rows[j].Cells[2].Value.ToString() == datoValor)
                        {
                            string datoEncontrado = DgvBusqueda.Rows[j].Cells[6].Value.ToString();
                            DgvMovimientos.Rows[i].Cells[11].Value = datoEncontrado;
                            break;
                        }
                    }
                }
            }
            return fila + "|" + totalValor + "|" + filaOk + "|" + totalValorOk + "|" + regErr;
        }

        public string CargarArchivoMovimientos(DataGridView DgvMovimientos)
        {
            string secId = SecuenciaId();

            if (secId == "")
                secId = "0";

            int newSecId = Int16.Parse(secId);

            for (int i = 0; i < DgvMovimientos.Rows.Count - 1; i++)
            {
                string wFch = DgvMovimientos.Rows[i].Cells[0].Value.ToString().Trim();
                string wdt = DateTime.Parse(wFch).Year.ToString() + DateTime.Parse(wFch).Month.ToString().PadLeft(2, '0');
                string wBco = DgvMovimientos.Rows[i].Cells[1].Value.ToString().Trim();
                string wCta = DgvMovimientos.Rows[i].Cells[2].Value.ToString().Trim();
                string wBen = DgvMovimientos.Rows[i].Cells[3].Value.ToString().Trim();
                string wVal = DgvMovimientos.Rows[i].Cells[4].Value.ToString().Trim();
                string wEst = DgvMovimientos.Rows[i].Cells[5].Value.ToString().Trim();
                string wRef = DgvMovimientos.Rows[i].Cells[6].Value.ToString().Trim();
                string wOrd = DgvMovimientos.Rows[i].Cells[7].Value.ToString().Trim();
                string wRfa = DgvMovimientos.Rows[i].Cells[8].Value.ToString().Trim();
                string wDes = DgvMovimientos.Rows[i].Cells[9].Value.ToString().Trim();
                string wNrb = DgvMovimientos.Rows[i].Cells[10].Value.ToString().Trim();
                string wCed = DgvMovimientos.Rows[i].Cells[11].Value.ToString().Trim();

                if (wEst == "PROCESO OK")
                {
                    newSecId += 1;

                    conexion.Open();
                    string cadenaSql = "INSERT INTO \"Movimientos\" (\"movId\", \"movCodigo\", \"movFecha\", \"movBanco\", \"movCuenta\", \"movBeneficiario\", \"movValor\", \"movEstado\", \"movReferencia\", \"movIdOrden\", \"cctId\", \"movDescripcion\", \"movNroRefBco\", \"movCedula\") " +
                                                        "VALUES (" + newSecId + ",'" + wdt + "','" + wFch + "','" + wBco + "','" + wCta + "','" + wBen + "'," + wVal + ",'" + wEst + "','" + wRef + "','" + wOrd + "','" + wRfa + "','" + wDes + "','" + wNrb + "','" + wCed + "'); ";
                    NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
                    cmd.ExecuteNonQuery();
                    conexion.Close();
                }
            }
            return newSecId.ToString();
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
    }
}