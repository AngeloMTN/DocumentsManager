using DocumentsManager.Clases;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DocumentsManager.Formularios
{
    public partial class FrmReporteActivosFijos : Form
    {
        //public List<ClsDatosActivosFijos> Datos = new List<ClsDatosActivosFijos>();

        public FrmReporteActivosFijos()
        {
            InitializeComponent();
        }

        private void FrmReporteActivosFijos_Load(object sender, EventArgs e)
        {
            //RpvActivosFijos.LocalReport.DataSources.Clear();
            //ReportDataSource fuente = new ReportDataSource("DsReporteActivosFijos", Datos);
            //RpvActivosFijos.LocalReport.DataSources.Add(fuente);
            //RpvActivosFijos.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptActivosFijos.rdlc";
            //this.RpvActivosFijos.RefreshReport();
            this.reportViewer1.RefreshReport();
        }
    }
}
