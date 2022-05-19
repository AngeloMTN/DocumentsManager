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
    public partial class FrmReporteVacacionesSolicitud : Form
    {
        private List<ClsDatosVacacionesSolicitud> datosVS = new List<ClsDatosVacacionesSolicitud>();

        public FrmReporteVacacionesSolicitud()
        {
            InitializeComponent();
        }

        internal List<ClsDatosVacacionesSolicitud> DatosVS { get => datosVS; set => datosVS = value; }

        private void FrmReporteVacacionesSolicitud_Load(object sender, EventArgs e)
        {

            try
            {
                RpvVacacionesSolicitud.LocalReport.DataSources.Clear();
                ReportDataSource fuente = new ReportDataSource("DsVacacionesSolicitud", DatosVS);
                RpvVacacionesSolicitud.LocalReport.DataSources.Add(fuente);
                RpvVacacionesSolicitud.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptVacacionesSolicitud.rdlc";
                this.RpvVacacionesSolicitud.RefreshReport();
            }
            catch (Exception)
            {
                RpvVacacionesSolicitud.RefreshReport();
            }

        }
    }
}
