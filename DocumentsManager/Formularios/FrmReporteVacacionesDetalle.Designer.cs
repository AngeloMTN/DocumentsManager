namespace DocumentsManager.Formularios
{
    partial class FrmReporteVacacionesDetalle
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
            this.RpvDetalleVacaciones = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // RpvDetalleVacaciones
            // 
            this.RpvDetalleVacaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RpvDetalleVacaciones.LocalReport.ReportEmbeddedResource = "DocumentsManager.Reportes.RptVacacionesDetalle.rdlc";
            this.RpvDetalleVacaciones.Location = new System.Drawing.Point(0, 0);
            this.RpvDetalleVacaciones.Name = "RpvDetalleVacaciones";
            this.RpvDetalleVacaciones.ServerReport.BearerToken = null;
            this.RpvDetalleVacaciones.Size = new System.Drawing.Size(800, 450);
            this.RpvDetalleVacaciones.TabIndex = 0;
            // 
            // FrmReporteVacacionesDetalle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.RpvDetalleVacaciones);
            this.Name = "FrmReporteVacacionesDetalle";
            this.Text = "FrmReporteVacacionesDetalle";
            this.Load += new System.EventHandler(this.FrmReporteVacacionesDetalle_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RpvDetalleVacaciones;
    }
}