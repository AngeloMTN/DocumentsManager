using DocumentsManager.Clases;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DocumentsManager.Formularios
{
    public partial class FrmMantenimientoVacaciones : Form
    {
        public string opcion = null;
        public string cedula = null;
        public int diasAdiOld = 0;

        readonly ClsQueryVacaciones sql = new ClsQueryVacaciones();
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
            BtnResumenReportes.Visible = false;
            BtnDetalleGrabar.Visible = false;

            BtnRegistroCancelar.Visible = false;
            BtnImprimirSolicitud.Visible = false;

            CmbSolicitudNombre.SelectedIndex = -1;
            CmbDiasAdiNombre.SelectedIndex = -1;
            CmbDetalleFiltroBuscar.SelectedIndex = -1;

            DtpRegistroFechaEntrada.Value = Convert.ToDateTime("1900/01/01");
            DtpRegistroFechaRetorno.Value = DateTime.Today;
            DtpRegistroFechaSalida.Value = DateTime.Today;
            DtpDetalleFechaSalida.Value = DateTime.Today;
            DtpDetalleFechaRetorno.Value = DateTime.Today;

            sql.RecalcularVacaciones();

            DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();

            DgvDetalleVacaciones.DataSource = sql.MostrarDatosVacaciones();

            BtnDiasAdiGrabar.Visible = false;
            BtnDiasAdiCancelar.Visible = true;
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
                DtpRegistroFechaSalida.Enabled = true;
                DtpRegistroFechaRetorno.Enabled = true;
                BtnImprimirSolicitud.Visible = true;

                string[] ced = CmbSolicitudNombre.Text.ToString().Trim().Split('-');
                cedula = ced[0].Trim();

                foreach (DataGridViewRow Row in DgvResumenVacaciones.Rows)
                {
                    string valor = Convert.ToString(Row.Cells["Cedula"].Value).Trim();

                    if (valor == cedula && cedula != "")
                    {
                        string ant = Convert.ToString(Row.Cells["Antiguedad"].Value).Trim();
                        string[] antig = ant.Split(' ');
                        //TxtRegistroAniosAntiguedad.Text = antig[0].Trim();
                        TxtRegistroAniosAntiguedad.Text = ant.Trim();
                        DtpRegistroFechaEntrada.Value = Convert.ToDateTime(Row.Cells["Entrada"].Value);
                        TxtRegistroDiasPorTomar.Text = Convert.ToString(Row.Cells["DiasPendiente"].Value).Trim();
                        break;
                    }
                }

                BtnRegistroCancelar.Visible = true;
            }
            else 
            {
                DtpRegistroFechaSalida.Enabled = false;
                DtpRegistroFechaRetorno.Enabled = false;
                BtnImprimirSolicitud.Visible = false;
            }
        }

        private void BtnImprimirSolicitud_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Confirma la impresión de la Solicitud de Vacaciiones..., una vez impreso NO se podra Anular...?", "Advertencia!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                int sumaDT = Convert.ToInt32(TxtRegistroDiasPorTomar.Text.Trim());
                int sumaDxT = Convert.ToInt32(TxtRegistroDiasTomados.Text.Trim());

                //foreach (DataGridViewRow row in DgvRegistroVacaciones.Rows)
                //{
                //    sumaDxT += Convert.ToInt32(row.Cells[2].Value);
                //    sumaDT += Convert.ToInt32(row.Cells[3].Value);
                //}
                int totalDP = sumaDxT - sumaDT;

                //Grabar datos del Grid en la BDD
                string secMax = sql.SecuenciaIdVacaciones();
                Int32 secNew = Convert.ToInt32(secMax) + 1;
                TxtRegistroId.Text = secNew.ToString();

                string[] ced = CmbSolicitudNombre.Text.ToString().Trim().Split('-');
                string cedula = ced[0].Trim();
                string nombre = ced[1].Trim();

                try
                {
                    sql.InsertarVacaciones(secNew.ToString(),
                                            cedula,
                                            Convert.ToDateTime(DtpRegistroFechaSalida.Value),
                                            Convert.ToDateTime(DtpRegistroFechaRetorno.Value),
                                            TxtRegistroDiasPorTomar.Text.Trim(),
                                            TxtRegistroDiasTomados.Text.Trim(),
                                            TxtRegistroObservaciones.Text.Trim(),
                                            totalDP);

                    //foreach (DataGridViewRow row in DgvRegistroVacaciones.Rows)
                    //{
                    //    if (Convert.ToInt32(row.Cells[3].Value) > 0)
                    //    {
                    //        string secMaxDet = sql.SecuenciaIdVacacionesDetalle();
                    //        Int32 secNewDet = Convert.ToInt32(secMaxDet) + 1;

                    //        sql.InsertarVacacionesDetalle(secNewDet.ToString(),
                    //                                        secNew.ToString(),
                    //                                        Convert.ToString(row.Cells[0].Value),
                    //                                        Convert.ToInt32(row.Cells[1].Value).ToString(),
                    //                                        Convert.ToInt32(row.Cells[2].Value).ToString(),
                    //                                        Convert.ToInt32(row.Cells[3].Value).ToString(),
                    //                                        cedula);
                    //    }
                    //}

                    //MessageBox.Show("Datos Insertados OK... Generando el reporte de Solicitud de Vacaciones", "Inserción", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        EplAniosAntiguedad = Convert.ToString(tablaResultado.Rows[i]["eplAniosAntiguedad"]),
                        //EplDiasPendiente = Convert.ToInt32(tablaResultado.Rows[i]["eplDiasPendiente"]),
                        VacFechaSalida = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaSalida"]),
                        VacFechaRetorno = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaRetorno"]),
                        VacDiasPendiente = Convert.ToInt32(tablaResultado.Rows[i]["vacDiasPendiente"]),
                        VacObservaciones = Convert.ToString(tablaResultado.Rows[i]["vacObservaciones"]),
                        VacFechaProceso = Convert.ToDateTime(tablaResultado.Rows[i]["vacFechaProceso"]),
                        ////DtvPeriodo = Convert.ToString(tablaResultado.Rows[i]["dtvPeriodo"]),
                        ////DtvDiasPorAnio = Convert.ToInt32(tablaResultado.Rows[i]["dtvDiasPorAnio"]),
                        ////DtvDiasPorTomar = Convert.ToInt32(tablaResultado.Rows[i]["dtvDiasPorTomar"]),
                        ////DtvDiasTomados = Convert.ToInt32(tablaResultado.Rows[i]["dtvDiasTomados"])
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
            if (DtpRegistroFechaSalida.Value <= DtpRegistroFechaRetorno.Value)
            {
                TimeSpan dias = DtpRegistroFechaRetorno.Value - DtpRegistroFechaSalida.Value;
                TxtRegistroDiasTomados.Text = (dias.Days).ToString();
                if (Convert.ToInt32(dias.Days) > Convert.ToInt32(TxtRegistroDiasPorTomar.Text))
                {
                    MessageBox.Show("Los Dias Solicitados sobrepasan a los Dias por Tomar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //DtpRegistroFechaSalida.Focus();
                }
            }
            else
            {
                MessageBox.Show("La fecha de Salida debe ser menor o igual a la fecha de Retorno ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaSalida.Focus();
            }
        }

        private void DtpFechaRetorno_Validated(object sender, EventArgs e)
        {
            if (DtpRegistroFechaRetorno.Value >= DtpRegistroFechaSalida.Value)
            {
                TimeSpan dias = DtpRegistroFechaRetorno.Value - DtpRegistroFechaSalida.Value;
                TxtRegistroDiasTomados.Text = (dias.Days).ToString();
                if (Convert.ToInt32(dias.Days) > Convert.ToInt32(TxtRegistroDiasPorTomar.Text))
                {
                    MessageBox.Show("Los Dias Solicitados sobrepasan a los Dias por Tomar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //DtpRegistroFechaRetorno.Focus();
                }
            }
            else
            {
                MessageBox.Show("La fecha de Retorno debe ser mayor o igual a la fecha de Salida ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaRetorno.Focus();
            }
        }

        private void BtnFiltroDetalleBuscar_Click(object sender, EventArgs e)
        {
            if (CmbDetalleFiltroBuscar.SelectedIndex != -1)
            {
                string[] ced = CmbDetalleFiltroBuscar.Text.ToString().Trim().Split('-');
                string cedula = ced[0].Trim();

                DgvDetalleVacaciones.DataSource = sql.BuscarVacaciones(cedula);
                CmbDetalleFiltroBuscar.SelectedIndex = -1;
            }
            else
            {
                DgvDetalleVacaciones.DataSource = sql.MostrarDatosVacaciones();
            }

        }

        private void DgvDetalleVacaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int totalFilas = DgvDetalleVacaciones.Rows.Count - 2;
            int filaSeleccionada = DgvDetalleVacaciones.CurrentRow.Index;

            if (e.RowIndex != -1 && e.RowIndex <= totalFilas)
            {
                if (filaSeleccionada >= 0 && filaSeleccionada <= totalFilas)
                {
                    DataGridViewRow fila = DgvDetalleVacaciones.Rows[e.RowIndex];
                    TxtDetalleId.Text = Convert.ToString(fila.Cells[0].Value);
                    //int indexreg = CmbSolicitudNombre.FindString(Convert.ToString(fila.Cells[1].Value).Trim());
                    //CmbSolicitudNombre.SelectedIndex = indexreg;
                    //DtpDetalleFechaEntrada.Value = Convert.ToDateTime(fila.Cells[3].Value);
                    //DtpDetalleFechaSalida.Value = Convert.ToDateTime(fila.Cells[4].Value);
                    //DtpDetalleFechaRetorno.Value = Convert.ToDateTime(fila.Cells[5].Value);
                    //TxtDetalleDiasTomados.Text = Convert.ToString(fila.Cells[6].Value);
                    TxtDetalleObservaciones.Text = Convert.ToString(fila.Cells[7].Value);
                    //TxtDetalleAniosAntiguedad.Text = Convert.ToString(fila.Cells[8].Value);
                    //TxtDetalleDiasPorAnio.Text = Convert.ToString(fila.Cells[9].Value);
                    //TxtDetalleDiasPorTomar.Text = Convert.ToString(fila.Cells[10].Value);
                    TimeSpan dias = DtpDetalleFechaRetorno.Value - DtpDetalleFechaSalida.Value;
                    TxtDetalleTotalDias.Text = (dias.Days).ToString();

                    //Limpiar el Grid
                    DgvDetallePeriodos.Rows.Clear();

                    //Carga el Grid con los datos del periodo(s)
                    DataTable tablaCargada = sql.MostrarDatosDetalleVacaciones(TxtDetalleId.Text.Trim());

                    foreach (DataRow item in tablaCargada.Rows)
                    {
                        int n = DgvDetallePeriodos.Rows.Add();
                        DgvDetallePeriodos.Rows[n].Cells[0].Value = item[0].ToString();
                        DgvDetallePeriodos.Rows[n].Cells[1].Value = item[1].ToString();
                        DgvDetallePeriodos.Rows[n].Cells[2].Value = item[2].ToString();
                        DgvDetallePeriodos.Rows[n].Cells[3].Value = item[3].ToString();
                        DgvDetallePeriodos.Rows[n].Cells[4].Value = item[4].ToString();
                    }
                }
                else
                {
                    sql.LimpiarCampos(this, groupBox2, groupBox5);
                }

                BtnDetalleModificar.Visible = true;
                BtnDetalleGrabar.Visible = true;
                BtnDetalleCancelar.Visible = true;
                BtnImprimirSolicitud.Visible = true;
            }
        }

        private void TxtRegistroDiasTomados_TextChanged(object sender, EventArgs e)
        {
            if (TxtRegistroDiasTomados.Text.Trim() != "" && TxtRegistroDiasTomados.Text.Trim() != "0")
            {
                ////int sumaDT = 0;
                ////int sumaDxT = 0;

                //Limpiar el Grid
                ////DgvRegistroVacaciones.Rows.Clear();

                //Carga el Grid con los datos del periodo(s)
                ////DataTable tablaCargada = sql.MostrarDatosPeriodosVacaciones(cedula);
                ////var rangoDias = Convert.ToInt32(TxtRegistroDiasTomados.Text);

                ////foreach (DataRow item in tablaCargada.Rows)
                ////{
                ////    int n = DgvRegistroVacaciones.Rows.Add();
                ////    DgvRegistroVacaciones.Rows[n].Cells[0].Value = item[0].ToString();
                ////    DgvRegistroVacaciones.Rows[n].Cells[1].Value = item[1].ToString();
                ////    DgvRegistroVacaciones.Rows[n].Cells[2].Value = item[2].ToString();
                ////    if (rangoDias > 0)
                ////    {
                ////        if (rangoDias >= Convert.ToInt32(item[2]))
                ////        {
                ////            DgvRegistroVacaciones.Rows[n].Cells[3].Value = item[2].ToString();
                ////            rangoDias -= Convert.ToInt32(item[2]);
                ////        }
                ////        else
                ////        {
                ////            DgvRegistroVacaciones.Rows[n].Cells[3].Value = rangoDias.ToString();
                ////            rangoDias -= Convert.ToInt32(item[2]);
                ////        }
                ////    }
                ////    else
                ////        DgvRegistroVacaciones.Rows[n].Cells[3].Value = 0;
                ////    DgvRegistroVacaciones.Rows[n].Cells[4].Value = item[4].ToString();
                ////}

                ////foreach (DataGridViewRow row in DgvRegistroVacaciones.Rows)
                ////{
                ////    sumaDxT += Convert.ToInt32(row.Cells[2].Value);
                ////    sumaDT += Convert.ToInt32(row.Cells[3].Value);
                ////}

                if (Convert.ToInt32(TxtRegistroDiasTomados.Text.Trim()) > 0)
                {
                    //TxtRegistroDiasPorTomar.Text = (sumaDxT - sumaDT).ToString();
                    BtnImprimirSolicitud.Visible = true;
                }
                else
                {
                    //TxtRegistroDiasPorTomar.Text = (sumaDxT - sumaDT).ToString();
                    BtnImprimirSolicitud.Visible = false;
                }
            }
        }

        private void BtnRegistroCancelar_Click(object sender, EventArgs e)
        {
            BtnRegistroCancelar.Visible = false;

            TxtRegistroId.Text = "";
            CmbSolicitudNombre.SelectedIndex = -1;
            DtpRegistroFechaEntrada.Value = Convert.ToDateTime("1900/01/01");
            DtpRegistroFechaRetorno.Value = DateTime.Today;
            DtpRegistroFechaSalida.Value = DateTime.Today;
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
                        //TxtRegistroAniosAntiguedad.Text = ant.Trim();
                        //DtpRegistroFechaEntrada.Value = Convert.ToDateTime(Row.Cells["Entrada"].Value);
                        TxtRegistroDiasAdiPorTomar.Text = Convert.ToString(Row.Cells["DiasPendiente"].Value).Trim();
                        break;
                    }
                }

                TxtDiasAdiObservaciones.Enabled = true;
                TxtDiasAdicionales.Enabled = true;
                BtnDiasAdiGrabar.Visible = true;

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
            if (DtpDetalleFechaSalida.Value <= DtpDetalleFechaRetorno.Value)
            {
                TimeSpan dias = DtpDetalleFechaRetorno.Value - DtpDetalleFechaSalida.Value;
                TxtDetalleTotalDias.Text = (dias.Days).ToString();
                //if (Convert.ToInt32(dias.Days) > Convert.ToInt32(TxtRegistroDiasPorTomar.Text))
                //{
                //    MessageBox.Show("El Rango de Fechas sobrepasa a los Dias Tomados...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    DtpRegistroFechaSalida.Focus();
                //}
            }
            else
            {
                MessageBox.Show("La fecha de Salida debe ser menor o igual a la fecha de Retorno ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaSalida.Focus();
            }
        }

        private void DtpDetalleFechaRetorno_Validated(object sender, EventArgs e)
        {
            if (DtpDetalleFechaRetorno.Value >= DtpDetalleFechaSalida.Value)
            {
                TimeSpan dias = DtpDetalleFechaRetorno.Value - DtpDetalleFechaSalida.Value;
                TxtDetalleTotalDias.Text = (dias.Days).ToString();
                //if (Convert.ToInt32(dias.Days) > Convert.ToInt32(TxtRegistroDiasPorTomar.Text))
                //{
                //    MessageBox.Show("Dias Solicitados sobrepasa a los Dias Pendientes...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    DtpRegistroFechaRetorno.Focus();
                //}
            }
            else
            {
                MessageBox.Show("La fecha de Retorno debe ser mayor o igual a la fecha de Salida ...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DtpRegistroFechaRetorno.Focus();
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
                   Convert.ToDateTime(DtpDetalleFechaSalida.Value),
                   Convert.ToDateTime(DtpDetalleFechaRetorno.Value),
                   TxtDetalleObservaciones.Text))
            {
                DgvDetalleVacaciones.DataSource = sql.MostrarDatosVacaciones();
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
            DgvDetalleVacaciones.Enabled = true;

            DtpDetalleFechaSalida.Enabled = false;
            DtpDetalleFechaRetorno.Enabled = false;
            TxtDetalleObservaciones.Enabled = false;

            TxtDetalleId.Text = "";
            DtpDetalleFechaSalida.Value = DateTime.Today;
            DtpDetalleFechaRetorno.Value = DateTime.Today;
            TxtDetalleObservaciones.Text = "";

            //Limpiar el Grid
            DgvDetallePeriodos.Rows.Clear();

        }

        private void BtnDetalleModificar_Click(object sender, EventArgs e)
        {
            if (TxtDetalleId.Text.Trim() != "")
            {
                BtnDetalleModificar.Visible = false;
                BtnDetalleGrabar.Visible = true;
                BtnDetalleCancelar.Visible = true;

                groupBox1.Enabled = false;
                DgvDetalleVacaciones.Enabled = false;

                DtpDetalleFechaSalida.Enabled = true;
                DtpDetalleFechaRetorno.Enabled = true;
                TxtDetalleObservaciones.Enabled = true;

            }
            else
            {
                MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Modificacion...", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDetalleCancelar_Click(object sender, EventArgs e)
        {
            BtnDetalleModificar.Visible = true;
            BtnDetalleGrabar.Visible = false;
            BtnDetalleCancelar.Visible = false;
            groupBox1.Enabled = true;
            DgvDetalleVacaciones.Enabled = true;

            DtpDetalleFechaSalida.Enabled = false;
            DtpDetalleFechaRetorno.Enabled = false;
            TxtDetalleObservaciones.Enabled = false;

            TxtDetalleId.Text = "";
            DtpDetalleFechaSalida.Value = DateTime.Today;
            DtpDetalleFechaRetorno.Value = DateTime.Today;
            TxtDetalleTotalDias.Text = "";
            TxtDetalleObservaciones.Text = "";

            //Limpiar el Grid
            DgvDetallePeriodos.Rows.Clear();

        }

        private void BtnDiasAdiNuevo_Click(object sender, EventArgs e)
        {
            opcion = "add";

            BtnDiasAdiGrabar.Visible = true;
            BtnDiasAdiCancelar.Visible = true;

            CmbDiasAdiNombre.Enabled = false;

            TxtDiasAdiId.Text = "";
            ////CmbDiasAdiPeriodo.SelectedIndex = -1;
            ////TxtDiasAdiDiasXAnio.Text = "";
            TxtDiasAdicionales.Text = "";
            TxtDiasAdiObservaciones.Text = "";

            ////CmbDiasAdiPeriodo.Enabled = true;
            ////TxtDiasAdiDiasXAnio.Enabled = false;
            TxtDiasAdicionales.Enabled = true;
            TxtDiasAdiObservaciones.Enabled = true;

            ////DgvDiasAdiVacaciones.Enabled = false;

        }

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

        private void BtnDiasAdiGrabar_Click(object sender, EventArgs e)
        {
            //if (opcion == "add")
            //{
                if (CmbDiasAdiNombre.Text.Trim() != "")
                {
                    string secMax = sql.SecuenciaIdVacaciones();
                    int totalDP = 0;

                    Int32 secNew = Convert.ToInt32(secMax) + 1;
                    string[] ced = CmbDiasAdiNombre.Text.ToString().Trim().Split('-');
                    var cedula = ced[0].Trim();

                    if (sql.InsertarVacaciones(secNew.ToString(),
                                     cedula,
                                     DateTime.Today,
                                     DateTime.Today,
                                     TxtRegistroDiasAdiPorTomar.Text.Trim(),
                                     TxtDiasAdicionales.Text.Trim(),
                                     TxtDiasAdiObservaciones.Text.Trim(),
                                     totalDP))
                    {
                        //Limpiar el Grid
                        //DgvDiasAdiVacaciones.Rows.Clear();

                        //Carga el Grid con los datos del periodo(s)
                        //DataTable tablaCargada = sql.MostrarDatosPeriodoDiasAdi(cedula);

                        ////foreach (DataRow item in tablaCargada.Rows)
                        ////{
                        ////    int n = DgvDiasAdiVacaciones.Rows.Add();
                        ////    DgvDiasAdiVacaciones.Rows[n].Cells[0].Value = item[0].ToString();
                        ////    DgvDiasAdiVacaciones.Rows[n].Cells[1].Value = item[1].ToString();
                        ////    DgvDiasAdiVacaciones.Rows[n].Cells[2].Value = item[2].ToString();
                        ////    DgvDiasAdiVacaciones.Rows[n].Cells[3].Value = item[3].ToString();
                        ////    DgvDiasAdiVacaciones.Rows[n].Cells[4].Value = item[4].ToString();
                        ////}

                        TxtDiasAdiId.Text = "";
                        TxtDiasAdicionales.Text = "";
                        TxtDiasAdiObservaciones.Text = "";

                        CmbDiasAdiNombre.Enabled = true;
                        TxtDiasAdicionales.Enabled = false;
                        TxtDiasAdiObservaciones.Enabled = false;

                        BtnDiasAdiGrabar.Visible = false;
                        BtnDiasAdiCancelar.Visible = true;

                        DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();

                        MessageBox.Show("Datos Insertados OK...", "Inserción", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Error al Insertar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
               //}
            }

            ////if (opcion == "upd")
            ////{
            ////    string[] ced = CmbDiasAdiNombre.Text.ToString().Trim().Split('-');
            ////    var cedula = ced[0].Trim();

            ////    if (sql.ActualizarVacacionesPeriodos(TxtDiasAdiId.Text,
            ////                                         CmbDiasAdiPeriodo.Text,
            ////                                         TxtDiasAdiDiasXAnio.Text,
            ////                                         TxtDiasAdicionales.Text,
            ////                                         TxtDiasAdiObservaciones.Text,
            ////                                         diasAdiOld,
            ////                                         cedula))
            ////    {
            ////        //Limpiar el Grid
            ////        DgvDiasAdiVacaciones.Rows.Clear();

            ////        //Carga el Grid con los datos del periodo(s)
            ////        DataTable tablaCargada = sql.MostrarDatosPeriodoDiasAdi(cedula);

            ////        foreach (DataRow item in tablaCargada.Rows)
            ////        {
            ////            int n = DgvDiasAdiVacaciones.Rows.Add();
            ////            DgvDiasAdiVacaciones.Rows[n].Cells[0].Value = item[0].ToString();
            ////            DgvDiasAdiVacaciones.Rows[n].Cells[1].Value = item[1].ToString();
            ////            DgvDiasAdiVacaciones.Rows[n].Cells[2].Value = item[2].ToString();
            ////            DgvDiasAdiVacaciones.Rows[n].Cells[3].Value = item[3].ToString();
            ////            DgvDiasAdiVacaciones.Rows[n].Cells[4].Value = item[4].ToString();
            ////        }

            ////        CmbDiasAdiNombre.Enabled = true;
            ////        CmbDiasAdiPeriodo.Enabled = false;
            ////        TxtDiasAdiDiasXAnio.Enabled = false;
            ////        TxtDiasAdicionales.Enabled = false;
            ////        TxtDiasAdiObservaciones.Enabled = false;
            ////        BtnDiasAdiGrabar.Visible = false;

            ////        DgvResumenVacaciones.DataSource = sql.MostrarDatosResumenVacaciones();

            ////        MessageBox.Show("Datos Modificados OK...", "Modificación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////    }
            ////    else
            ////    {
            ////        MessageBox.Show("Error al Modificar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ////    }
            ////}

        }

        private void BtnDiasAdiCancelar_Click(object sender, EventArgs e)
        {
            BtnDiasAdiGrabar.Visible = false;
            BtnDiasAdiCancelar.Visible = true;

            CmbDiasAdiNombre.Enabled = true;
            TxtDiasAdicionales.Enabled = false;
            TxtDiasAdiObservaciones.Enabled = false;

            TxtDiasAdiId.Text = "";
            CmbDiasAdiNombre.SelectedIndex = -1;
            TxtDiasAdicionales.Text = "";
            TxtDiasAdiObservaciones.Text = "";

        }

        private void BtnResumenReportes_Click(object sender, EventArgs e)
        {

        }
    }
}