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
            this.BtnDocumentos = new System.Windows.Forms.Button();
            this.BtnVacaciones = new System.Windows.Forms.Button();
            this.PnlTablasSubMenu = new System.Windows.Forms.Panel();
            this.BtnEmpresas = new System.Windows.Forms.Button();
            this.BtnAreas = new System.Windows.Forms.Button();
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
            this.BtnCarpetas = new System.Windows.Forms.Button();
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
            this.PnlMenuTop.Name = "PnlMenuTop";
            this.PnlMenuTop.Size = new System.Drawing.Size(1200, 49);
            this.PnlMenuTop.TabIndex = 0;
            // 
            // PbxMinimizar
            // 
            this.PbxMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PbxMinimizar.Image = ((System.Drawing.Image)(resources.GetObject("PbxMinimizar.Image")));
            this.PbxMinimizar.Location = new System.Drawing.Point(1116, 10);
            this.PbxMinimizar.Name = "PbxMinimizar";
            this.PbxMinimizar.Size = new System.Drawing.Size(30, 28);
            this.PbxMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbxMinimizar.TabIndex = 4;
            this.PbxMinimizar.TabStop = false;
            this.PbxMinimizar.Click += new System.EventHandler(this.PbxMinimizar_Click);
            // 
            // PbxSalir
            // 
            this.PbxSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PbxSalir.Image = ((System.Drawing.Image)(resources.GetObject("PbxSalir.Image")));
            this.PbxSalir.Location = new System.Drawing.Point(1161, 11);
            this.PbxSalir.Name = "PbxSalir";
            this.PbxSalir.Size = new System.Drawing.Size(30, 28);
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
            this.LblDashBoard.Location = new System.Drawing.Point(68, 16);
            this.LblDashBoard.Name = "LblDashBoard";
            this.LblDashBoard.Size = new System.Drawing.Size(123, 19);
            this.LblDashBoard.TabIndex = 1;
            this.LblDashBoard.Text = "ADMINISTRACION";
            // 
            // PbxMenuSidebar
            // 
            this.PbxMenuSidebar.Image = ((System.Drawing.Image)(resources.GetObject("PbxMenuSidebar.Image")));
            this.PbxMenuSidebar.Location = new System.Drawing.Point(7, 5);
            this.PbxMenuSidebar.Name = "PbxMenuSidebar";
            this.PbxMenuSidebar.Size = new System.Drawing.Size(57, 39);
            this.PbxMenuSidebar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbxMenuSidebar.TabIndex = 0;
            this.PbxMenuSidebar.TabStop = false;
            this.PbxMenuSidebar.Click += new System.EventHandler(this.PbxMenuSidebar_Click);
            // 
            // PnlSidebarWraper
            // 
            this.PnlSidebarWraper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(38)))), ((int)(((byte)(70)))));
            this.PnlSidebarWraper.Controls.Add(this.BtnDocumentos);
            this.PnlSidebarWraper.Controls.Add(this.BtnVacaciones);
            this.PnlSidebarWraper.Controls.Add(this.PnlTablasSubMenu);
            this.PnlSidebarWraper.Controls.Add(this.BtnTablas);
            this.PnlSidebarWraper.Controls.Add(this.BtnActivosFijos);
            this.PnlSidebarWraper.Controls.Add(this.groupBox1);
            this.PnlSidebarWraper.Controls.Add(this.LblNombreEmpresa);
            this.PnlSidebarWraper.Controls.Add(this.LblLogoEmpresa);
            this.PnlSidebarWraper.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlSidebarWraper.Location = new System.Drawing.Point(0, 49);
            this.PnlSidebarWraper.Name = "PnlSidebarWraper";
            this.PnlSidebarWraper.Size = new System.Drawing.Size(144, 621);
            this.PnlSidebarWraper.TabIndex = 1;
            // 
            // BtnDocumentos
            // 
            this.BtnDocumentos.AutoSize = true;
            this.BtnDocumentos.BackColor = System.Drawing.Color.Transparent;
            this.BtnDocumentos.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnDocumentos.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDocumentos.ForeColor = System.Drawing.Color.White;
            this.BtnDocumentos.Location = new System.Drawing.Point(1, 84);
            this.BtnDocumentos.Margin = new System.Windows.Forms.Padding(2);
            this.BtnDocumentos.Name = "BtnDocumentos";
            this.BtnDocumentos.Size = new System.Drawing.Size(141, 41);
            this.BtnDocumentos.TabIndex = 14;
            this.BtnDocumentos.Text = "DOCUMENTOS";
            this.BtnDocumentos.UseVisualStyleBackColor = false;
            this.BtnDocumentos.Click += new System.EventHandler(this.BtnDocumentos_Click);
            // 
            // BtnVacaciones
            // 
            this.BtnVacaciones.AutoSize = true;
            this.BtnVacaciones.BackColor = System.Drawing.Color.Transparent;
            this.BtnVacaciones.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnVacaciones.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnVacaciones.ForeColor = System.Drawing.Color.White;
            this.BtnVacaciones.Location = new System.Drawing.Point(1, 164);
            this.BtnVacaciones.Margin = new System.Windows.Forms.Padding(2);
            this.BtnVacaciones.Name = "BtnVacaciones";
            this.BtnVacaciones.Size = new System.Drawing.Size(141, 41);
            this.BtnVacaciones.TabIndex = 13;
            this.BtnVacaciones.Text = "VACACIONES";
            this.BtnVacaciones.UseVisualStyleBackColor = false;
            this.BtnVacaciones.Click += new System.EventHandler(this.BtnVacaciones_Click);
            // 
            // PnlTablasSubMenu
            // 
            this.PnlTablasSubMenu.Controls.Add(this.BtnCarpetas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnEmpresas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnAreas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnProveedores);
            this.PnlTablasSubMenu.Controls.Add(this.BtnEmpleados);
            this.PnlTablasSubMenu.Controls.Add(this.BtnPlanCuentas);
            this.PnlTablasSubMenu.Location = new System.Drawing.Point(7, 244);
            this.PnlTablasSubMenu.Margin = new System.Windows.Forms.Padding(2);
            this.PnlTablasSubMenu.Name = "PnlTablasSubMenu";
            this.PnlTablasSubMenu.Size = new System.Drawing.Size(136, 366);
            this.PnlTablasSubMenu.TabIndex = 12;
            // 
            // BtnEmpresas
            // 
            this.BtnEmpresas.AutoSize = true;
            this.BtnEmpresas.BackColor = System.Drawing.Color.Transparent;
            this.BtnEmpresas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnEmpresas.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEmpresas.ForeColor = System.Drawing.Color.White;
            this.BtnEmpresas.Location = new System.Drawing.Point(8, 67);
            this.BtnEmpresas.Margin = new System.Windows.Forms.Padding(2);
            this.BtnEmpresas.Name = "BtnEmpresas";
            this.BtnEmpresas.Size = new System.Drawing.Size(127, 31);
            this.BtnEmpresas.TabIndex = 16;
            this.BtnEmpresas.Text = "■  Empresas";
            this.BtnEmpresas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnEmpresas.UseVisualStyleBackColor = false;
            this.BtnEmpresas.Click += new System.EventHandler(this.BtnEmpresas_Click);
            // 
            // BtnAreas
            // 
            this.BtnAreas.AutoSize = true;
            this.BtnAreas.BackColor = System.Drawing.Color.Transparent;
            this.BtnAreas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnAreas.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAreas.ForeColor = System.Drawing.Color.White;
            this.BtnAreas.Location = new System.Drawing.Point(8, 7);
            this.BtnAreas.Margin = new System.Windows.Forms.Padding(2);
            this.BtnAreas.Name = "BtnAreas";
            this.BtnAreas.Size = new System.Drawing.Size(127, 31);
            this.BtnAreas.TabIndex = 15;
            this.BtnAreas.Text = "■  Areas";
            this.BtnAreas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnAreas.UseVisualStyleBackColor = false;
            this.BtnAreas.Click += new System.EventHandler(this.BtnAreas_Click_1);
            // 
            // BtnProveedores
            // 
            this.BtnProveedores.AutoSize = true;
            this.BtnProveedores.BackColor = System.Drawing.Color.Transparent;
            this.BtnProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnProveedores.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProveedores.ForeColor = System.Drawing.Color.White;
            this.BtnProveedores.Location = new System.Drawing.Point(8, 156);
            this.BtnProveedores.Margin = new System.Windows.Forms.Padding(2);
            this.BtnProveedores.Name = "BtnProveedores";
            this.BtnProveedores.Size = new System.Drawing.Size(127, 31);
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
            this.BtnEmpleados.Location = new System.Drawing.Point(8, 97);
            this.BtnEmpleados.Margin = new System.Windows.Forms.Padding(2);
            this.BtnEmpleados.Name = "BtnEmpleados";
            this.BtnEmpleados.Size = new System.Drawing.Size(127, 31);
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
            this.BtnPlanCuentas.Location = new System.Drawing.Point(8, 126);
            this.BtnPlanCuentas.Margin = new System.Windows.Forms.Padding(2);
            this.BtnPlanCuentas.Name = "BtnPlanCuentas";
            this.BtnPlanCuentas.Size = new System.Drawing.Size(127, 31);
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
            this.BtnTablas.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnTablas.ForeColor = System.Drawing.Color.White;
            this.BtnTablas.Location = new System.Drawing.Point(0, 204);
            this.BtnTablas.Margin = new System.Windows.Forms.Padding(2);
            this.BtnTablas.Name = "BtnTablas";
            this.BtnTablas.Size = new System.Drawing.Size(143, 41);
            this.BtnTablas.TabIndex = 11;
            this.BtnTablas.Text = "   TABLAS";
            this.BtnTablas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnTablas.UseVisualStyleBackColor = false;
            this.BtnTablas.Click += new System.EventHandler(this.BtnTablas_Click);
            // 
            // BtnActivosFijos
            // 
            this.BtnActivosFijos.AutoSize = true;
            this.BtnActivosFijos.BackColor = System.Drawing.Color.Transparent;
            this.BtnActivosFijos.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnActivosFijos.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnActivosFijos.ForeColor = System.Drawing.Color.White;
            this.BtnActivosFijos.Location = new System.Drawing.Point(1, 124);
            this.BtnActivosFijos.Margin = new System.Windows.Forms.Padding(2);
            this.BtnActivosFijos.Name = "BtnActivosFijos";
            this.BtnActivosFijos.Size = new System.Drawing.Size(141, 41);
            this.BtnActivosFijos.TabIndex = 10;
            this.BtnActivosFijos.Text = "ACTIVOS FIJOS";
            this.BtnActivosFijos.UseVisualStyleBackColor = false;
            this.BtnActivosFijos.Click += new System.EventHandler(this.BtnActivosFijos_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(-21, 70);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(165, 10);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // LblNombreEmpresa
            // 
            this.LblNombreEmpresa.AutoSize = true;
            this.LblNombreEmpresa.BackColor = System.Drawing.Color.Transparent;
            this.LblNombreEmpresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNombreEmpresa.ForeColor = System.Drawing.Color.Olive;
            this.LblNombreEmpresa.Location = new System.Drawing.Point(17, 53);
            this.LblNombreEmpresa.Name = "LblNombreEmpresa";
            this.LblNombreEmpresa.Size = new System.Drawing.Size(122, 18);
            this.LblNombreEmpresa.TabIndex = 7;
            this.LblNombreEmpresa.Text = "ESVALHOLDING";
            // 
            // LblLogoEmpresa
            // 
            this.LblLogoEmpresa.AutoSize = true;
            this.LblLogoEmpresa.BackColor = System.Drawing.Color.Transparent;
            this.LblLogoEmpresa.Font = new System.Drawing.Font("Broadway", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblLogoEmpresa.ForeColor = System.Drawing.Color.Olive;
            this.LblLogoEmpresa.Location = new System.Drawing.Point(33, 3);
            this.LblLogoEmpresa.Name = "LblLogoEmpresa";
            this.LblLogoEmpresa.Size = new System.Drawing.Size(94, 55);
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
            this.PnlWraper.Location = new System.Drawing.Point(144, 49);
            this.PnlWraper.Name = "PnlWraper";
            this.PnlWraper.Size = new System.Drawing.Size(1056, 621);
            this.PnlWraper.TabIndex = 2;
            // 
            // BtnCarpetas
            // 
            this.BtnCarpetas.AutoSize = true;
            this.BtnCarpetas.BackColor = System.Drawing.Color.Transparent;
            this.BtnCarpetas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnCarpetas.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCarpetas.ForeColor = System.Drawing.Color.White;
            this.BtnCarpetas.Location = new System.Drawing.Point(8, 37);
            this.BtnCarpetas.Margin = new System.Windows.Forms.Padding(2);
            this.BtnCarpetas.Name = "BtnCarpetas";
            this.BtnCarpetas.Size = new System.Drawing.Size(127, 31);
            this.BtnCarpetas.TabIndex = 17;
            this.BtnCarpetas.Text = "■  Carpetas";
            this.BtnCarpetas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCarpetas.UseVisualStyleBackColor = false;
            this.BtnCarpetas.Click += new System.EventHandler(this.BtnCarpetas_Click);
            // 
            // FrmMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(1200, 670);
            this.Controls.Add(this.PnlWraper);
            this.Controls.Add(this.PnlSidebarWraper);
            this.Controls.Add(this.PnlMenuTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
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
        private System.Windows.Forms.Button BtnAreas;
        private System.Windows.Forms.Button BtnVacaciones;
        private System.Windows.Forms.Button BtnEmpresas;
        private System.Windows.Forms.Button BtnDocumentos;
        private System.Windows.Forms.Button BtnCarpetas;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnCargarArchivo;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnMovimientos;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnBancos;
        ////private Bunifu.Framework.UI.BunifuFlatButton BtnDocumentos;
    }
}