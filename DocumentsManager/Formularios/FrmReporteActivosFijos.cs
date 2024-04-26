using DocumentsManager.Clases;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DocumentsManager.Formularios
{
    public partial class FrmReporteActivosFijos : Form
    {
        public List<ClsDatosActivosFijos> Datos = new List<ClsDatosActivosFijos>();

        public FrmReporteActivosFijos()
        {
            InitializeComponent();
        }

        private void FrmReporteActivosFijos_Load(object sender, EventArgs e)
        {
            RpvActivosFijos.LocalReport.DataSources.Clear();
            ReportDataSource fuente = new ReportDataSource("DsReporteActivosFijos", Datos);
            RpvActivosFijos.LocalReport.DataSources.Add(fuente);
            RpvActivosFijos.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptActivosFijos.rdlc";
            this.RpvActivosFijos.RefreshReport();

        }
    }
}
