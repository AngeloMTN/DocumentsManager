
namespace DocumentsManager.Formularios
{
    partial class FrmReporteVacacionesSolicitud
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
            this.ClsDatosVacacionesSolicitudBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.RpvVacacionesSolicitud = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.ClsDatosVacacionesSolicitudBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ClsDatosVacacionesSolicitudBindingSource
            // 
            this.ClsDatosVacacionesSolicitudBindingSource.DataSource = typeof(DocumentsManager.Clases.ClsDatosVacacionesSolicitud);
            // 
            // RpvVacacionesSolicitud
            // 
            this.RpvVacacionesSolicitud.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DsVacacionesSolicitud";
            reportDataSource1.Value = this.ClsDatosVacacionesSolicitudBindingSource;
            this.RpvVacacionesSolicitud.LocalReport.DataSources.Add(reportDataSource1);
            this.RpvVacacionesSolicitud.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptVacacionesSolicitud.rdlc";
            this.RpvVacacionesSolicitud.Location = new System.Drawing.Point(0, 0);
            this.RpvVacacionesSolicitud.Name = "RpvVacacionesSolicitud";
            this.RpvVacacionesSolicitud.ServerReport.BearerToken = null;
            this.RpvVacacionesSolicitud.Size = new System.Drawing.Size(1032, 753);
            this.RpvVacacionesSolicitud.TabIndex = 0;
            // 
            // FrmReporteVacacionesSolicitud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 753);
            this.Controls.Add(this.RpvVacacionesSolicitud);
            this.Name = "FrmReporteVacacionesSolicitud";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte Solicitud de Vacaciones";
            this.Load += new System.EventHandler(this.FrmReporteVacacionesSolicitud_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ClsDatosVacacionesSolicitudBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RpvVacacionesSolicitud;
        private System.Windows.Forms.BindingSource ClsDatosVacacionesSolicitudBindingSource;
    }
}