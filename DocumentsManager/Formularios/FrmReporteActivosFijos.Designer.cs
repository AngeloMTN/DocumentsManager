
namespace DocumentsManager.Formularios
{
    partial class FrmReporteActivosFijos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.ClsDatosActivosFijosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.RpvActivosFijos = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.ClsDatosActivosFijosBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ClsDatosActivosFijosBindingSource
            // 
            this.ClsDatosActivosFijosBindingSource.DataSource = typeof(DocumentsManager.Clases.ClsDatosActivosFijos);
            // 
            // RpvActivosFijos
            // 
            this.RpvActivosFijos.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DsReporteActivosFijos";
            reportDataSource1.Value = this.ClsDatosActivosFijosBindingSource;
            this.RpvActivosFijos.LocalReport.DataSources.Add(reportDataSource1);
            this.RpvActivosFijos.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptActivosFijos.rdlc";
            this.RpvActivosFijos.Location = new System.Drawing.Point(0, 0);
            this.RpvActivosFijos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.RpvActivosFijos.Name = "RpvActivosFijos";
            this.RpvActivosFijos.ServerReport.BearerToken = null;
            this.RpvActivosFijos.Size = new System.Drawing.Size(1476, 901);
            this.RpvActivosFijos.TabIndex = 0;
            // 
            // FrmReporteActivosFijos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1476, 901);
            this.Controls.Add(this.RpvActivosFijos);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FrmReporteActivosFijos";
            this.Text = "Reporte de Activos Fijos";
            this.Load += new System.EventHandler(this.FrmReporteActivosFijos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ClsDatosActivosFijosBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RpvActivosFijos;
        private System.Windows.Forms.BindingSource ClsDatosActivosFijosBindingSource;
    }
}