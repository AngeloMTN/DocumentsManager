using DocumentsManager.Clases;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DocumentsManager.Formularios
{
    public partial class FrmReporteVacacionesDetalle : Form
    {
        private List<ClsDatosVacacionesSolicitud> datosVS = new List<ClsDatosVacacionesSolicitud>();
        public FrmReporteVacacionesDetalle()
        {
            InitializeComponent();
        }

        internal List<ClsDatosVacacionesSolicitud> DatosVS { get => datosVS; set => datosVS = value; }

        private void FrmReporteVacacionesDetalle_Load(object sender, EventArgs e)
        {

            try
            {
                RpvDetalleVacaciones.LocalReport.DataSources.Clear();
                ReportDataSource fuente = new ReportDataSource("DsVacacionesSolicitud", DatosVS);
                RpvDetalleVacaciones.LocalReport.DataSources.Add(fuente);
                RpvDetalleVacaciones.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptVacacionesDetalle.rdlc";
                this.RpvDetalleVacaciones.RefreshReport();
            }
            catch (Exception)
            {
                RpvDetalleVacaciones.RefreshReport();
            }

        }
    }
}
