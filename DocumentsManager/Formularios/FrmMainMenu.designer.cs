namespace DocumentsManager.Formularios
{
    partial class FrmMainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMainMenu));
            this.PnlMenuTop = new System.Windows.Forms.Panel();
            this.PbxMinimizar = new System.Windows.Forms.PictureBox();
            this.PbxSalir = new System.Windows.Forms.PictureBox();
            this.LblDashBoard = new System.Windows.Forms.Label();
            this.PbxMenuSidebar = new System.Windows.Forms.PictureBox();
            this.PnlSidebarWraper = new System.Windows.Forms.Panel();
            this.PnlTablasSubMenu = new System.Windows.Forms.Panel();
            this.BtnProveedores = new System.Windows.Forms.Button();
            this.BtnEmpleados = new System.Windows.Forms.Button();
            this.BtnPlanCuentas = new System.Windows.Forms.Button();
            this.BtnTablas = new System.Windows.Forms.Button();
            this.BtnActivosFijos = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.LblNombreEmpresa = new System.Windows.Forms.Label();
            this.LblLogoEmpresa = new System.Windows.Forms.Label();
            this.PnlBancosSubMenu = new System.Windows.Forms.Panel();
            this.PnlLogo = new System.Windows.Forms.Panel();
            this.LblRheagerCode = new System.Windows.Forms.Label();
            this.PnlWraper = new System.Windows.Forms.Panel();
            this.ColapzarBancos = new System.Windows.Forms.Timer(this.components);
            this.ColapzarTablas = new System.Windows.Forms.Timer(this.components);
            this.PnlMenuTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbxMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbxSalir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbxMenuSidebar)).BeginInit();
            this.PnlSidebarWraper.SuspendLayout();
            this.PnlTablasSubMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlMenuTop
            // 
            this.PnlMenuTop.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.PnlMenuTop.Controls.Add(this.PbxMinimizar);
            this.PnlMenuTop.Controls.Add(this.PbxSalir);
            this.PnlMenuTop.Controls.Add(this.LblDashBoard);
            this.PnlMenuTop.Controls.Add(this.PbxMenuSidebar);
            this.PnlMenuTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlMenuTop.Location = new System.Drawing.Point(0, 0);
            this.PnlMenuTop.Margin = new System.Windows.Forms.Padding(4);
            this.PnlMenuTop.Name = "PnlMenuTop";
            this.PnlMenuTop.Size = new System.Drawing.Size(1593, 60);
            this.PnlMenuTop.TabIndex = 0;
            // 
            // PbxMinimizar
            // 
            this.PbxMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PbxMinimizar.Image = ((System.Drawing.Image)(resources.GetObject("PbxMinimizar.Image")));
            this.PbxMinimizar.Location = new System.Drawing.Point(1481, 12);
            this.PbxMinimizar.Margin = new System.Windows.Forms.Padding(4);
            this.PbxMinimizar.Name = "PbxMinimizar";
            this.PbxMinimizar.Size = new System.Drawing.Size(40, 34);
            this.PbxMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbxMinimizar.TabIndex = 4;
            this.PbxMinimizar.TabStop = false;
            this.PbxMinimizar.Click += new System.EventHandler(this.PbxMinimizar_Click);
            // 
            // PbxSalir
            // 
            this.PbxSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PbxSalir.Image = ((System.Drawing.Image)(resources.GetObject("PbxSalir.Image")));
            this.PbxSalir.Location = new System.Drawing.Point(1541, 14);
            this.PbxSalir.Margin = new System.Windows.Forms.Padding(4);
            this.PbxSalir.Name = "PbxSalir";
            this.PbxSalir.Size = new System.Drawing.Size(40, 34);
            this.PbxSalir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbxSalir.TabIndex = 2;
            this.PbxSalir.TabStop = false;
            this.PbxSalir.Click += new System.EventHandler(this.PbxSalir_Click);
            // 
            // LblDashBoard
            // 
            this.LblDashBoard.AutoSize = true;
            this.LblDashBoard.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblDashBoard.ForeColor = System.Drawing.Color.White;
            this.LblDashBoard.Location = new System.Drawing.Point(91, 20);
            this.LblDashBoard.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblDashBoard.Name = "LblDashBoard";
            this.LblDashBoard.Size = new System.Drawing.Size(319, 21);
            this.LblDashBoard.TabIndex = 1;
            this.LblDashBoard.Text = "ADMINISTRACION de DOCUMENTOS";
            // 
            // PbxMenuSidebar
            // 
            this.PbxMenuSidebar.Image = ((System.Drawing.Image)(resources.GetObject("PbxMenuSidebar.Image")));
            this.PbxMenuSidebar.Location = new System.Drawing.Point(9, 6);
            this.PbxMenuSidebar.Margin = new System.Windows.Forms.Padding(4);
            this.PbxMenuSidebar.Name = "PbxMenuSidebar";
            this.PbxMenuSidebar.Size = new System.Drawing.Size(76, 48);
            this.PbxMenuSidebar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbxMenuSidebar.TabIndex = 0;
            this.PbxMenuSidebar.TabStop = false;
            this.PbxMenuSidebar.Click += new System.EventHandler(this.PbxMenuSidebar_Click);
            // 
            // PnlSidebarWraper
            // 
            this.PnlSidebarWraper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(38)))), ((int)(((byte)(70)))));
            this.PnlSidebarWraper.Controls.Add(this.PnlTablasSubMenu);
            this.PnlSidebarWraper.Controls.Add(this.BtnTablas);
            this.PnlSidebarWraper.Controls.Add(this.BtnActivosFijos);
            this.PnlSidebarWraper.Controls.Add(this.groupBox1);
            this.PnlSidebarWraper.Controls.Add(this.LblNombreEmpresa);
            this.PnlSidebarWraper.Controls.Add(this.LblLogoEmpresa);
            this.PnlSidebarWraper.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlSidebarWraper.Location = new System.Drawing.Point(0, 60);
            this.PnlSidebarWraper.Margin = new System.Windows.Forms.Padding(4);
            this.PnlSidebarWraper.Name = "PnlSidebarWraper";
            this.PnlSidebarWraper.Size = new System.Drawing.Size(259, 777);
            this.PnlSidebarWraper.TabIndex = 1;
            // 
            // PnlTablasSubMenu
            // 
            this.PnlTablasSubMenu.Controls.Add(this.BtnProveedores);
            this.PnlTablasSubMenu.Controls.Add(this.BtnEmpleados);
            this.PnlTablasSubMenu.Controls.Add(this.BtnPlanCuentas);
            this.PnlTablasSubMenu.Location = new System.Drawing.Point(43, 178);
            this.PnlTablasSubMenu.Name = "PnlTablasSubMenu";
            this.PnlTablasSubMenu.Size = new System.Drawing.Size(213, 160);
            this.PnlTablasSubMenu.TabIndex = 12;
            // 
            // BtnProveedores
            // 
            this.BtnProveedores.AutoSize = true;
            this.BtnProveedores.BackColor = System.Drawing.Color.Transparent;
            this.BtnProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnProveedores.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProveedores.ForeColor = System.Drawing.Color.White;
            this.BtnProveedores.Location = new System.Drawing.Point(10, 74);
            this.BtnProveedores.Name = "BtnProveedores";
            this.BtnProveedores.Size = new System.Drawing.Size(206, 38);
            this.BtnProveedores.TabIndex = 14;
            this.BtnProveedores.Text = "■  Proveedores";
            this.BtnProveedores.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnProveedores.UseVisualStyleBackColor = false;
            this.BtnProveedores.Click += new System.EventHandler(this.BtnProveedores_Click);
            // 
            // BtnEmpleados
            // 
            this.BtnEmpleados.AutoSize = true;
            this.BtnEmpleados.BackColor = System.Drawing.Color.Transparent;
            this.BtnEmpleados.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnEmpleados.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEmpleados.ForeColor = System.Drawing.Color.White;
            this.BtnEmpleados.Location = new System.Drawing.Point(10, 37);
            this.BtnEmpleados.Name = "BtnEmpleados";
            this.BtnEmpleados.Size = new System.Drawing.Size(206, 38);
            this.BtnEmpleados.TabIndex = 13;
            this.BtnEmpleados.Text = "■  Empleados";
            this.BtnEmpleados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnEmpleados.UseVisualStyleBackColor = false;
            this.BtnEmpleados.Click += new System.EventHandler(this.BtnEmpleados_Click);
            // 
            // BtnPlanCuentas
            // 
            this.BtnPlanCuentas.AutoSize = true;
            this.BtnPlanCuentas.BackColor = System.Drawing.Color.Transparent;
            this.BtnPlanCuentas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnPlanCuentas.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPlanCuentas.ForeColor = System.Drawing.Color.White;
            this.BtnPlanCuentas.Location = new System.Drawing.Point(10, 0);
            this.BtnPlanCuentas.Name = "BtnPlanCuentas";
            this.BtnPlanCuentas.Size = new System.Drawing.Size(206, 38);
            this.BtnPlanCuentas.TabIndex = 12;
            this.BtnPlanCuentas.Text = "■  Plan de Cuentas";
            this.BtnPlanCuentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPlanCuentas.UseVisualStyleBackColor = false;
            this.BtnPlanCuentas.Click += new System.EventHandler(this.BtnPlanCuentas_Click);
            // 
            // BtnTablas
            // 
            this.BtnTablas.AutoSize = true;
            this.BtnTablas.BackColor = System.Drawing.Color.Transparent;
            this.BtnTablas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnTablas.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnTablas.ForeColor = System.Drawing.Color.White;
            this.BtnTablas.Location = new System.Drawing.Point(-2, 129);
            this.BtnTablas.Name = "BtnTablas";
            this.BtnTablas.Size = new System.Drawing.Size(261, 50);
            this.BtnTablas.TabIndex = 11;
            this.BtnTablas.Text = "         TABLAS";
            this.BtnTablas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnTablas.UseVisualStyleBackColor = false;
            this.BtnTablas.Click += new System.EventHandler(this.BtnTablas_Click);
            // 
            // BtnActivosFijos
            // 
            this.BtnActivosFijos.AutoSize = true;
            this.BtnActivosFijos.BackColor = System.Drawing.Color.Transparent;
            this.BtnActivosFijos.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnActivosFijos.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnActivosFijos.ForeColor = System.Drawing.Color.White;
            this.BtnActivosFijos.Location = new System.Drawing.Point(0, 80);
            this.BtnActivosFijos.Name = "BtnActivosFijos";
            this.BtnActivosFijos.Size = new System.Drawing.Size(258, 50);
            this.BtnActivosFijos.TabIndex = 10;
            this.BtnActivosFijos.Text = "ACTIVOS FIJOS";
            this.BtnActivosFijos.UseVisualStyleBackColor = false;
            this.BtnActivosFijos.Click += new System.EventHandler(this.BtnActivosFijos_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 68);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(258, 12);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // LblNombreEmpresa
            // 
            this.LblNombreEmpresa.AutoSize = true;
            this.LblNombreEmpresa.BackColor = System.Drawing.Color.Transparent;
            this.LblNombreEmpresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNombreEmpresa.ForeColor = System.Drawing.Color.Olive;
            this.LblNombreEmpresa.Location = new System.Drawing.Point(96, 32);
            this.LblNombreEmpresa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblNombreEmpresa.Name = "LblNombreEmpresa";
            this.LblNombreEmpresa.Size = new System.Drawing.Size(155, 24);
            this.LblNombreEmpresa.TabIndex = 7;
            this.LblNombreEmpresa.Text = "ESVALHOLDING";
            // 
            // LblLogoEmpresa
            // 
            this.LblLogoEmpresa.AutoSize = true;
            this.LblLogoEmpresa.BackColor = System.Drawing.Color.Transparent;
            this.LblLogoEmpresa.Font = new System.Drawing.Font("Broadway", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblLogoEmpresa.ForeColor = System.Drawing.Color.Olive;
            this.LblLogoEmpresa.Location = new System.Drawing.Point(-5, 4);
            this.LblLogoEmpresa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblLogoEmpresa.Name = "LblLogoEmpresa";
            this.LblLogoEmpresa.Size = new System.Drawing.Size(116, 68);
            this.LblLogoEmpresa.TabIndex = 8;
            this.LblLogoEmpresa.Text = "EV";
            // 
            // PnlBancosSubMenu
            // 
            this.PnlBancosSubMenu.Location = new System.Drawing.Point(0, 0);
            this.PnlBancosSubMenu.Name = "PnlBancosSubMenu";
            this.PnlBancosSubMenu.Size = new System.Drawing.Size(200, 100);
            this.PnlBancosSubMenu.TabIndex = 0;
            // 
            // PnlLogo
            // 
            this.PnlLogo.Location = new System.Drawing.Point(0, 0);
            this.PnlLogo.Name = "PnlLogo";
            this.PnlLogo.Size = new System.Drawing.Size(200, 100);
            this.PnlLogo.TabIndex = 0;
            // 
            // LblRheagerCode
            // 
            this.LblRheagerCode.Location = new System.Drawing.Point(0, 0);
            this.LblRheagerCode.Name = "LblRheagerCode";
            this.LblRheagerCode.Size = new System.Drawing.Size(100, 23);
            this.LblRheagerCode.TabIndex = 0;
            // 
            // PnlWraper
            // 
            this.PnlWraper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.PnlWraper.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PnlWraper.BackgroundImage")));
            this.PnlWraper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PnlWraper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlWraper.Location = new System.Drawing.Point(259, 60);
            this.PnlWraper.Margin = new System.Windows.Forms.Padding(4);
            this.PnlWraper.Name = "PnlWraper";
            this.PnlWraper.Size = new System.Drawing.Size(1334, 777);
            this.PnlWraper.TabIndex = 2;
            // 
            // FrmMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(1593, 837);
            this.Controls.Add(this.PnlWraper);
            this.Controls.Add(this.PnlSidebarWraper);
            this.Controls.Add(this.PnlMenuTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMainMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmMainMenu";
            this.PnlMenuTop.ResumeLayout(false);
            this.PnlMenuTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbxMinimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbxSalir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbxMenuSidebar)).EndInit();
            this.PnlSidebarWraper.ResumeLayout(false);
            this.PnlSidebarWraper.PerformLayout();
            this.PnlTablasSubMenu.ResumeLayout(false);
            this.PnlTablasSubMenu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlMenuTop;
        private System.Windows.Forms.Panel PnlSidebarWraper;
        private System.Windows.Forms.PictureBox PbxSalir;
        private System.Windows.Forms.Label LblDashBoard;
        private System.Windows.Forms.PictureBox PbxMenuSidebar;
        ////private Bunifu.Framework.UI.BunifuGradientPanel BnfGradientPanel;
        ////private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        ////private Bunifu.Framework.UI.BunifuElipse BnfCurvaSidebar;
        ////private Bunifu.Framework.UI.BunifuDragControl MoverDashBoard;
        ////private Bunifu.Framework.UI.BunifuElipse BnfRadioPanelChart;
        private System.Windows.Forms.Panel PnlWraper;
        private System.Windows.Forms.PictureBox PbxMinimizar;
        private System.Windows.Forms.Timer ColapzarBancos;
        private System.Windows.Forms.Timer ColapzarTablas;
        private System.Windows.Forms.Panel PnlLogo;
        private System.Windows.Forms.Label LblRheagerCode;
        ////private System.Windows.Forms.Label LblLogoEmpresa;
        ////private Bunifu.Framework.UI.BunifuSeparator BnfLineSidebar;
        //private System.Windows.Forms.Panel PnlTablasSubMenu;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnUsuarios;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnProveedores;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnPlanCuentas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnEmpresas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnEmpleados;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnAreas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnCodigoCuentas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnCarpetas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnTablas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnVacaciones;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnPrestamos;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnActivosFijos;
        private System.Windows.Forms.Panel PnlBancosSubMenu;
        private System.Windows.Forms.Label LblNombreEmpresa;
        private System.Windows.Forms.Label LblLogoEmpresa;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BtnActivosFijos;
        private System.Windows.Forms.Panel PnlTablasSubMenu;
        private System.Windows.Forms.Button BtnTablas;
        private System.Windows.Forms.Button BtnEmpleados;
        private System.Windows.Forms.Button BtnPlanCuentas;
        private System.Windows.Forms.Button BtnProveedores;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnCargarArchivo;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnMovimientos;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnBancos;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnDocumentos;
    }
}