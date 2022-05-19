
using DocumentsManager.Clases;
//using DocumentsManager.Reportes;
using System;
using System.Windows.Forms;


namespace DocumentsManager
{
    public partial class FrmMantenimientoMovimientos : Form
    {
        public string opcion = null;
        readonly ClsQueryMovimientos sql = new ClsQueryMovimientos();

        public FrmMantenimientoMovimientos()
        {
            InitializeComponent();
            CmbFiltroCodigoCuentas.DataSource = ClsQueryMovimientos.CargarComboBox();
            CmbFiltroCodigoCuentas.DisplayMember = "cctNombre";
            CmbFiltroCodigoCuentas.ValueMember = "cctId";
            CmbCodigoCuentas.DataSource = ClsQueryMovimientos.CargarComboBox();
            CmbCodigoCuentas.DisplayMember = "cctNombre";
            CmbCodigoCuentas.ValueMember = "cctId";

        }

        private void BtnFiltroBuscar_Click(object sender, EventArgs e)
        {
            string filtroCodigoCuenta = CmbFiltroCodigoCuentas.Text.Substring(0, CmbFiltroCodigoCuentas.Text.IndexOf("-") - 1).Trim();
            DateTime fechaDesde = DtpFiltroDesde.Value;
            DateTime fechaHasta = DtpFiltroHasta.Value;
            string chek = "";
            if (RbtBeneficiario.Checked == true)
                chek = "Ben";
            if (RbtCedula.Checked == true)
                chek = "Ced";
            if (RbtReferencia.Checked == true)
                chek = "Ref";

            if (TxtFiltroNombre.Text != "" && filtroCodigoCuenta != "000")
            {
                DgvMovimientos.DataSource = sql.Buscar(TxtFiltroNombre.Text, filtroCodigoCuenta, fechaDesde, fechaHasta, chek);
            }
            else
            {
                if (TxtFiltroNombre.Text != "" || filtroCodigoCuenta == "000")
                {
                    DgvMovimientos.DataSource = sql.Buscar(TxtFiltroNombre.Text, filtroCodigoCuenta, fechaDesde, fechaHasta, chek);
                }
                else
                {
                    if (TxtFiltroNombre.Text == "" || filtroCodigoCuenta != "000")
                    {
                        DgvMovimientos.DataSource = sql.Buscar(TxtFiltroNombre.Text, filtroCodigoCuenta, fechaDesde, fechaHasta, chek);
                    }
                }
            }
            DgvMovimientos.Columns[6].DefaultCellStyle.Format = "#,###.00";
            DgvMovimientos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            double totalValor = 0;
            int i;
            for (i = 0; i < DgvMovimientos.RowCount - 1; i++)
            {
                totalValor += Double.Parse(DgvMovimientos.Rows[i].Cells[6].Value.ToString());
            }
            TxtTotalValores.Text = totalValor.ToString("$#,###.00");
            TxtTotalRegistros.Text = i.ToString();
        }

        private void DgvMovimientos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int totalFilas = DgvMovimientos.Rows.Count;
                int filaSeleccionada = DgvMovimientos.CurrentRow.Index;
                if (filaSeleccionada >= 0 && filaSeleccionada != totalFilas - 1)
                {
                    DataGridViewRow fila = DgvMovimientos.Rows[e.RowIndex];
                    TxtId.Text = Convert.ToString(fila.Cells[0].Value).Trim();
                    TxtCodigo.Text = Convert.ToString(fila.Cells[1].Value).Trim();
                    TxtFecha.Text = Convert.ToString(fila.Cells[2].Value).Trim();
                    TxtBanco.Text = Convert.ToString(fila.Cells[3].Value).Trim();
                    TxtCuenta.Text = Convert.ToString(fila.Cells[4].Value).Trim();
                    TxtBeneficiario.Text = Convert.ToString(fila.Cells[5].Value).Trim();
                    double valor = Convert.ToDouble(fila.Cells[6].Value);
                    TxtValor.Text = valor.ToString("#,###.00").Trim();
                    TxtEstado.Text = Convert.ToString(fila.Cells[7].Value).Trim();
                    TxtReferencia.Text = Convert.ToString(fila.Cells[8].Value).Trim();
                    TxtOrden.Text = Convert.ToString(fila.Cells[9].Value).Trim();
                    if (Convert.ToString(fila.Cells[10].Value) != "")
                    {
                        string codCta = Convert.ToString(fila.Cells[10].Value).Substring(0, 3);
                        CmbCodigoCuentas.SelectedValue = Convert.ToInt32(codCta);
                    }
                    TxtDescripcion.Text = Convert.ToString(fila.Cells[11].Value).Trim();
                    TxtNroRefBco.Text = Convert.ToString(fila.Cells[12].Value).Trim();
                    TxtCedula.Text = Convert.ToString(fila.Cells[13].Value).Trim();

                    CmbCodigoCuentas.Enabled = false;
                    TxtDescripcion.Enabled = false;
                    TxtReferencia.Enabled = false;
                }
            }
        }

        private void FrmMantenimientoMovimientos_Load(object sender, EventArgs e)
        {
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            DtpFiltroDesde.Value = DateTime.Today;
            DtpFiltroHasta.Value = DateTime.Today;
        }

        private void TxtFiltroNombre_TextChanged(object sender, EventArgs e)
        {
            if (TxtFiltroNombre.Text != "")
                CmbFiltroCodigoCuentas.Enabled = false;
            else
                CmbFiltroCodigoCuentas.Enabled = true;
        }

        private void TxtReferencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClsObtenerConexion.ValidarCaracteres(e);
        }

        private void TxtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClsObtenerConexion.ValidarCaracteres(e);
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (TxtCodigo.Text.Trim() != "")
            {
                opcion = "upd";
                BtnEliminar.Visible = false;
                BtnGrabar.Visible = true;
                BtnCancelar.Visible = true;
                BtnModificar.Visible = false;
                BtnReportes.Visible = false;

                CmbCodigoCuentas.Enabled = true;
                TxtReferencia.Enabled = true;
                TxtDescripcion.Enabled = true;
            }
            else
            {
                MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Modificacion...", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (TxtCodigo.Text.Trim() != "")
            {
                DialogResult resp = MessageBox.Show("ADVERTENCIA: Se eliminará todo el período [" + TxtCodigo.Text.Trim() + "]. Esta seguro de Eliminarlo...?", "", MessageBoxButtons.YesNo);
                if (resp == DialogResult.Yes)
                {
                    bool rpta = sql.Eliminar(TxtCodigo.Text.Trim());
                    if (rpta == true)
                    {
                        MessageBox.Show("Período Eliminados OK...", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        sql.LimpiarCampos(this, groupBox1);
                        BtnFiltroBuscar.PerformClick();
                    }
                    else
                        MessageBox.Show("Error al Eliminar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Eliminación...", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void BtnGrabar_Click(object sender, EventArgs e)
        {
            if (opcion == "upd")
            {
                if (sql.Actualizar(TxtId.Text, (CmbCodigoCuentas.SelectedValue).ToString().Trim(), TxtReferencia.Text.Trim(), TxtDescripcion.Text.Trim()))
                {
                    string filtroCodigoCuenta = CmbFiltroCodigoCuentas.Text.Substring(0, CmbFiltroCodigoCuentas.Text.IndexOf("-") - 1).Trim();
                    DateTime fechaDesde = DtpFiltroDesde.Value;
                    DateTime fechaHasta = DtpFiltroHasta.Value;
                    string chek = "";
                    if (RbtBeneficiario.Checked == true)
                    {
                        chek = "Ben";
                    }
                    if (RbtCedula.Checked == true)
                    {
                        chek = "Ced";
                    }
                    if (RbtReferencia.Checked == true)
                    {
                        chek = "Ref";
                    }

                    DgvMovimientos.DataSource = sql.Buscar(TxtFiltroNombre.Text, filtroCodigoCuenta, fechaDesde, fechaHasta, chek);
                    MessageBox.Show("Datos Modificados OK...", "Modificación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al Grabar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            BtnEliminar.Visible = true;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = true;
            BtnReportes.Visible = false;

            CmbCodigoCuentas.Enabled = false;
            TxtReferencia.Enabled = false;
            TxtDescripcion.Enabled = false;

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            BtnEliminar.Visible = true;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = true;
            BtnReportes.Visible = true;

            CmbCodigoCuentas.Enabled = false;
            TxtReferencia.Enabled = false;
            TxtDescripcion.Enabled = false;
            TxtDescripcion.Enabled = false;
            TxtDescripcion.Enabled = false;

            DtpFiltroDesde.Value = DateTime.Today;
            DtpFiltroHasta.Value = DateTime.Today;

        }

        private void BtnReportes_Click(object sender, EventArgs e)
        {
        //    FrmReporteMovimientos rpt = new FrmReporteMovimientos();

        //    for (int i = 0; i < DgvMovimientos.Rows.Count - 1; i++)
        //    {
        //        ClsDatosMovimientos data = new ClsDatosMovimientos
        //        {
        //            MovId = Convert.ToInt32(DgvMovimientos.Rows[i].Cells[0].Value),
        //            MovCodigo = Convert.ToString(DgvMovimientos.Rows[i].Cells[1].Value),
        //            MovFecha = Convert.ToDateTime(DgvMovimientos.Rows[i].Cells[2].Value),
        //            MovBanco = Convert.ToString(DgvMovimientos.Rows[i].Cells[3].Value),
        //            MovCuenta = Convert.ToString(DgvMovimientos.Rows[i].Cells[4].Value),
        //            MovBeneficiario = Convert.ToString(DgvMovimientos.Rows[i].Cells[5].Value),
        //            MovValor = Convert.ToDouble(DgvMovimientos.Rows[i].Cells[6].Value),
        //            MovEstado = Convert.ToString(DgvMovimientos.Rows[i].Cells[7].Value),
        //            MovReferencia = Convert.ToString(DgvMovimientos.Rows[i].Cells[8].Value),
        //            MovIdOrden = Convert.ToInt32(DgvMovimientos.Rows[i].Cells[9].Value),
        //            CctNombre = Convert.ToString(DgvMovimientos.Rows[i].Cells[10].Value),
        //            MovDescripcion = Convert.ToString(DgvMovimientos.Rows[i].Cells[11].Value),
        //            MovNroRefBco = Convert.ToInt32(DgvMovimientos.Rows[i].Cells[12].Value),
        //            MovCedula = Convert.ToString(DgvMovimientos.Rows[i].Cells[13].Value)
        //        };

        //        rpt.Datos.Add(data);
        //    }
        //    rpt.ShowDialog();

        }
    }
}
