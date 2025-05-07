using DocumentsManager.Clases;
using Npgsql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DocumentsManager.Formularios
{
    public partial class FrmMantenimientoVacaciones : Form
    {
        public string opcion = null;
        public string cedula = null;
        public int diasAdiOld = 0;

        readonly ClsQueryVacaciones sql = new ClsQueryVacaciones();
        readonly ClsEjecutarStoreProcedure sp = new ClsEjecutarStoreProcedure();

        public FrmMantenimientoVacaciones()
        {
            InitializeComponent();
            CargarComboBox();
        }

        public void CargarComboBox()
        {
            CmbSolicitudNombre.DataSource = ClsQueryVacaciones.CargarComboBoxRegistroNombre();
            CmbSolicitudNombre.DisplayMember = "empNombre";
            CmbSolicitudNombre.ValueMember = "empId";

            CmbDetalleFiltroBuscar.DataSource = ClsQueryVacaciones.CargarComboBoxFiltroRegistroNombre();
            CmbDetalleFiltroBuscar.DisplayMember = "empNombre";
            CmbDetalleFiltroBuscar.ValueMember = "empId";

            CmbDiasAdiNombre.DataSource = ClsQueryVacaciones.CargarComboBoxRegistroNombre();
            CmbDiasAdiNombre.DisplayMember = "empNombre";
            CmbDiasAdiNombre.ValueMember = "empId";
        }

        //public void CargarColumnaComboBox(string cedula)
        //{
        //    CmbPeriodo.DataSource = ClsQueryVacaciones.CargarComboBoxPeriodoVacaciones(cedula);
        //    CmbPeriodo.DisplayMember = "perDesdeHasta";
        //    CmbPeriodo.ValueMember = "perId";
        //}

        private void FrmMantenimientoVacaciones_Load(object sender, EventArgs e)
        {
            BtnDetalleGrabar.Visible = false;
            BtnDetalleReportes.Visible = false;

            BtnRegistroCancelar.Visible = false;
            BtnImprimirSolicitud.Visible = false;

            CmbSolicitudNombre.SelectedIndex = -1;
            CmbDiasAdiNombre.SelectedIndex = -1;
            CmbDetalleFiltroBuscar.SelectedIndex = -1;

            DtpRegistroFechaEntrada.Value = Convert.ToDateTime("1900/01/01");
            DtpRegistroFechaHasta.Value = DateTime.Today;
            DtpRegistroFechaDesde.Value = DateTime.Today;
            DtpDetalleFechaDesde.Value = DateTime.Today;
            DtpDetalleFechaHasta.Value = DateTime.Today;
            TxtDiasAdicionales.Text = "";

            //Llama al Procedimiento almacenado (SP_Gestionar_Vacaciones)
            //el cual calcula la siguientes informacion:
            //Recalcula la antiguedad del empleado.
            //Separa solo los años y almacena en la tabla Empleados.
            //Recalcula dias adicionales por anio.
            //Carga las vacaciones cuando se cumple el año

            sp.GestionarVacaciones();

            //Recalcula la antiguedad del empleado
            //sql.RecalcularAntiguedadEmpleado();

            //Cargar el DataGrid
            DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();

            //Separa solo los años y almacena en la tabla Empleados
            //foreach (DataGridViewRow Row in DgvResumenVacaciones.Rows)
            //{
            //    string valorcedula = Convert.ToString(Row.Cells["Cedula"].Value).Trim();
            //    string valorantiguedad = Convert.ToString(Row.Cells["Antiguedad"].Value).Trim();
            //    bool existe = false;
            //    string dato = "0";
            //    string[] vector = valorantiguedad.ToString().Trim().Split(' ');

            //    foreach (var elemento in vector)
            //    {
            //        if (elemento == "years" || elemento == "year")
            //        {
            //            dato = vector[0];
            //            existe = true;
            //            break;
            //        }
            //    }

            //    if (existe == true)
            //        dato = vector[0];
            //    else
            //        dato = "0";

            //    sql.SeparaSoloAnioAntiguedad(valorcedula, dato);

            //}

            //Cargar el DataGrid
            //DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();

            //Recalcula dias adicionales por anio
            //foreach (DataGridViewRow Row in DgvResumenVacaciones.Rows)
            //{
            //    string valorcedula = Convert.ToString(Row.Cells["Cedula"].Value).Trim();
            //    string aniosantiguedad = Convert.ToString(Row.Cells["SoloAnios"].Value).Trim();
            //    string diasadixanio = sql.ConsultarDiasAdicionalesPorAnio(aniosantiguedad);

            //    sql.ObtenerDiasAdiPorAnio(valorcedula, diasadixanio);
            //}


            //Carga las vacaciones cuando se cumple el año
            //IMPORTANTE: cuando inicia un nuevo año hay que reeplazar en la tabla Empleados
            //            atributo eplCargaAnual con (false) a todos los empleados, desde
            //            el PgAdmin
            //foreach (DataGridViewRow Row in DgvResumenVacaciones.Rows)
            //{
            //    string valorcedula = Convert.ToString(Row.Cells["Cedula"].Value).Trim();
            //    string diasadixanio = Convert.ToString(Row.Cells["DiasAdiPorAnio"].Value).Trim();
            //    string diaspendiente = Convert.ToString(Row.Cells["DiasPendiente"].Value).Trim();
            //    DateTime ingreso = Convert.ToDateTime(Row.Cells["Entrada"].Value);
            //    bool cargaanual = Convert.ToBoolean(Row.Cells["CargaAnual"].Value);

            //    if (cargaanual == false)
            //    {
            //        if (DateTime.Now.Month >= ingreso.Month   && DateTime.Now.Day >= ingreso.Day)
            //        {
            //            sql.CargarDiasVacacionesPeriodo(valorcedula, diasadixanio, diaspendiente);
            //        }
            //    }
            //}

            BtnDiasAdiImprimir.Visible = false;
            BtnDiasAdiCancelar.Visible = false;
            TxtDiasAdiObservaciones.Enabled = false;
            TxtDiasAdicionales.Enabled = false;
        }

        private void BtnFiltroEmpleadoBuscar_Click(object sender, EventArgs e)
        {
            if (TxtFiltroEmpleadoBuscar.Text != "")
            {
                DgvResumenVacaciones.DataSource = sql.Buscar(TxtFiltroEmpleadoBuscar.Text);
            }
            else
            {
                DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();
            }

        }

        private void CmbSolicitudNombre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbSolicitudNombre.SelectedIndex != -1)
            {
                DtpRegistroFechaDesde.Enabled = true;
                DtpRegistroFechaHasta.Enabled = true;
                //BtnImprimirSolicitud.Visible = true;

                string[] ced = CmbSolicitudNombre.Text.ToString().Trim().Split('-');
                cedula = ced[0].Trim();

                foreach (DataGridViewRow Row in DgvResumenVacaciones.Rows)
                {
                    string valor = Convert.ToString(Row.Cells["Cedula"].Value).Trim();

                    if (valor == cedula && cedula != "")
                    {
                        TxtRegistroAniosAntiguedad.Text = Convert.ToString(Row.Cells["Antiguedad"].Value);
                        DtpRegistroFechaEntrada.Value = Convert.ToDateTime(Row.Cells["Entrada"].Value);
                        TxtRegistroDiasAdiPorAnio.Text = Convert.ToString(Row.Cells["DiasAdiPorAnio"].Value).Trim();
                        TxtRegistroDiasPorTomar.Text = Convert.ToString(Row.Cells["DiasPendiente"].Value).Trim();
                        break;
                    }
                }

                BtnRegistroCancelar.Visible = true;
            }
            else 
            {
                DtpRegistroFechaDesde.Enabled = false;
                DtpRegistroFechaHasta.Enabled = false;
                BtnImprimirSolicitud.Visible = false;
            }
        }

        private void BtnImprimirSolicitud_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Confirma la impresión de la Solicitud de Vacaciiones...?", "Advertencia!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                Decimal sumaDxT = Convert.ToDecimal(TxtRegistroDiasPorTomar.Text.Trim());
                Decimal sumaDT = Convert.ToDecimal(TxtRegistroDiasTomados.Text.Trim());

                //foreach (DataGridViewRow row in DgvRegistroVacaciones.Rows)
                //{
                //    sumaDxT += Convert.ToInt32(row.Cells[2].Value);
                //    sumaDT += Convert.ToInt32(row.Cells[3].Value);
                //}
                Decimal totalDP = sumaDxT - sumaDT;

                //Grabar datos del Grid en la BDD
                string secMax = sql.SecuenciaIdVacaciones();
                Int32 secNew = Convert.ToInt32(secMax) + 1;
                TxtRegistroId.Text = secNew.ToString();

                string[] ced = CmbSolicitudNombre.Text.ToString().Trim().Split('-');
                string cedula = ced[0].Trim();
                string nombre = ced[1].Trim();
                bool diasAdi = false;

                try
                {
                    sql.InsertarVacaciones(secNew.ToString(),
                                            cedula,
                                            Convert.ToDateTime(DtpRegistroFechaDesde.Value),
                                            Convert.ToDateTime(DtpRegistroFechaHasta.Value),
                                            TxtRegistroDiasPorTomar.Text.Trim(),
                                            TxtRegistroDiasTomados.Text.Trim(),
                                            TxtRegistroObservaciones.Text.Trim(),
                                            TxtRegistroDiasAdiPorAnio.Text.Trim(),
                                            TxtRegistroAniosAntiguedad.Text.Trim(),
                                            totalDP, diasAdi);

                }
                catch (Exception)
                {
                    MessageBox.Show("Error al grabar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                //Imprimir solicitud

                FrmReporteVacacionesSolicitud rpt = new FrmReporteVacacionesSolicitud();

                //Cargar el DataSet DsVacacionesSolicitud
                DataTable tablaResultado = sql.MostrarSolicitud(secNew);

                for (int i = 0; i < tablaResultado.Rows.Count; i++)
                {
                    ClsDatosVacacionesSolicitud data = new ClsDatosVacacionesSolicitud
                    {
                        VacId = Convert.ToInt32(tablaResultado.Rows[i]["vacId"]),
                        EplCedula = Convert.ToString(tablaResultado.Rows[i]["eplCedula"]),
                        EplNombre = Convert.ToString(tablaResultado.Rows[i]["eplNombre"]),
                        EplFechaEntrada = Convert.ToDateTime(tablaResultado.Rows[i]["eplFechaEntrada"]),
                        EplAntiguedad = Convert.ToString(tablaResultado.Rows[i]["eplAntiguedad"]),
                        VacDiasAdiPorAnio = Convert.ToInt32(tablaResultado.Rows[i]["vacDiasAdiPorAnio"]),
                        VacFechaDesde = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaDesde"]),
                        VacFechaHasta = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaHasta"]),
                        VacDiasPendiente = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasPendiente"]),
                        VacDiasTomados = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasTomados"]),
                        VacDiasSaldo = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasSaldo"]),
                        VacObservaciones = Convert.ToString(tablaResultado.Rows[i]["vacObservaciones"]),
                        EmpRuc = Convert.ToString(tablaResultado.Rows[i]["empRuc"]),
                        EmpNombre = Convert.ToString(tablaResultado.Rows[i]["empNombre"]),
                        VacFechaProceso = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaProceso"]),
                    };

                    rpt.DatosVS.Add(data);
                }
                rpt.ShowDialog();

                BtnRegistroCancelar.PerformClick();

                DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();
            }
        }

        private void DtpFechaSalida_Validated(object sender, EventArgs e)
        {
            if (DtpRegistroFechaDesde.Value <= DtpRegistroFechaHasta.Value)
            {
                DateTime salehasta = DtpRegistroFechaHasta.Value.AddDays(1);
                TimeSpan dias = salehasta - DtpRegistroFechaDesde.Value;
                TxtRegistroDiasTomados.Text = (dias.Days).ToString();

                if (Convert.ToDecimal(dias.Days) > Convert.ToDecimal(TxtRegistroDiasPorTomar.Text))
                {
                    //MessageBox.Show("Los Dias Solicitados sobrepasan a los Dias por Tomar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //DtpRegistroFechaSalida.Focus();
                }
            }
            else
            {
                MessageBox.Show("La fecha DESDE debe ser menor o igual a la fecha HASTA ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaDesde.Focus();
            }
        }

        private void DtpFechaRetorno_Validated(object sender, EventArgs e)
        {
            if (DtpRegistroFechaHasta.Value >= DtpRegistroFechaDesde.Value)
            {
                DateTime salehasta = DtpRegistroFechaHasta.Value.AddDays(1);
                TimeSpan dias = salehasta - DtpRegistroFechaDesde.Value;
                TxtRegistroDiasTomados.Text = (dias.Days).ToString();

                if (Convert.ToDecimal(dias.Days) > Convert.ToDecimal(TxtRegistroDiasPorTomar.Text))
                {
                    //MessageBox.Show("Los Dias Solicitados sobrepasan a los Dias por Tomar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //DtpRegistroFechaRetorno.Focus();
                }
            }
            else
            {
                MessageBox.Show("La fecha HASTA debe ser mayor o igual a la fecha DESDE ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaHasta.Focus();
            }
        }

        private void BtnFiltroDetalleBuscar_Click(object sender, EventArgs e)
        {
            if (CmbDetalleFiltroBuscar.SelectedIndex != -1)
            {
                string[] ced = CmbDetalleFiltroBuscar.Text.ToString().Trim().Split('-');
                string cedula = ced[0].Trim();

                DgvVacacionesDetalle.DataSource = sql.BuscarVacaciones(cedula);
                CmbDetalleFiltroBuscar.SelectedIndex = -1;
                if (DgvVacacionesDetalle.RowCount > 1)
                    BtnDetalleReportes.Visible = true;
                else
                    BtnDetalleReportes.Visible = false;
            }
            else
            {
                //DgvVacacionesDetalle.DataSource = sql.MostrarDatosVacaciones();
                BtnDetalleReportes.Visible = false;
            }

        }

        private void BtnRegistroCancelar_Click(object sender, EventArgs e)
        {
            BtnRegistroCancelar.Visible = false;

            TxtRegistroId.Text = "";
            CmbSolicitudNombre.SelectedIndex = -1;
            DtpRegistroFechaEntrada.Value = Convert.ToDateTime("1900/01/01");
            DtpRegistroFechaHasta.Value = DateTime.Today;
            DtpRegistroFechaDesde.Value = DateTime.Today;
            TxtRegistroAniosAntiguedad.Text = "";
            TxtRegistroDiasTomados.Text = "";
            TxtRegistroDiasPorTomar.Text = "";
            TxtRegistroObservaciones.Text = "";

            //Limpiar el Grid
            ////DgvRegistroVacaciones.Rows.Clear();
            BtnImprimirSolicitud.Visible = false;
            ////DgvRegistroVacaciones.Enabled = true;
        }

        private void CmbDiasAdiNombre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbDiasAdiNombre.SelectedIndex != -1)
            {
                string[] ced = CmbDiasAdiNombre.Text.ToString().Trim().Split('-');
                cedula = ced[0].Trim();

                // Obtener datos de la BBDD
                foreach (DataGridViewRow Row in DgvResumenVacaciones.Rows)
                {
                    string valor = Convert.ToString(Row.Cells["Cedula"].Value).Trim();

                    if (valor == cedula && cedula != "")
                    {
                        string ant = Convert.ToString(Row.Cells["Antiguedad"].Value).Trim();
                        _ = ant.Split(' ');
                        //TxtRegistroAntiguedadAnios.Text = ant.Trim();
                        DtpDiasAdiFechaEntrada.Value = Convert.ToDateTime(Row.Cells["Entrada"].Value);
                        TxtDiasAdiAntiguedad.Text = Convert.ToString(Row.Cells["Antiguedad"].Value).Trim();
                        TxtDiasAdiPorAnio.Text = Convert.ToString(Row.Cells["DiasAdiPorAnio"].Value).Trim();
                        TxtDiasAdiPorTomar.Text = Convert.ToString(Row.Cells["DiasPendiente"].Value).Trim();
                        break;
                    }
                }

                TxtDiasAdiObservaciones.Enabled = true;
                TxtDiasAdicionales.Enabled = true;
                TxtDiasAdicionales.Enabled = true;
                BtnDiasAdiCancelar.Visible = true;
                //BtnDiasAdiImprimir.Visible = true;

                //Cargar ComboBox de Periodos
                ////CmbDiasAdiPeriodo.DataSource = ClsQueryVacaciones.CargarComboBoxPeriodo(cedula);
                ////CmbDiasAdiPeriodo.DisplayMember = "perDesdeHasta";
                ////CmbDiasAdiPeriodo.ValueMember = "perId";

                ////CmbDiasAdiPeriodo.Text = "";
                ////CmbDiasAdiPeriodo.SelectedIndex = -1;

                //Limpiar el Grid
                ////DgvDiasAdiVacaciones.Rows.Clear();

                //Carga el Grid con los datos del periodo(s)
                //DataTable tablaCargada = sql.MostrarDatosPeriodoDiasAdi(cedula);

                //foreach (DataRow item in tablaCargada.Rows)
                //{
                //    int n = DgvDiasAdiVacaciones.Rows.Add();
                //    DgvDiasAdiVacaciones.Rows[n].Cells[0].Value = item[0].ToString();
                //    DgvDiasAdiVacaciones.Rows[n].Cells[1].Value = item[1].ToString();
                //    DgvDiasAdiVacaciones.Rows[n].Cells[2].Value = item[2].ToString();
                //    DgvDiasAdiVacaciones.Rows[n].Cells[3].Value = item[3].ToString();
                //    DgvDiasAdiVacaciones.Rows[n].Cells[4].Value = item[4].ToString();
                //}

            }
        }

        //private void DgvDiasAdiVacaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    int totalFilas = DgvDiasAdiVacaciones.Rows.Count - 2;
        //    int filaSeleccionada = DgvDiasAdiVacaciones.CurrentRow.Index;

        //    if (e.RowIndex != -1 && e.RowIndex <= totalFilas)
        //    {
        //        if (filaSeleccionada >= 0 && filaSeleccionada <= totalFilas)
        //        {
        //            DataGridViewRow fila = DgvDiasAdiVacaciones.Rows[e.RowIndex];
        //            TxtDiasAdiId.Text = Convert.ToString(fila.Cells[0].Value);
        //            int index = CmbDiasAdiPeriodo.FindString(Convert.ToString(fila.Cells[1].Value));
        //            CmbDiasAdiPeriodo.SelectedIndex = index;
        //            TxtDiasAdiDiasXAnio.Text = Convert.ToString(fila.Cells[2].Value);
        //            TxtDiasAdicionales.Text = Convert.ToString(fila.Cells[3].Value);
        //            TxtDiasAdiObservaciones.Text = Convert.ToString(fila.Cells[4].Value);

        //            diasAdiOld = Convert.ToInt32(fila.Cells[3].Value);

        //            if (TxtDiasAdiId.Text != "")
        //            {
        //                CmbDiasAdiNombre.Enabled = false;
        //                BtnDiasAdiNuevo.Visible = false;
        //                BtnDiasAdiModificar.Visible = true;
        //                BtnDiasAdiEliminar.Visible = true;
        //            }
        //            else
        //            {
        //                BtnDiasAdiNuevo.Visible = true;
        //                BtnDiasAdiModificar.Visible = false;
        //                BtnDiasAdiEliminar.Visible = false;
        //            }
        //        }
        //        else
        //        {
        //            sql.LimpiarCampos(this, groupBox3, groupBox5);
        //        }
        //    }
        //}

        ////private void BtnDiasAdiEliminar_Click(object sender, EventArgs e)
        ////{
        ////}

        private void DtpDetalleFechaSalida_Validated(object sender, EventArgs e)
        {
            if (DtpDetalleFechaDesde.Value <= DtpDetalleFechaHasta.Value)
            {
                TimeSpan dias = DtpDetalleFechaHasta.Value - DtpDetalleFechaDesde.Value;
                TxtDetalleDiasPendiente.Text = (dias.Days).ToString();
                //if (Convert.ToInt32(dias.Days) > Convert.ToInt32(TxtRegistroDiasPorTomar.Text))
                //{
                //    MessageBox.Show("El Rango de Fechas sobrepasa a los Dias Tomados...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    DtpRegistroFechaSalida.Focus();
                //}
            }
            else
            {
                MessageBox.Show("La fecha de Salida debe ser menor o igual a la fecha de Retorno ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaDesde.Focus();
            }
        }

        private void DtpDetalleFechaRetorno_Validated(object sender, EventArgs e)
        {
            if (DtpDetalleFechaHasta.Value >= DtpDetalleFechaDesde.Value)
            {
                TimeSpan dias = DtpDetalleFechaHasta.Value - DtpDetalleFechaDesde.Value;
                TxtDetalleDiasPendiente.Text = (dias.Days).ToString();
                //if (Convert.ToInt32(dias.Days) > Convert.ToInt32(TxtRegistroDiasPorTomar.Text))
                //{
                //    MessageBox.Show("Dias Solicitados sobrepasa a los Dias Pendientes...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    DtpRegistroFechaRetorno.Focus();
                //}
            }
            else
            {
                MessageBox.Show("La fecha de Retorno debe ser mayor o igual a la fecha de Salida ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaHasta.Focus();
            }
        }

        private void DgvResumenVacaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //int totalFilas = DgvResumenVacaciones.Rows.Count - 2;
            //int filaSeleccionada = DgvResumenVacaciones.CurrentRow.Index;

            //if (e.RowIndex != -1 && e.RowIndex <= totalFilas)
            //{
            //    if (filaSeleccionada >= 0 && filaSeleccionada <= totalFilas)
            //    {
            //        //Carga el Grid
            //        DataTable tablaCargada = sql.MostrarDatosPeriodoDiasAdi(cedula);

            //        foreach (DataRow item in tablaCargada.Rows)
            //        {
            //            int n = DgvDiasAdiVacaciones.Rows.Add();
            //            DgvDiasAdiVacaciones.Rows[n].Cells[0].Value = item[0].ToString();
            //            DgvDiasAdiVacaciones.Rows[n].Cells[1].Value = item[1].ToString();
            //            DgvDiasAdiVacaciones.Rows[n].Cells[2].Value = item[2].ToString();
            //            DgvDiasAdiVacaciones.Rows[n].Cells[3].Value = item[3].ToString();
            //            DgvDiasAdiVacaciones.Rows[n].Cells[4].Value = item[4].ToString();
            //        }
            //    }
            //    else
            //    {
            //        sql.LimpiarCampos(this, groupBox2, groupBox5);
            //    }
            //}
        }

        private void BtnDetalleGrabar_Click(object sender, EventArgs e)
        {
            if (sql.Actualizar(TxtDetalleId.Text,
                   //Convert.ToDateTime(DtpDetalleFechaSalida.Value),
                   //Convert.ToDateTime(DtpDetalleFechaRetorno.Value),
                   TxtDetalleObservaciones.Text))
            {
                DgvVacacionesDetalle.DataSource = sql.MostrarDatosVacaciones();
                MessageBox.Show("Datos Modificados OK...", "Modificación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al Modificar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            BtnDetalleModificar.Visible = true;
            BtnDetalleGrabar.Visible = false;
            BtnDetalleCancelar.Visible = false;
            groupBox1.Enabled = true;
            DgvVacacionesDetalle.Enabled = true;

            DtpDetalleFechaDesde.Enabled = false;
            DtpDetalleFechaHasta.Enabled = false;
            TxtDetalleObservaciones.Enabled = false;

            TxtDetalleId.Text = "";
            DtpDetalleFechaDesde.Value = DateTime.Today;
            DtpDetalleFechaHasta.Value = DateTime.Today;
            TxtDetalleObservaciones.Text = "";

            //Limpiar el Grid
            //DgvDetallePeriodos.Rows.Clear();

        }

        private void BtnDetalleModificar_Click(object sender, EventArgs e)
        {
            if (TxtDetalleId.Text.Trim() != "")
            {
                BtnDetalleModificar.Visible = false;
                BtnDetalleGrabar.Visible = true;
                BtnDetalleCancelar.Visible = true;

                groupBox1.Enabled = false;
                DgvVacacionesDetalle.Enabled = false;

                DtpDetalleFechaDesde.Enabled = false;
                DtpDetalleFechaHasta.Enabled = false;
                TxtDetalleObservaciones.Enabled = true;

            }
            else
            {
                MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Modificacion...", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDetalleCancelar_Click(object sender, EventArgs e)
        {
            BtnDetalleReImprimir.Visible = false;
            BtnDetalleModificar.Visible = false;
            BtnDetalleGrabar.Visible = false;
            BtnDetalleCancelar.Visible = false;
            groupBox1.Enabled = true;
            DgvVacacionesDetalle.Enabled = true;

            DtpDetalleFechaDesde.Enabled = false;
            DtpDetalleFechaHasta.Enabled = false;
            TxtDetalleObservaciones.Enabled = false;

            TxtDetalleId.Text = "";
            DtpDetalleFechaDesde.Value = DateTime.Today;
            DtpDetalleFechaHasta.Value = DateTime.Today;
            TxtDetalleDiasPendiente.Text = "";
            TxtDetalleDiasTomados.Text = "";
            TxtDetalleDiasSaldo.Text = "";
            TxtDetalleObservaciones.Text = "";
        }

        ////private void BtnDiasAdiNuevo_Click(object sender, EventArgs e)
        ////{
        ////    opcion = "add";

        ////    BtnDiasAdiImprimir.Visible = true;

        ////    BtnDiasAdiCancelar.Visible = true;

        ////    CmbDiasAdiNombre.Enabled = false;

        ////    TxtDiasAdiId.Text = "";
        ////    ////CmbDiasAdiPeriodo.SelectedIndex = -1;
        ////    ////TxtDiasAdiDiasXAnio.Text = "";
        ////    TxtDiasAdicionales.Text = "";
        ////    TxtDiasAdiObservaciones.Text = "";

        ////    ////CmbDiasAdiPeriodo.Enabled = true;
        ////    ////TxtDiasAdiDiasXAnio.Enabled = false;
        ////    TxtDiasAdicionales.Enabled = true;
        ////    TxtDiasAdiObservaciones.Enabled = true;

        ////    ////DgvDiasAdiVacaciones.Enabled = false;

        ////}

        ////private void BtnDiasAdiModificar_Click(object sender, EventArgs e)
        ////{
        ////    opcion = "upd";

        ////    CmbDiasAdiNombre.Enabled = false;
        ////    BtnDiasAdiModificar.Visible = false;
        ////    BtnDiasAdiGrabar.Visible = true;
        ////    ////CmbDiasAdiPeriodo.Enabled = true;
        ////    TxtDiasAdicionales.Enabled = true;
        ////    TxtDiasAdiObservaciones.Enabled = true;

        ////}

        ////private void BtnDiasAdiEliminar_Click(object sender, EventArgs e)
        ////{
        ////    DialogResult resp = MessageBox.Show("Confirma que desea Eliminar el registro...?", "", MessageBoxButtons.YesNo);
        ////    if (resp == DialogResult.Yes)
        ////    {
        ////        if (TxtDiasAdiId.Text.Trim() != "")
        ////        {

        ////            if (Convert.ToInt32(TxtDiasAdiDiasXAnio.Text) == 0)
        ////            {
        ////                string[] ced = CmbDiasAdiNombre.Text.ToString().Trim().Split('-');
        ////                cedula = ced[0].Trim();

        ////                if (sql.EliminarDiasAdicionales(TxtDiasAdiId.Text.Trim(), cedula, Convert.ToInt32(TxtDiasAdicionales.Text.Trim())))
        ////                {
        ////                    //Limpiar el Grid
        ////                    DgvDiasAdiVacaciones.Rows.Clear();

        ////                    //Carga el Grid con los datos del periodo(s)
        ////                    DataTable tablaCargada = sql.MostrarDatosPeriodoDiasAdi(cedula);

        ////                    foreach (DataRow item in tablaCargada.Rows)
        ////                    {
        ////                        int n = DgvDiasAdiVacaciones.Rows.Add();
        ////                        DgvDiasAdiVacaciones.Rows[n].Cells[0].Value = item[0].ToString();
        ////                        DgvDiasAdiVacaciones.Rows[n].Cells[1].Value = item[1].ToString();
        ////                        DgvDiasAdiVacaciones.Rows[n].Cells[2].Value = item[2].ToString();
        ////                        DgvDiasAdiVacaciones.Rows[n].Cells[3].Value = item[3].ToString();
        ////                        DgvDiasAdiVacaciones.Rows[n].Cells[4].Value = item[4].ToString();
        ////                    }

        ////                    TxtDiasAdiId.Text = "";
        ////                    CmbDiasAdiPeriodo.SelectedIndex = -1;
        ////                    TxtDiasAdiDiasXAnio.Text = "";
        ////                    TxtDiasAdicionales.Text = "";
        ////                    TxtDiasAdiObservaciones.Text = "";

        ////                    BtnDiasAdiNuevo.Visible = true;
        ////                    BtnDiasAdiModificar.Visible = false;
        ////                    BtnDiasAdiEliminar.Visible = false;
        ////                    BtnDiasAdiGrabar.Visible = false;
        ////                    BtnDiasAdiCancelar.Visible = true;

        ////                    DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();

        ////                    MessageBox.Show("Datos Eliminados OK...", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ////                }
        ////                else
        ////                {
        ////                    MessageBox.Show("Error al Eliminar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        ////                }
        ////            }
        ////            else
        ////            {
        ////                MessageBox.Show("No se puede Eliminar el registro de Dias Por Anio sino unicamente los Dias Adicionales...", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ////            }
        ////        }
        ////        else
        ////        {
        ////            MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Modificacion...", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ////        }
        ////    }

        ////}


        private void BtnDiasAdiCancelar_Click(object sender, EventArgs e)
        {
            BtnDiasAdiImprimir.Visible = false;
            BtnDiasAdiCancelar.Visible = false;

            CmbDiasAdiNombre.Enabled = true;
            TxtDiasAdicionales.Enabled = false;
            TxtDiasAdiObservaciones.Enabled = false;

            TxtDiasAdiId.Text = "";
            TxtDiasAdiPorTomar.Text = "";
            CmbDiasAdiNombre.SelectedIndex = -1;
            TxtDiasAdicionales.Text = "";
            TxtDiasAdiObservaciones.Text = "";

        }

        private void BtnDiasAdiImprimir_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Confirma la impresión de la Solicitud de Dias Adicionales...?", "Advertencia!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                Decimal sumaDxT = Convert.ToDecimal(TxtDiasAdiPorTomar.Text.Trim());
                Decimal sumaDA = Convert.ToDecimal(TxtDiasAdicionales.Text.Trim());
                Decimal totalDP = sumaDxT + sumaDA;

                string secMax = sql.SecuenciaIdVacaciones();
                Int32 secNew = Convert.ToInt32(secMax) + 1;
                string[] ced = CmbDiasAdiNombre.Text.ToString().Trim().Split('-');
                var cedula = ced[0].Trim();
                bool diasAdi = true;

                try
                {
                    sql.InsertarVacaciones(secNew.ToString(),
                                        cedula,
                                        DateTime.Today,
                                        DateTime.Today,
                                        TxtDiasAdiPorTomar.Text.Trim(),
                                        TxtDiasAdicionales.Text.Trim(),
                                        TxtDiasAdiObservaciones.Text.Trim(),
                                        TxtDiasAdiPorAnio.Text.Trim(),
                                        TxtDiasAdiAntiguedad.Text.Trim(),
                                        totalDP, diasAdi);
                }
                catch
                {
                    MessageBox.Show("Error al Insertar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                //Imprimir solicitud

                FrmReporteVacacionesSolicitud rpt = new FrmReporteVacacionesSolicitud();

                //Cargar el DataSet DsVacacionesSolicitud
                DataTable tablaResultado = sql.MostrarSolicitud(secNew);

                for (int i = 0; i < tablaResultado.Rows.Count; i++)
                {
                    ClsDatosVacacionesSolicitud data = new ClsDatosVacacionesSolicitud
                    {
                        VacId = Convert.ToInt32(tablaResultado.Rows[i]["vacId"]),
                        EplCedula = Convert.ToString(tablaResultado.Rows[i]["eplCedula"]),
                        EplNombre = Convert.ToString(tablaResultado.Rows[i]["eplNombre"]),
                        EplFechaEntrada = Convert.ToDateTime(tablaResultado.Rows[i]["eplFechaEntrada"]),
                        EplAntiguedad = Convert.ToString(tablaResultado.Rows[i]["eplAntiguedad"]),
                        VacDiasAdiPorAnio = Convert.ToInt32(tablaResultado.Rows[i]["vacDiasAdiPorAnio"]),
                        VacFechaDesde = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaDesde"]),
                        VacFechaHasta = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaHasta"]),
                        VacDiasPendiente = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasPendiente"]),
                        VacDiasTomados = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasTomados"]),
                        VacDiasSaldo = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasSaldo"]),
                        VacObservaciones = Convert.ToString(tablaResultado.Rows[i]["vacObservaciones"]),
                        EmpRuc = Convert.ToString(tablaResultado.Rows[i]["empRuc"]),
                        EmpNombre = Convert.ToString(tablaResultado.Rows[i]["empNombre"]),
                        VacFechaProceso = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaProceso"]),
                    };

                    rpt.DatosVS.Add(data);
                }
                rpt.ShowDialog();
                
                BtnDiasAdiCancelar.PerformClick();
                DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();
            }
        }

        private void TxtDiasAdicionales_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClsObtenerConexion.ValidarNumeros(e);
        }

        private void TxtDiasAdicionales_TextChanged(object sender, EventArgs e)
        {
            if (TxtDiasAdicionales.Text.Trim() != "" && TxtDiasAdicionales.Text.Trim() != "0")
            {
                if (Convert.ToDecimal(TxtDiasAdicionales.Text.Trim()) > 0)
                {
                    BtnDiasAdiImprimir.Visible = true;
                }
                else
                {
                    BtnDiasAdiImprimir.Visible = false;
                }
            }
            else 
            {
                BtnDiasAdiImprimir.Visible = false;
            }
        }

        private void TxtRegistroObservaciones_TextChanged(object sender, EventArgs e)
        {
            if (TxtRegistroObservaciones.Text == "")
            {
                BtnImprimirSolicitud.Visible = false;
                MessageBox.Show("Es necesario ingresar una referencia para el documento...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                BtnImprimirSolicitud.Visible = true;
            }
        }

        private void TxtDiasAdiObservaciones_Validated(object sender, EventArgs e)
        {
            if (TxtDiasAdiObservaciones.Text == "")
            {
                BtnImprimirSolicitud.Visible = false;
                MessageBox.Show("Es necesario ingresar una referencia para el documento...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtDiasAdiObservaciones.Focus();
            }
            else
            {
                //BtnDiasAdiImprimir.Visible = true;
            }

        }

        private void BtnDetalleReportes_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Confirma la impresión del Detalle de Vacaciiones...?", "Advertencia!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                FrmReporteVacacionesDetalle rpt = new FrmReporteVacacionesDetalle();

                for (int i = 0; i < DgvVacacionesDetalle.Rows.Count-1; i++)
                {
                    ClsDatosVacacionesSolicitud data = new ClsDatosVacacionesSolicitud
                    {
                        VacId = Convert.ToInt32(DgvVacacionesDetalle.Rows[i].Cells[0].Value),
                        EplCedula = Convert.ToString(DgvVacacionesDetalle.Rows[i].Cells[1].Value),
                        EplNombre = Convert.ToString(DgvVacacionesDetalle.Rows[i].Cells[2].Value),
                        //EplFechaEntrada = Convert.ToDateTime(DgvVacacionesDetalle.Rows[i].Cells[3].Value),
                        //EplAntiguedad = Convert.ToString(DgvVacacionesDetalle.Rows[i].Cells[4].Value),
                        //VacDiasAdiPorAnio = Convert.ToInt32(DgvVacacionesDetalle.Rows[i].Cells[5].Value),
                        VacFechaDesde = Convert.ToDateTime(DgvVacacionesDetalle.Rows[i].Cells[3].Value),
                        VacFechaHasta = Convert.ToDateTime(DgvVacacionesDetalle.Rows[i].Cells[4].Value),
                        VacDiasPendiente = Convert.ToDecimal(DgvVacacionesDetalle.Rows[i].Cells[5].Value),
                        VacDiasTomados = Convert.ToDecimal(DgvVacacionesDetalle.Rows[i].Cells[6].Value),
                        VacDiasSaldo = Convert.ToDecimal(DgvVacacionesDetalle.Rows[i].Cells[7].Value),
                        VacObservaciones = Convert.ToString(DgvVacacionesDetalle.Rows[i].Cells[8].Value),
                        EmpRuc = Convert.ToString(DgvVacacionesDetalle.Rows[i].Cells[9].Value),
                        EmpNombre = Convert.ToString(DgvVacacionesDetalle.Rows[i].Cells[10].Value),
                        VacFechaProceso = Convert.ToDateTime(DgvVacacionesDetalle.Rows[i].Cells[11].Value),
                    };
                    rpt.DatosVS.Add(data);
                }
                rpt.ShowDialog();
                //BtnDetalleCancelar.PerformClick();
            }
        }

        private void DgvVacacionesDetalle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int totalFilas = DgvVacacionesDetalle.Rows.Count;
                int filaSeleccionada = DgvVacacionesDetalle.CurrentRow.Index;

                if (filaSeleccionada >= 0 && filaSeleccionada != totalFilas - 1)
                {
                    DataGridViewRow fila = DgvVacacionesDetalle.Rows[e.RowIndex];
                    TxtDetalleId.Text = Convert.ToString(fila.Cells[0].Value);
                    DtpDetalleFechaDesde.Value = Convert.ToDateTime(fila.Cells[3].Value);
                    DtpDetalleFechaHasta.Value = Convert.ToDateTime(fila.Cells[4].Value);
                    TxtDetalleDiasPendiente.Text = Convert.ToString(fila.Cells[5].Value);
                    TxtDetalleDiasTomados.Text = Convert.ToString(fila.Cells[6].Value);
                    TxtDetalleDiasSaldo.Text = Convert.ToString(fila.Cells[7].Value);
                    TxtDetalleObservaciones.Text = Convert.ToString(fila.Cells[8].Value);

                    BtnDetalleGrabar.Visible = true;
                    BtnDetalleModificar.Visible = true;
                    BtnDetalleCancelar.Visible = true;
                    BtnDetalleReImprimir.Visible = true;
                }
            }

            else
            {
                //sql.LimpiarCampos(this, groupBox1);
            }
        }

        private void BtnDetalleReImprimir_Click(object sender, EventArgs e)
        {
            //Re-Imprimir solicitud
            FrmReporteVacacionesSolicitud rpt = new FrmReporteVacacionesSolicitud();

            //Cargar el DataSet DsVacacionesSolicitud
            Int32 secNew = Convert.ToInt32(TxtDetalleId.Text.Trim());
            DataTable tablaResultado = sql.CargarSolicitud(secNew);

            for (int i = 0; i < tablaResultado.Rows.Count; i++)
            {
                ClsDatosVacacionesSolicitud data = new ClsDatosVacacionesSolicitud
                {
                    VacId = Convert.ToInt32(tablaResultado.Rows[i]["vacId"]),
                    EplCedula = Convert.ToString(tablaResultado.Rows[i]["vacCedula"]),
                    EplNombre = Convert.ToString(tablaResultado.Rows[i]["eplNombre"]),
                    EplFechaEntrada = Convert.ToDateTime(tablaResultado.Rows[i]["eplFechaEntrada"]),
                    EplAntiguedad = Convert.ToString(tablaResultado.Rows[i]["vacAntiguedad"]),
                    VacDiasAdiPorAnio = Convert.ToInt32(tablaResultado.Rows[i]["vacDiasAdiPorAnio"]),
                    VacFechaDesde = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaDesde"]),
                    VacFechaHasta = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaHasta"]),
                    VacDiasPendiente = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasPendiente"]),
                    VacDiasTomados = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasTomados"]),
                    VacDiasSaldo = Convert.ToDecimal(tablaResultado.Rows[i]["vacDiasSaldo"]),
                    VacObservaciones = Convert.ToString(tablaResultado.Rows[i]["vacObservaciones"]),
                    EmpRuc = Convert.ToString(tablaResultado.Rows[i]["empRuc"]),
                    EmpNombre = Convert.ToString(tablaResultado.Rows[i]["empNombre"]),
                    VacFechaProceso = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaProceso"]),
                };

                rpt.DatosVS.Add(data);
            }
            rpt.ShowDialog();

            BtnDetalleCancelar.PerformClick();
        }
    }
}