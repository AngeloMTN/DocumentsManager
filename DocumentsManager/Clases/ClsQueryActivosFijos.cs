using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace DocumentsManager.Clases
{
    class ClsQueryActivosFijos
    {
        string cadenaSql;
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
        private DataSet ds;

        public object CmbArea { get; private set; }
        public object CmbPropietarios { get; private set; }

        public class Areas
        {
            public int AreId { get; set; }
            public string AreNombre { get; set; }
        }

        public class PlanCuentas
        {
            public int PctId { get; set; }
            public string PctNombre { get; set; }
            public int PctVidaUtilAnios { get; set; }
        }

        public class Proveedores
        {
            public int ProId { get; set; }
            public string ProNombre { get; set; }
        }

        public class Empleados
        {
            public int EplId { get; set; }
            public string EplNombre { get; set; }
        }


        public class Empresas
        {
            public int EmpId { get; set; }
            public string EmpNombre { get; set; }
        }

        public class Custodios
        {
            public int EplId { get; set; }
            public string EplNombre { get; set; }
        }

        public string ConsultaSql()
        {
            string cadenaSql = null;
            cadenaSql += "SELECT ";
            cadenaSql += "\"ActivosFijos\".\"actId\" AS Activo, ";
            cadenaSql += "TRIM(\"ActivosFijos\".\"actCodBarra\") AS CodBarra, ";
            cadenaSql += "\"ActivosFijos\".\"actArchivo\" AS Archivo, ";
            cadenaSql += "TRIM(\"ActivosFijos\".\"actNombre\") AS NombreDelActivo, ";
            cadenaSql += "TRIM(\"ActivosFijos\".\"actReferencia\") AS Referencia, ";
            cadenaSql += "TRIM(\"ActivosFijos\".\"actObservaciones\") AS Observaciones, ";
            cadenaSql += "\"ActivosFijos\".\"areId\" AS Id, ";
            cadenaSql += "TRIM(\"Areas\".\"areNombre\") AS NombreDelArea, ";
            cadenaSql += "TRIM(\"ActivosFijos\".\"pctCuenta\") AS CtaNro, ";
            cadenaSql += "TRIM(\"PlanCuentas\".\"pctNombre\") AS CuentaNombre, ";
            cadenaSql += "\"ActivosFijos\".\"eplCedula\" AS Cedula, ";
            cadenaSql += "TRIM(\"Empleados\".\"eplNombre\") AS NombreCustodio, ";
            cadenaSql += "\"ActivosFijos\".\"actFactura\" AS NumFactura, ";
            cadenaSql += "\"ActivosFijos\".\"actFechaCompra\" AS FechaCompra, ";
            cadenaSql += "TRIM(\"ActivosFijos\".\"proRuc\") AS Ruc, ";
            cadenaSql += "TRIM(\"Proveedores\".\"proNombre\") AS NombreProveedor, ";
            cadenaSql += "\"ActivosFijos\".\"actValorBase0\" AS ValorBase0, ";
            cadenaSql += "\"ActivosFijos\".\"actValorBaseIva\" AS ValorBaseIva, ";
            cadenaSql += "\"ActivosFijos\".\"actPctjeIva\" AS PctjeIva, ";
            cadenaSql += "\"ActivosFijos\".\"actValorIva\" AS ValorIva, ";
            cadenaSql += "\"ActivosFijos\".\"actValorTotal\" AS ValorTotal, ";
            cadenaSql += "\"ActivosFijos\".\"actDepreDiaria\" AS DepreDiaria, ";
            cadenaSql += "\"ActivosFijos\".\"actDepreAcumulada\" AS DepreAcumulada, ";
            cadenaSql += "\"ActivosFijos\".\"actValorActual\" AS ValorActual, ";
            cadenaSql += "\"ActivosFijos\".\"actFinVidaUtil\" AS FinVidaUtil, ";
            cadenaSql += "\"ActivosFijos\".\"actFechaCorteDepre\" AS FechaCorteDepre, ";
            cadenaSql += "\"ActivosFijos\".\"actDepreciable\" AS Depreciable, ";
            cadenaSql += "\"ActivosFijos\".\"actEstado\" AS Estado, ";
            cadenaSql += "\"ActivosFijos\".\"empId\" AS PropId, ";
            cadenaSql += "TRIM(\"Empresas\".\"empNombre\") AS Empresa, ";
            cadenaSql += "\"ActivosFijos\".\"actCantidad\" AS Cantidad ";
            cadenaSql += "FROM \"ActivosFijos\" ";
            cadenaSql += "INNER JOIN \"Areas\" ON \"ActivosFijos\".\"areId\" = \"Areas\".\"areId\" ";
            cadenaSql += "INNER JOIN \"Empresas\" ON \"ActivosFijos\".\"empId\" = \"Empresas\".\"empId\" ";
            cadenaSql += "INNER JOIN \"Proveedores\" ON \"ActivosFijos\".\"proRuc\" = \"Proveedores\".\"proRuc\" ";
            cadenaSql += "INNER JOIN \"Empleados\" ON \"ActivosFijos\".\"eplCedula\" = \"Empleados\".\"eplCedula\" ";
            cadenaSql += "INNER JOIN \"PlanCuentas\" ON \"ActivosFijos\".\"pctCuenta\" = \"PlanCuentas\".\"pctCuenta\" ";
            return cadenaSql;
        }


        public DataTable MostrarDatos()
        {
            conexion.Open();
            string cadenaSql = ConsultaSql();
            cadenaSql += "WHERE TRIM(\"ActivosFijos\".\"actNombre\") = 'ACTIVO' ";
            cadenaSql += "ORDER BY \"ActivosFijos\".\"actNombre\" ";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            conexion.Close();
            return ds.Tables["tabla"];
        }

        public static List<Areas> CargarComboBoxAreas()
        {
            List<Areas> lista = new List<Areas>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"areId\", \"areId\"||' - '||\"areNombre\" AS NombreDelArea ";
            cadenaSql += "FROM \"Areas\" ";
            cadenaSql += "ORDER BY SUBSTR(\"areNombre\", POSITION(' - ' IN \"areNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Areas pAreas = new Areas
                {
                    AreId = Convert.ToInt32(dr[0]),
                    AreNombre = Convert.ToString(dr[1])
                };
                lista.Add(pAreas);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }

        public static List<PlanCuentas> CargarComboBoxPlanCuentas()
        {
            List<PlanCuentas> lista = new List<PlanCuentas>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"pctId\",\"pctCuenta\"||' - '||\"pctNombre\"||' - ['||\"pctVidaUtilAnios\"||'] ' AS NombreDelArea ";
            cadenaSql += "FROM \"PlanCuentas\" ";
            cadenaSql += "ORDER BY SUBSTR(\"pctNombre\", POSITION(' - ' IN \"pctNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                PlanCuentas pPlanCuentas = new PlanCuentas
                {
                    PctId = Convert.ToInt32(dr[0]),
                    PctNombre = Convert.ToString(dr[1]),
                };
                lista.Add(pPlanCuentas);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }

        public static List<Empleados> CargarComboBoxEmpleados()
        {
            List<Empleados> lista = new List<Empleados>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"eplId\", \"eplCedula\"||' - '||\"eplNombre\" AS NombreDelEmpleado ";
            cadenaSql += "FROM \"Empleados\" WHERE \"eplId\" > 0 ";
            cadenaSql += "ORDER BY SUBSTR(\"eplNombre\", POSITION(' - ' IN \"eplNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Empleados pEmpleados = new Empleados
                {
                    EplId = Convert.ToInt32(dr[0]),
                    EplNombre = Convert.ToString(dr[1])
                };
                lista.Add(pEmpleados);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }


        public static List<Proveedores> CargarComboBoxProveedores()
        {
            List<Proveedores> lista = new List<Proveedores>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"proId\", \"proRuc\"||' - '||\"proNombre\" AS NombreDelProveedor ";
            cadenaSql += "FROM \"Proveedores\" ";
            cadenaSql += "ORDER BY SUBSTR(\"proNombre\", POSITION(' - ' IN \"proNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Proveedores pProveedores = new Proveedores
                {
                    ProId = Convert.ToInt32(dr[0]),
                    ProNombre = Convert.ToString(dr[1])
                };
                lista.Add(pProveedores);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }

        public static List<Empresas> CargarComboBoxEmpresas()
        {
            List<Empresas> lista = new List<Empresas>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"empId\", \"empId\"||' - '||\"empNombre\" AS NombreDeLaEmpresa ";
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

        public static List<Custodios> CargarComboBoxCustodios()
        {
            List<Custodios> lista = new List<Custodios>();
            NpgsqlConnection conexion = ClsObtenerConexion.Conexion();
            conexion.Open();
            string cadenaSql = null;
            cadenaSql += "SELECT \"eplId\", \"eplCedula\"||' - '||\"eplNombre\" AS NombreDelEmpleado ";
            cadenaSql += "FROM \"Empleados\" ";
            cadenaSql += "WHERE \"eplRucPatronal\" != '1705488029001' ";
            cadenaSql += "ORDER BY SUBSTR(\"eplNombre\", POSITION(' - ' IN \"eplNombre\"))";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Custodios pCustodios = new Custodios
                {
                    EplId = Convert.ToInt32(dr[0]),
                    EplNombre = Convert.ToString(dr[1])
                };
                lista.Add(pCustodios);
            }
            dr.Close();
            conexion.Close();
            //cb.SelectedIndex = 0;
            return lista;
        }


        public DataTable Buscar(string nombre, string area, string estado, string custodio)
        {
            conexion.Open();
            string cadenaSql = ConsultaSql();

            if (nombre != "" && area != "0" && estado != "<<< TODOS >>>" && custodio != "0")
                cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE '%{0}%' AND \"Areas\".\"areId\" = '{1}' AND \"ActivosFijos\".\"actEstado\" LIKE '{2}%' AND \"ActivosFijos\".\"eplCedula\" LIKE '{3}%' ";
            else
            {
                if (nombre != "" && area != "0" && estado != "<<< TODOS >>>" && custodio == "0")
                    cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE '%{0}%' AND \"Areas\".\"areId\" = '{1}' AND \"ActivosFijos\".\"actEstado\" LIKE '{2}%' ";
                else
                {
                    if (nombre != "" && area != "0" && estado == "<<< TODOS >>>" && custodio == "0")
                        cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE '%{0}%' AND \"Areas\".\"areId\" = '{1}' ";
                    else
                    {
                        if (nombre != "" && area == "0" && estado == "<<< TODOS >>>" && custodio == "0")
                            cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE '%{0}%' ";
                        else
                        {
                            if (nombre != "" && area == "0" && estado != "<<< TODOS >>>" && custodio == "0")
                                cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE '%{0}%' AND \"ActivosFijos\".\"actEstado\" LIKE '{2}%' ";
                            else
                            {
                                if (nombre != "" && area == "0" && estado == "<<< TODOS >>>" && custodio != "0")
                                    cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE '%{0}%' AND \"ActivosFijos\".\"eplCedula\" LIKE '{3}%' ";
                                else
                                {
                                    if (nombre == "" && area == "0" && estado == "<<< TODOS >>>" && custodio == "0")
                                        cadenaSql += "WHERE UPPER(\"ActivosFijos\".\"actNombre\") LIKE UPPER('%{0}%') ";
                                    else
                                    {
                                        if (nombre == "" && area == "0" && estado == "<<< TODOS >>>" && custodio != "0")
                                            cadenaSql += "WHERE \"ActivosFijos\".\"eplCedula\" LIKE '{3}%'  ";
                                        else
                                        {
                                            if (nombre == "" && area == "0" && estado != "<<< TODOS >>>" && custodio != "0")
                                                cadenaSql += "WHERE \"ActivosFijos\".\"actEstado\" LIKE '{2}%' AND \"ActivosFijos\".\"eplCedula\" LIKE '{3}%' ";
                                            else
                                            {
                                                if (nombre == "" && area != "0" && estado != "<<< TODOS >>>" && custodio != "0")
                                                    cadenaSql += "WHERE \"Areas\".\"areId\" = '{1}' AND \"ActivosFijos\".\"actEstado\" LIKE '{2}%' AND \"ActivosFijos\".\"eplCedula\" LIKE '{3}%' ";
                                                else
                                                {
                                                    if (nombre == "" && area != "0" && estado != "<<< TODOS >>>" && custodio == "0")
                                                        cadenaSql += "WHERE \"Areas\".\"areId\" = '{1}' AND \"ActivosFijos\".\"actEstado\" LIKE '{2}%' ";
                                                    else
                                                    {
                                                        if (nombre == "" && area == "0" && estado != "<<< TODOS >>>" && custodio == "0")
                                                            cadenaSql += "WHERE \"ActivosFijos\".\"actEstado\" LIKE '{2}%' ";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            cadenaSql += "ORDER BY \"ActivosFijos\".\"actNombre\" ";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format(cadenaSql, nombre, area, estado, custodio), conexion);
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
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(\"actId\") FROM \"ActivosFijos\""), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();
            return secId;
        }

        public string SecuenciaArchivo()
        {
            conexion.Open();
            string secId = null;
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT max(substring(\"actArchivo\",2,4)) FROM \"ActivosFijos\""), conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                secId = dr[0].ToString();
            }
            dr.Close();
            conexion.Close();

            int secNewArch = Convert.ToInt32(secId) + 1;
            string nombreArchivo = "A" + string.Format("{0:0000}", secNewArch);
            return nombreArchivo;
        }

        public bool Insertar(string actId,
                             string actCodBarra,
                             string actArchivo,
                             string actCantidad,
                             string actNombre,
                             string actReferencia,
                             string actObservaciones,
                             string areId,
                             string pctCuenta,
                             string eplCedula,
                             string actFactura,
                             DateTime actFechaCompra,
                             string proRuc,
                             double actValorBase0,
                             double actValorBaseIva,
                             double actPctjeIva,
                             double actValorIva,
                             double actValorTotal,
                             double actDepreDiaria,
                             double actDepreAcumulada,
                             double actValorActual,
                             DateTime actFinVidaUtil,
                             DateTime actFechaCorteDepre,
                             string actDepreciable,
                             string actEstado,
                             string empId,
                             string pctVidaUtilAnios)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "INSERT INTO \"ActivosFijos\" (";
            cadenaSql += "\"actId\", ";
            cadenaSql += "\"actCodBarra\", ";
            cadenaSql += "\"actArchivo\", ";
            cadenaSql += "\"actCantidad\", ";
            cadenaSql += "\"actNombre\", ";
            cadenaSql += "\"actReferencia\", ";
            cadenaSql += "\"actObservaciones\", ";
            cadenaSql += "\"areId\", ";
            cadenaSql += "\"pctCuenta\", ";
            cadenaSql += "\"eplCedula\", ";
            cadenaSql += "\"actFactura\", ";
            cadenaSql += "\"actFechaCompra\", ";
            cadenaSql += "\"proRuc\", ";
            cadenaSql += "\"actValorBase0\", ";
            cadenaSql += "\"actValorBaseIva\", ";
            cadenaSql += "\"actPctjeIva\", ";
            cadenaSql += "\"actValorIva\", ";
            cadenaSql += "\"actValorTotal\", ";
            cadenaSql += "\"actDepreDiaria\", ";
            cadenaSql += "\"actDepreAcumulada\", ";
            cadenaSql += "\"actValorActual\", ";
            cadenaSql += "\"actFinVidaUtil\", ";
            cadenaSql += "\"actFechaCorteDepre\", ";
            cadenaSql += "\"actDepreciable\", ";
            cadenaSql += "\"actEstado\", ";
            cadenaSql += "\"pctVidaUtilAnios\", ";
            cadenaSql += "\"empId\" ";
            cadenaSql += ")";
            cadenaSql += "VALUES('";
            cadenaSql += actId + "', '";
            cadenaSql += actCodBarra + "', '";
            cadenaSql += actArchivo + "', '";
            cadenaSql += actCantidad + "', '";
            cadenaSql += actNombre + "', '";
            cadenaSql += actReferencia + "', '";
            cadenaSql += actObservaciones + "', '";
            cadenaSql += areId + "', '";
            cadenaSql += pctCuenta + "', '";
            cadenaSql += eplCedula + "', '";
            cadenaSql += actFactura + "', '";
            cadenaSql += actFechaCompra.ToString() + "', '";
            cadenaSql += proRuc + "', '";
            cadenaSql += actValorBase0.ToString() + "', '";
            cadenaSql += actValorBaseIva.ToString() + "', '";
            cadenaSql += actPctjeIva.ToString() + "', '";
            cadenaSql += actValorIva.ToString() + "', '";
            cadenaSql += actValorTotal.ToString() + "', '";
            cadenaSql += actDepreDiaria.ToString() + "', '";
            cadenaSql += actDepreAcumulada.ToString() + "', '";
            cadenaSql += actValorActual.ToString() + "', '";
            cadenaSql += actFinVidaUtil.ToString() + "', '";
            cadenaSql += actFechaCorteDepre.ToString() + "', '";
            cadenaSql += actDepreciable + "', '";
            cadenaSql += actEstado + "', '";
            cadenaSql += pctVidaUtilAnios + "', '";
            cadenaSql += empId + "')";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Eliminar(string actId)
        {
            conexion.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("DELETE FROM \"ActivosFijos\" WHERE \"actId\" = '{0}'", actId), conexion);
            int filasAfectadas = cmd.ExecuteNonQuery();
            conexion.Close();
            if (filasAfectadas > 0)
                return true;
            else
                return false;
        }

        public bool Actualizar(string actId,
                               string actArchivo,
                               string actCantidad,
                               string actNombre,
                               string actReferencia,
                               string actObservaciones,
                               string areId,
                               string pctCuenta,
                               string cusCedula,
                               string actFactura,
                               DateTime actFechaCompra,
                               string proRuc,
                               double actValorBase0,
                               double actValorBaseIva,
                               double actPctjeIva,
                               double actValorIva,
                               double actValorTotal,
                               double actDepreDiaria,
                               double actDepreAcumulada,
                               double actValorActual,
                               string actDepreciable,
                               string actEstado,
                               string pctVidaUtilAnios,
                               string empId)
        {
            conexion.Open();
            cadenaSql = null;
            cadenaSql += "UPDATE \"ActivosFijos\" SET ";
            cadenaSql += "\"actArchivo\" = '" + actArchivo + "', ";
            cadenaSql += "\"actCantidad\" = '" + actCantidad + "', ";
            cadenaSql += "\"actNombre\" = '" + actNombre + "', ";
            cadenaSql += "\"actReferencia\" = '" + actReferencia + "', ";
            cadenaSql += "\"actObservaciones\" = '" + actObservaciones + "', ";
            cadenaSql += "\"areId\" = '" + areId + "', ";
            cadenaSql += "\"pctCuenta\" = '" + pctCuenta + "', ";
            cadenaSql += "\"eplCedula\" = '" + cusCedula + "', ";
            cadenaSql += "\"actFactura\" = '" + actFactura + "', ";
            cadenaSql += "\"actFechaCompra\" = '" + actFechaCompra.ToString() + "', ";
            cadenaSql += "\"proRuc\" = '" + proRuc + "', ";
            cadenaSql += "\"actValorBase0\" = '" + actValorBase0.ToString() + "', ";
            cadenaSql += "\"actValorBaseIva\" = '" + actValorBaseIva.ToString() + "', ";
            cadenaSql += "\"actPctjeIva\" = '" + actPctjeIva.ToString() + "', ";
            cadenaSql += "\"actValorIva\" = '" + actValorIva.ToString() + "', ";
            cadenaSql += "\"actValorTotal\" = '" + actValorTotal.ToString() + "', ";
            cadenaSql += "\"actDepreDiaria\" = '" + actDepreDiaria.ToString() + "', ";
            cadenaSql += "\"actDepreAcumulada\" = '" + actDepreAcumulada.ToString() + "', ";
            cadenaSql += "\"actValorActual\" = '" + actValorActual.ToString() + "', ";
            cadenaSql += "\"actDepreciable\" = '" + actDepreciable + "', ";
            cadenaSql += "\"actEstado\" = '" + actEstado + "', ";
            cadenaSql += "\"pctVidaUtilAnios\" = '" + pctVidaUtilAnios + "', ";
            cadenaSql += "\"empId\" = '" + empId + "' ";
            cadenaSql += "WHERE \"actId\" = '" + actId + "'";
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
            foreach (var combo in gb.Controls)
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
        }

        public void Recalcular(DateTime fechaCorte)
        {
            string cadenaSql = null;

            conexion.Open();
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actFechaCorteDepre\" = '" + fechaCorte + "'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actVidaUtilMeses\" = 12 * \"pctVidaUtilAnios\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actVidaUtilDias\" = \"actFinVidaUtil\" - \"actFechaCompra\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actFinVidaUtil\" = (365 * \"pctVidaUtilAnios\") + \"actFechaCompra\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actTiempoDepreDias\" = \"actFechaCorteDepre\" - \"actFechaCompra\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actPorDepreDias\" = \"actVidaUtilDias\" - \"actTiempoDepreDias\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actDepreDiaria\" = \"actValorTotal\" / \"actVidaUtilDias\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actDepreAcumulada\" = \"actDepreDiaria\" * \"actTiempoDepreDias\" WHERE \"actDepreciable\" = 'S'; ";
            cadenaSql += "UPDATE \"ActivosFijos\" SET \"actValorActual\" = \"actValorTotal\" - \"actDepreAcumulada\" WHERE \"actDepreciable\" = 'S'; ";

            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public string Calcular()
        {
            string cadenaSql = null;

            conexion.Open();
            string totales = "";
            cadenaSql += "SELECT ";
            cadenaSql += "ROUND(SUM(\"actValorTotal\"), 2) AS v0 ";
            cadenaSql += "FROM \"ActivosFijos\" ";
            cadenaSql += "WHERE \"actEstado\" = 'ACTIVO'; ";
            NpgsqlCommand cmd = new NpgsqlCommand(cadenaSql, conexion);
            NpgsqlDataReader dr = cmd.ExecuteReader();

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    totales += dr[0].ToString() + "|";
                }
                dr.Close();

                cadenaSql = null;
                cadenaSql += "SELECT ";
                cadenaSql += "ROUND(SUM(\"actValorTotal\"), 2) AS v1, ";
                cadenaSql += "ROUND(SUM(\"actDepreDiaria\"), 2) AS v2, ";
                cadenaSql += "ROUND(SUM(\"actDepreAcumulada\"), 2) AS v3, ";
                cadenaSql += "ROUND(SUM(\"actValorActual\"), 2) AS v4 ";
                cadenaSql += "FROM \"ActivosFijos\" ";
                cadenaSql += "WHERE \"actEstado\" = 'ACTIVO' AND \"actDepreciable\" = 'S' ";
                NpgsqlCommand cmd1 = new NpgsqlCommand(cadenaSql, conexion);
                NpgsqlDataReader dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    totales += dr1[0].ToString() + "|";
                    totales += dr1[1].ToString() + "|";
                    totales += dr1[2].ToString() + "|";
                    totales += dr1[3].ToString() + "|";
                }
                dr1.Close();
            }
            else
            {
                totales = "";
            }
            conexion.Close();
            return totales;

        }

        public string BuscarArchivo(string arch)
        {
            conexion.Open();
            string rpt = "";
            NpgsqlCommand cmd = new NpgsqlCommand(string.Format("SELECT \"actArchivo\" FROM \"ActivosFijos\" WHERE \"actArchivo\" = '" + arch + "'"), conexion);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds, "tabla");
            da.Dispose();
            cmd.Dispose();
            conexion.Close();

            int filasRecuperadas = ds.Tables[0].Rows.Count;
            return filasRecuperadas == 0 ? "NoExiste" : rpt; ;
        }
    }
}
