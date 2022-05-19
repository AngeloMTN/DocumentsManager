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
            this.BnfGradientPanel = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.PnlTablasSubMenu = new System.Windows.Forms.Panel();
            this.BtnUsuarios = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnProveedores = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnPlanCuentas = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnEmpresas = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnEmpleados = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnAreas = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnCodigoCuentas = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnCarpetas = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnTablas = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnVacaciones = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnPrestamos = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnActivosFijos = new Bunifu.Framework.UI.BunifuFlatButton();
            this.PnlBancosSubMenu = new System.Windows.Forms.Panel();
            this.BtnCargarArchivo = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnMovimientos = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnBancos = new Bunifu.Framework.UI.BunifuFlatButton();
            this.BtnDocumentos = new Bunifu.Framework.UI.BunifuFlatButton();
            this.PnlLogo = new System.Windows.Forms.Panel();
            this.LblRheagerCode = new System.Windows.Forms.Label();
            this.LblLogoEmpresa = new System.Windows.Forms.Label();
            this.BnfLineSidebar = new Bunifu.Framework.UI.BunifuSeparator();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.BnfCurvaSidebar = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.MoverDashBoard = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.BnfRadioPanelChart = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.PnlWraper = new System.Windows.Forms.Panel();
            this.ColapzarBancos = new System.Windows.Forms.Timer(this.components);
            this.ColapzarTablas = new System.Windows.Forms.Timer(this.components);
            this.PnlMenuTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbxMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbxSalir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbxMenuSidebar)).BeginInit();
            this.PnlSidebarWraper.SuspendLayout();
            this.BnfGradientPanel.SuspendLayout();
            this.PnlTablasSubMenu.SuspendLayout();
            this.PnlBancosSubMenu.SuspendLayout();
            this.PnlLogo.SuspendLayout();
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
            this.PnlMenuTop.Size = new System.Drawing.Size(1195, 49);
            this.PnlMenuTop.TabIndex = 0;
            // 
            // PbxMinimizar
            // 
            this.PbxMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PbxMinimizar.Image = ((System.Drawing.Image)(resources.GetObject("PbxMinimizar.Image")));
            this.PbxMinimizar.Location = new System.Drawing.Point(1111, 10);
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
            this.PbxSalir.Location = new System.Drawing.Point(1156, 11);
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
            this.LblDashBoard.Size = new System.Drawing.Size(247, 19);
            this.LblDashBoard.TabIndex = 1;
            this.LblDashBoard.Text = "ADMINISTRACION de DOCUMENTOS";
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
            this.PnlSidebarWraper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.PnlSidebarWraper.Controls.Add(this.BnfGradientPanel);
            this.PnlSidebarWraper.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlSidebarWraper.Location = new System.Drawing.Point(0, 49);
            this.PnlSidebarWraper.Name = "PnlSidebarWraper";
            this.PnlSidebarWraper.Size = new System.Drawing.Size(194, 631);
            this.PnlSidebarWraper.TabIndex = 1;
            // 
            // BnfGradientPanel
            // 
            this.BnfGradientPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.BnfGradientPanel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BnfGradientPanel.BackgroundImage")));
            this.BnfGradientPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BnfGradientPanel.Controls.Add(this.PnlTablasSubMenu);
            this.BnfGradientPanel.Controls.Add(this.BtnTablas);
            this.BnfGradientPanel.Controls.Add(this.BtnVacaciones);
            this.BnfGradientPanel.Controls.Add(this.BtnPrestamos);
            this.BnfGradientPanel.Controls.Add(this.BtnActivosFijos);
            this.BnfGradientPanel.Controls.Add(this.PnlBancosSubMenu);
            this.BnfGradientPanel.Controls.Add(this.BtnBancos);
            this.BnfGradientPanel.Controls.Add(this.BtnDocumentos);
            this.BnfGradientPanel.Controls.Add(this.PnlLogo);
            this.BnfGradientPanel.GradientBottomLeft = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(21)))), ((int)(((byte)(80)))));
            this.BnfGradientPanel.GradientBottomRight = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(21)))), ((int)(((byte)(80)))));
            this.BnfGradientPanel.GradientTopLeft = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(21)))), ((int)(((byte)(80)))));
            this.BnfGradientPanel.GradientTopRight = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.BnfGradientPanel.Location = new System.Drawing.Point(3, 6);
            this.BnfGradientPanel.Name = "BnfGradientPanel";
            this.BnfGradientPanel.Quality = 10;
            this.BnfGradientPanel.Size = new System.Drawing.Size(191, 622);
            this.BnfGradientPanel.TabIndex = 0;
            // 
            // PnlTablasSubMenu
            // 
            this.PnlTablasSubMenu.BackColor = System.Drawing.Color.Transparent;
            this.PnlTablasSubMenu.Controls.Add(this.BtnUsuarios);
            this.PnlTablasSubMenu.Controls.Add(this.BtnProveedores);
            this.PnlTablasSubMenu.Controls.Add(this.BtnPlanCuentas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnEmpresas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnEmpleados);
            this.PnlTablasSubMenu.Controls.Add(this.BtnAreas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnCodigoCuentas);
            this.PnlTablasSubMenu.Controls.Add(this.BtnCarpetas);
            this.PnlTablasSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlTablasSubMenu.Location = new System.Drawing.Point(0, 343);
            this.PnlTablasSubMenu.Margin = new System.Windows.Forms.Padding(2);
            this.PnlTablasSubMenu.Name = "PnlTablasSubMenu";
            this.PnlTablasSubMenu.Size = new System.Drawing.Size(191, 248);
            this.PnlTablasSubMenu.TabIndex = 45;
            // 
            // BtnUsuarios
            // 
            this.BtnUsuarios.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnUsuarios.BackColor = System.Drawing.Color.Transparent;
            this.BtnUsuarios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnUsuarios.BorderRadius = 7;
            this.BtnUsuarios.ButtonText = "     ■ Usuarios";
            this.BtnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnUsuarios.DisabledColor = System.Drawing.Color.Gray;
            this.BtnUsuarios.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnUsuarios.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnUsuarios.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnUsuarios.Iconimage = null;
            this.BtnUsuarios.Iconimage_right = null;
            this.BtnUsuarios.Iconimage_right_Selected = null;
            this.BtnUsuarios.Iconimage_Selected = null;
            this.BtnUsuarios.IconMarginLeft = 0;
            this.BtnUsuarios.IconMarginRight = 0;
            this.BtnUsuarios.IconRightVisible = true;
            this.BtnUsuarios.IconRightZoom = 0D;
            this.BtnUsuarios.IconVisible = true;
            this.BtnUsuarios.IconZoom = 50D;
            this.BtnUsuarios.IsTab = false;
            this.BtnUsuarios.Location = new System.Drawing.Point(0, 168);
            this.BtnUsuarios.Margin = new System.Windows.Forms.Padding(4);
            this.BtnUsuarios.Name = "BtnUsuarios";
            this.BtnUsuarios.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnUsuarios.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnUsuarios.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnUsuarios.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnUsuarios.selected = false;
            this.BtnUsuarios.Size = new System.Drawing.Size(191, 24);
            this.BtnUsuarios.TabIndex = 33;
            this.BtnUsuarios.Text = "     ■ Usuarios";
            this.BtnUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnUsuarios.Textcolor = System.Drawing.Color.White;
            this.BtnUsuarios.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnUsuarios.Click += new System.EventHandler(this.BtnUsuarios_Click);
            // 
            // BtnProveedores
            // 
            this.BtnProveedores.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnProveedores.BackColor = System.Drawing.Color.Transparent;
            this.BtnProveedores.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnProveedores.BorderRadius = 7;
            this.BtnProveedores.ButtonText = "     ■ Proveedores";
            this.BtnProveedores.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProveedores.DisabledColor = System.Drawing.Color.Gray;
            this.BtnProveedores.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnProveedores.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProveedores.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnProveedores.Iconimage = null;
            this.BtnProveedores.Iconimage_right = null;
            this.BtnProveedores.Iconimage_right_Selected = null;
            this.BtnProveedores.Iconimage_Selected = null;
            this.BtnProveedores.IconMarginLeft = 0;
            this.BtnProveedores.IconMarginRight = 0;
            this.BtnProveedores.IconRightVisible = true;
            this.BtnProveedores.IconRightZoom = 0D;
            this.BtnProveedores.IconVisible = true;
            this.BtnProveedores.IconZoom = 50D;
            this.BtnProveedores.IsTab = false;
            this.BtnProveedores.Location = new System.Drawing.Point(0, 144);
            this.BtnProveedores.Margin = new System.Windows.Forms.Padding(4);
            this.BtnProveedores.Name = "BtnProveedores";
            this.BtnProveedores.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnProveedores.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnProveedores.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnProveedores.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnProveedores.selected = false;
            this.BtnProveedores.Size = new System.Drawing.Size(191, 24);
            this.BtnProveedores.TabIndex = 32;
            this.BtnProveedores.Text = "     ■ Proveedores";
            this.BtnProveedores.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnProveedores.Textcolor = System.Drawing.Color.White;
            this.BtnProveedores.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProveedores.Click += new System.EventHandler(this.BtnProveedores_Click);
            // 
            // BtnPlanCuentas
            // 
            this.BtnPlanCuentas.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnPlanCuentas.BackColor = System.Drawing.Color.Transparent;
            this.BtnPlanCuentas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnPlanCuentas.BorderRadius = 7;
            this.BtnPlanCuentas.ButtonText = "     ■ Plan Cuentas";
            this.BtnPlanCuentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPlanCuentas.DisabledColor = System.Drawing.Color.Gray;
            this.BtnPlanCuentas.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnPlanCuentas.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPlanCuentas.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnPlanCuentas.Iconimage = null;
            this.BtnPlanCuentas.Iconimage_right = null;
            this.BtnPlanCuentas.Iconimage_right_Selected = null;
            this.BtnPlanCuentas.Iconimage_Selected = null;
            this.BtnPlanCuentas.IconMarginLeft = 0;
            this.BtnPlanCuentas.IconMarginRight = 0;
            this.BtnPlanCuentas.IconRightVisible = true;
            this.BtnPlanCuentas.IconRightZoom = 0D;
            this.BtnPlanCuentas.IconVisible = true;
            this.BtnPlanCuentas.IconZoom = 50D;
            this.BtnPlanCuentas.IsTab = false;
            this.BtnPlanCuentas.Location = new System.Drawing.Point(0, 120);
            this.BtnPlanCuentas.Margin = new System.Windows.Forms.Padding(4);
            this.BtnPlanCuentas.Name = "BtnPlanCuentas";
            this.BtnPlanCuentas.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnPlanCuentas.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnPlanCuentas.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnPlanCuentas.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnPlanCuentas.selected = false;
            this.BtnPlanCuentas.Size = new System.Drawing.Size(191, 24);
            this.BtnPlanCuentas.TabIndex = 31;
            this.BtnPlanCuentas.Text = "     ■ Plan Cuentas";
            this.BtnPlanCuentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPlanCuentas.Textcolor = System.Drawing.Color.White;
            this.BtnPlanCuentas.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPlanCuentas.Click += new System.EventHandler(this.BtnPlanCuentas_Click);
            // 
            // BtnEmpresas
            // 
            this.BtnEmpresas.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnEmpresas.BackColor = System.Drawing.Color.Transparent;
            this.BtnEmpresas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnEmpresas.BorderRadius = 7;
            this.BtnEmpresas.ButtonText = "     ■ Empresas";
            this.BtnEmpresas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEmpresas.DisabledColor = System.Drawing.Color.Gray;
            this.BtnEmpresas.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnEmpresas.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEmpresas.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnEmpresas.Iconimage = null;
            this.BtnEmpresas.Iconimage_right = null;
            this.BtnEmpresas.Iconimage_right_Selected = null;
            this.BtnEmpresas.Iconimage_Selected = null;
            this.BtnEmpresas.IconMarginLeft = 0;
            this.BtnEmpresas.IconMarginRight = 0;
            this.BtnEmpresas.IconRightVisible = true;
            this.BtnEmpresas.IconRightZoom = 0D;
            this.BtnEmpresas.IconVisible = true;
            this.BtnEmpresas.IconZoom = 50D;
            this.BtnEmpresas.IsTab = false;
            this.BtnEmpresas.Location = new System.Drawing.Point(0, 96);
            this.BtnEmpresas.Margin = new System.Windows.Forms.Padding(4);
            this.BtnEmpresas.Name = "BtnEmpresas";
            this.BtnEmpresas.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnEmpresas.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnEmpresas.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnEmpresas.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnEmpresas.selected = false;
            this.BtnEmpresas.Size = new System.Drawing.Size(191, 24);
            this.BtnEmpresas.TabIndex = 30;
            this.BtnEmpresas.Text = "     ■ Empresas";
            this.BtnEmpresas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnEmpresas.Textcolor = System.Drawing.Color.White;
            this.BtnEmpresas.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEmpresas.Click += new System.EventHandler(this.BtnEmpresas_Click);
            // 
            // BtnEmpleados
            // 
            this.BtnEmpleados.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnEmpleados.BackColor = System.Drawing.Color.Transparent;
            this.BtnEmpleados.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnEmpleados.BorderRadius = 7;
            this.BtnEmpleados.ButtonText = "     ■ Empleados";
            this.BtnEmpleados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEmpleados.DisabledColor = System.Drawing.Color.Gray;
            this.BtnEmpleados.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnEmpleados.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEmpleados.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnEmpleados.Iconimage = null;
            this.BtnEmpleados.Iconimage_right = null;
            this.BtnEmpleados.Iconimage_right_Selected = null;
            this.BtnEmpleados.Iconimage_Selected = null;
            this.BtnEmpleados.IconMarginLeft = 0;
            this.BtnEmpleados.IconMarginRight = 0;
            this.BtnEmpleados.IconRightVisible = true;
            this.BtnEmpleados.IconRightZoom = 0D;
            this.BtnEmpleados.IconVisible = true;
            this.BtnEmpleados.IconZoom = 50D;
            this.BtnEmpleados.IsTab = false;
            this.BtnEmpleados.Location = new System.Drawing.Point(0, 72);
            this.BtnEmpleados.Margin = new System.Windows.Forms.Padding(4);
            this.BtnEmpleados.Name = "BtnEmpleados";
            this.BtnEmpleados.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnEmpleados.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnEmpleados.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnEmpleados.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnEmpleados.selected = false;
            this.BtnEmpleados.Size = new System.Drawing.Size(191, 24);
            this.BtnEmpleados.TabIndex = 29;
            this.BtnEmpleados.Text = "     ■ Empleados";
            this.BtnEmpleados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnEmpleados.Textcolor = System.Drawing.Color.White;
            this.BtnEmpleados.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEmpleados.Click += new System.EventHandler(this.BtnEmpleados_Click);
            // 
            // BtnAreas
            // 
            this.BtnAreas.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnAreas.BackColor = System.Drawing.Color.Transparent;
            this.BtnAreas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnAreas.BorderRadius = 7;
            this.BtnAreas.ButtonText = "     ■ Areas";
            this.BtnAreas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAreas.DisabledColor = System.Drawing.Color.Gray;
            this.BtnAreas.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnAreas.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAreas.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnAreas.Iconimage = null;
            this.BtnAreas.Iconimage_right = null;
            this.BtnAreas.Iconimage_right_Selected = null;
            this.BtnAreas.Iconimage_Selected = null;
            this.BtnAreas.IconMarginLeft = 0;
            this.BtnAreas.IconMarginRight = 0;
            this.BtnAreas.IconRightVisible = true;
            this.BtnAreas.IconRightZoom = 0D;
            this.BtnAreas.IconVisible = true;
            this.BtnAreas.IconZoom = 50D;
            this.BtnAreas.IsTab = false;
            this.BtnAreas.Location = new System.Drawing.Point(0, 48);
            this.BtnAreas.Margin = new System.Windows.Forms.Padding(4);
            this.BtnAreas.Name = "BtnAreas";
            this.BtnAreas.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnAreas.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnAreas.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnAreas.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnAreas.selected = false;
            this.BtnAreas.Size = new System.Drawing.Size(191, 24);
            this.BtnAreas.TabIndex = 27;
            this.BtnAreas.Text = "     ■ Areas";
            this.BtnAreas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnAreas.Textcolor = System.Drawing.Color.White;
            this.BtnAreas.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAreas.Click += new System.EventHandler(this.BtnAreas_Click);
            // 
            // BtnCodigoCuentas
            // 
            this.BtnCodigoCuentas.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnCodigoCuentas.BackColor = System.Drawing.Color.Transparent;
            this.BtnCodigoCuentas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnCodigoCuentas.BorderRadius = 7;
            this.BtnCodigoCuentas.ButtonText = "     ■ Codigo Cuentas";
            this.BtnCodigoCuentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCodigoCuentas.DisabledColor = System.Drawing.Color.Gray;
            this.BtnCodigoCuentas.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnCodigoCuentas.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCodigoCuentas.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnCodigoCuentas.Iconimage = null;
            this.BtnCodigoCuentas.Iconimage_right = null;
            this.BtnCodigoCuentas.Iconimage_right_Selected = null;
            this.BtnCodigoCuentas.Iconimage_Selected = null;
            this.BtnCodigoCuentas.IconMarginLeft = 0;
            this.BtnCodigoCuentas.IconMarginRight = 0;
            this.BtnCodigoCuentas.IconRightVisible = true;
            this.BtnCodigoCuentas.IconRightZoom = 0D;
            this.BtnCodigoCuentas.IconVisible = true;
            this.BtnCodigoCuentas.IconZoom = 50D;
            this.BtnCodigoCuentas.IsTab = false;
            this.BtnCodigoCuentas.Location = new System.Drawing.Point(0, 24);
            this.BtnCodigoCuentas.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCodigoCuentas.Name = "BtnCodigoCuentas";
            this.BtnCodigoCuentas.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnCodigoCuentas.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnCodigoCuentas.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnCodigoCuentas.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnCodigoCuentas.selected = false;
            this.BtnCodigoCuentas.Size = new System.Drawing.Size(191, 24);
            this.BtnCodigoCuentas.TabIndex = 17;
            this.BtnCodigoCuentas.Text = "     ■ Codigo Cuentas";
            this.BtnCodigoCuentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCodigoCuentas.Textcolor = System.Drawing.Color.White;
            this.BtnCodigoCuentas.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCodigoCuentas.Click += new System.EventHandler(this.BtnCodigoCuentas_Click);
            // 
            // BtnCarpetas
            // 
            this.BtnCarpetas.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnCarpetas.BackColor = System.Drawing.Color.Transparent;
            this.BtnCarpetas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnCarpetas.BorderRadius = 7;
            this.BtnCarpetas.ButtonText = "     ■ Carpetas";
            this.BtnCarpetas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCarpetas.DisabledColor = System.Drawing.Color.Gray;
            this.BtnCarpetas.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnCarpetas.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCarpetas.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnCarpetas.Iconimage = null;
            this.BtnCarpetas.Iconimage_right = null;
            this.BtnCarpetas.Iconimage_right_Selected = null;
            this.BtnCarpetas.Iconimage_Selected = null;
            this.BtnCarpetas.IconMarginLeft = 0;
            this.BtnCarpetas.IconMarginRight = 0;
            this.BtnCarpetas.IconRightVisible = true;
            this.BtnCarpetas.IconRightZoom = 0D;
            this.BtnCarpetas.IconVisible = true;
            this.BtnCarpetas.IconZoom = 50D;
            this.BtnCarpetas.IsTab = false;
            this.BtnCarpetas.Location = new System.Drawing.Point(0, 0);
            this.BtnCarpetas.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCarpetas.Name = "BtnCarpetas";
            this.BtnCarpetas.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnCarpetas.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnCarpetas.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnCarpetas.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnCarpetas.selected = false;
            this.BtnCarpetas.Size = new System.Drawing.Size(191, 24);
            this.BtnCarpetas.TabIndex = 16;
            this.BtnCarpetas.Text = "     ■ Carpetas";
            this.BtnCarpetas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCarpetas.Textcolor = System.Drawing.Color.White;
            this.BtnCarpetas.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCarpetas.Click += new System.EventHandler(this.BtnCarpetas_Click);
            // 
            // BtnTablas
            // 
            this.BtnTablas.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnTablas.BackColor = System.Drawing.Color.Transparent;
            this.BtnTablas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnTablas.BorderRadius = 0;
            this.BtnTablas.ButtonText = "TABLAS";
            this.BtnTablas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnTablas.DisabledColor = System.Drawing.Color.Gray;
            this.BtnTablas.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnTablas.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnTablas.Iconimage = null;
            this.BtnTablas.Iconimage_right = ((System.Drawing.Image)(resources.GetObject("BtnTablas.Iconimage_right")));
            this.BtnTablas.Iconimage_right_Selected = null;
            this.BtnTablas.Iconimage_Selected = null;
            this.BtnTablas.IconMarginLeft = 0;
            this.BtnTablas.IconMarginRight = 0;
            this.BtnTablas.IconRightVisible = true;
            this.BtnTablas.IconRightZoom = 0D;
            this.BtnTablas.IconVisible = true;
            this.BtnTablas.IconZoom = 55D;
            this.BtnTablas.IsTab = false;
            this.BtnTablas.Location = new System.Drawing.Point(0, 306);
            this.BtnTablas.Name = "BtnTablas";
            this.BtnTablas.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnTablas.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnTablas.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnTablas.selected = false;
            this.BtnTablas.Size = new System.Drawing.Size(191, 37);
            this.BtnTablas.TabIndex = 44;
            this.BtnTablas.Text = "TABLAS";
            this.BtnTablas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnTablas.Textcolor = System.Drawing.Color.White;
            this.BtnTablas.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnTablas.Click += new System.EventHandler(this.BtnTablas_Click);
            // 
            // BtnVacaciones
            // 
            this.BtnVacaciones.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnVacaciones.BackColor = System.Drawing.Color.Transparent;
            this.BtnVacaciones.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnVacaciones.BorderRadius = 0;
            this.BtnVacaciones.ButtonText = "VACACIONES";
            this.BtnVacaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnVacaciones.DisabledColor = System.Drawing.Color.Gray;
            this.BtnVacaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnVacaciones.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnVacaciones.Iconimage = null;
            this.BtnVacaciones.Iconimage_right = ((System.Drawing.Image)(resources.GetObject("BtnVacaciones.Iconimage_right")));
            this.BtnVacaciones.Iconimage_right_Selected = null;
            this.BtnVacaciones.Iconimage_Selected = null;
            this.BtnVacaciones.IconMarginLeft = 0;
            this.BtnVacaciones.IconMarginRight = 0;
            this.BtnVacaciones.IconRightVisible = true;
            this.BtnVacaciones.IconRightZoom = 0D;
            this.BtnVacaciones.IconVisible = true;
            this.BtnVacaciones.IconZoom = 55D;
            this.BtnVacaciones.IsTab = false;
            this.BtnVacaciones.Location = new System.Drawing.Point(0, 269);
            this.BtnVacaciones.Name = "BtnVacaciones";
            this.BtnVacaciones.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnVacaciones.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnVacaciones.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnVacaciones.selected = false;
            this.BtnVacaciones.Size = new System.Drawing.Size(191, 37);
            this.BtnVacaciones.TabIndex = 43;
            this.BtnVacaciones.Text = "VACACIONES";
            this.BtnVacaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnVacaciones.Textcolor = System.Drawing.Color.White;
            this.BtnVacaciones.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnVacaciones.Click += new System.EventHandler(this.BtnVacaciones_Click);
            // 
            // BtnPrestamos
            // 
            this.BtnPrestamos.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnPrestamos.BackColor = System.Drawing.Color.Transparent;
            this.BtnPrestamos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnPrestamos.BorderRadius = 0;
            this.BtnPrestamos.ButtonText = "PRESTAMOS";
            this.BtnPrestamos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPrestamos.DisabledColor = System.Drawing.Color.Gray;
            this.BtnPrestamos.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnPrestamos.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnPrestamos.Iconimage = null;
            this.BtnPrestamos.Iconimage_right = ((System.Drawing.Image)(resources.GetObject("BtnPrestamos.Iconimage_right")));
            this.BtnPrestamos.Iconimage_right_Selected = null;
            this.BtnPrestamos.Iconimage_Selected = null;
            this.BtnPrestamos.IconMarginLeft = 0;
            this.BtnPrestamos.IconMarginRight = 0;
            this.BtnPrestamos.IconRightVisible = true;
            this.BtnPrestamos.IconRightZoom = 0D;
            this.BtnPrestamos.IconVisible = true;
            this.BtnPrestamos.IconZoom = 55D;
            this.BtnPrestamos.IsTab = false;
            this.BtnPrestamos.Location = new System.Drawing.Point(0, 232);
            this.BtnPrestamos.Name = "BtnPrestamos";
            this.BtnPrestamos.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnPrestamos.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnPrestamos.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnPrestamos.selected = false;
            this.BtnPrestamos.Size = new System.Drawing.Size(191, 37);
            this.BtnPrestamos.TabIndex = 42;
            this.BtnPrestamos.Text = "PRESTAMOS";
            this.BtnPrestamos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPrestamos.Textcolor = System.Drawing.Color.White;
            this.BtnPrestamos.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPrestamos.Click += new System.EventHandler(this.BtnPrestamos_Click);
            // 
            // BtnActivosFijos
            // 
            this.BtnActivosFijos.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnActivosFijos.BackColor = System.Drawing.Color.Transparent;
            this.BtnActivosFijos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnActivosFijos.BorderRadius = 0;
            this.BtnActivosFijos.ButtonText = "ACTIVOS FIJOS";
            this.BtnActivosFijos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnActivosFijos.DisabledColor = System.Drawing.Color.Gray;
            this.BtnActivosFijos.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnActivosFijos.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnActivosFijos.Iconimage = null;
            this.BtnActivosFijos.Iconimage_right = ((System.Drawing.Image)(resources.GetObject("BtnActivosFijos.Iconimage_right")));
            this.BtnActivosFijos.Iconimage_right_Selected = null;
            this.BtnActivosFijos.Iconimage_Selected = null;
            this.BtnActivosFijos.IconMarginLeft = 0;
            this.BtnActivosFijos.IconMarginRight = 0;
            this.BtnActivosFijos.IconRightVisible = true;
            this.BtnActivosFijos.IconRightZoom = 0D;
            this.BtnActivosFijos.IconVisible = true;
            this.BtnActivosFijos.IconZoom = 55D;
            this.BtnActivosFijos.IsTab = false;
            this.BtnActivosFijos.Location = new System.Drawing.Point(0, 195);
            this.BtnActivosFijos.Name = "BtnActivosFijos";
            this.BtnActivosFijos.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnActivosFijos.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnActivosFijos.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnActivosFijos.selected = false;
            this.BtnActivosFijos.Size = new System.Drawing.Size(191, 37);
            this.BtnActivosFijos.TabIndex = 41;
            this.BtnActivosFijos.Text = "ACTIVOS FIJOS";
            this.BtnActivosFijos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnActivosFijos.Textcolor = System.Drawing.Color.White;
            this.BtnActivosFijos.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnActivosFijos.Click += new System.EventHandler(this.BtnActivosFijos_Click);
            // 
            // PnlBancosSubMenu
            // 
            this.PnlBancosSubMenu.BackColor = System.Drawing.Color.Transparent;
            this.PnlBancosSubMenu.Controls.Add(this.BtnCargarArchivo);
            this.PnlBancosSubMenu.Controls.Add(this.BtnMovimientos);
            this.PnlBancosSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlBancosSubMenu.Location = new System.Drawing.Point(0, 141);
            this.PnlBancosSubMenu.Margin = new System.Windows.Forms.Padding(2);
            this.PnlBancosSubMenu.Name = "PnlBancosSubMenu";
            this.PnlBancosSubMenu.Size = new System.Drawing.Size(191, 54);
            this.PnlBancosSubMenu.TabIndex = 40;
            // 
            // BtnCargarArchivo
            // 
            this.BtnCargarArchivo.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnCargarArchivo.BackColor = System.Drawing.Color.Transparent;
            this.BtnCargarArchivo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnCargarArchivo.BorderRadius = 7;
            this.BtnCargarArchivo.ButtonText = "     ■ Cargar Archivo";
            this.BtnCargarArchivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCargarArchivo.DisabledColor = System.Drawing.Color.Gray;
            this.BtnCargarArchivo.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnCargarArchivo.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCargarArchivo.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnCargarArchivo.Iconimage = null;
            this.BtnCargarArchivo.Iconimage_right = null;
            this.BtnCargarArchivo.Iconimage_right_Selected = null;
            this.BtnCargarArchivo.Iconimage_Selected = null;
            this.BtnCargarArchivo.IconMarginLeft = 0;
            this.BtnCargarArchivo.IconMarginRight = 0;
            this.BtnCargarArchivo.IconRightVisible = true;
            this.BtnCargarArchivo.IconRightZoom = 0D;
            this.BtnCargarArchivo.IconVisible = true;
            this.BtnCargarArchivo.IconZoom = 50D;
            this.BtnCargarArchivo.IsTab = false;
            this.BtnCargarArchivo.Location = new System.Drawing.Point(0, 24);
            this.BtnCargarArchivo.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCargarArchivo.Name = "BtnCargarArchivo";
            this.BtnCargarArchivo.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnCargarArchivo.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnCargarArchivo.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnCargarArchivo.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnCargarArchivo.selected = false;
            this.BtnCargarArchivo.Size = new System.Drawing.Size(191, 24);
            this.BtnCargarArchivo.TabIndex = 18;
            this.BtnCargarArchivo.Text = "     ■ Cargar Archivo";
            this.BtnCargarArchivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCargarArchivo.Textcolor = System.Drawing.Color.White;
            this.BtnCargarArchivo.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCargarArchivo.Click += new System.EventHandler(this.BtnCargarArchivo_Click);
            // 
            // BtnMovimientos
            // 
            this.BtnMovimientos.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnMovimientos.BackColor = System.Drawing.Color.Transparent;
            this.BtnMovimientos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnMovimientos.BorderRadius = 7;
            this.BtnMovimientos.ButtonText = "     ■ Movimientos";
            this.BtnMovimientos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnMovimientos.DisabledColor = System.Drawing.Color.Gray;
            this.BtnMovimientos.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnMovimientos.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnMovimientos.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnMovimientos.Iconimage = null;
            this.BtnMovimientos.Iconimage_right = null;
            this.BtnMovimientos.Iconimage_right_Selected = null;
            this.BtnMovimientos.Iconimage_Selected = null;
            this.BtnMovimientos.IconMarginLeft = 0;
            this.BtnMovimientos.IconMarginRight = 0;
            this.BtnMovimientos.IconRightVisible = true;
            this.BtnMovimientos.IconRightZoom = 0D;
            this.BtnMovimientos.IconVisible = true;
            this.BtnMovimientos.IconZoom = 50D;
            this.BtnMovimientos.IsTab = false;
            this.BtnMovimientos.Location = new System.Drawing.Point(0, 0);
            this.BtnMovimientos.Margin = new System.Windows.Forms.Padding(4);
            this.BtnMovimientos.Name = "BtnMovimientos";
            this.BtnMovimientos.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnMovimientos.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnMovimientos.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnMovimientos.Padding = new System.Windows.Forms.Padding(19, 0, 0, 0);
            this.BtnMovimientos.selected = false;
            this.BtnMovimientos.Size = new System.Drawing.Size(191, 24);
            this.BtnMovimientos.TabIndex = 17;
            this.BtnMovimientos.Text = "     ■ Movimientos";
            this.BtnMovimientos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnMovimientos.Textcolor = System.Drawing.Color.White;
            this.BtnMovimientos.TextFont = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnMovimientos.Click += new System.EventHandler(this.BtnMovimientos_Click);
            // 
            // BtnBancos
            // 
            this.BtnBancos.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnBancos.BackColor = System.Drawing.Color.Transparent;
            this.BtnBancos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnBancos.BorderRadius = 0;
            this.BtnBancos.ButtonText = "BANCOS";
            this.BtnBancos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnBancos.DisabledColor = System.Drawing.Color.Gray;
            this.BtnBancos.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnBancos.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnBancos.Iconimage = null;
            this.BtnBancos.Iconimage_right = ((System.Drawing.Image)(resources.GetObject("BtnBancos.Iconimage_right")));
            this.BtnBancos.Iconimage_right_Selected = null;
            this.BtnBancos.Iconimage_Selected = null;
            this.BtnBancos.IconMarginLeft = 0;
            this.BtnBancos.IconMarginRight = 0;
            this.BtnBancos.IconRightVisible = true;
            this.BtnBancos.IconRightZoom = 0D;
            this.BtnBancos.IconVisible = true;
            this.BtnBancos.IconZoom = 55D;
            this.BtnBancos.IsTab = false;
            this.BtnBancos.Location = new System.Drawing.Point(0, 104);
            this.BtnBancos.Name = "BtnBancos";
            this.BtnBancos.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnBancos.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnBancos.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnBancos.selected = false;
            this.BtnBancos.Size = new System.Drawing.Size(191, 37);
            this.BtnBancos.TabIndex = 39;
            this.BtnBancos.Text = "BANCOS";
            this.BtnBancos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnBancos.Textcolor = System.Drawing.Color.White;
            this.BtnBancos.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnBancos.Click += new System.EventHandler(this.BtnBancos_Click);
            // 
            // BtnDocumentos
            // 
            this.BtnDocumentos.Activecolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnDocumentos.BackColor = System.Drawing.Color.Transparent;
            this.BtnDocumentos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnDocumentos.BorderRadius = 0;
            this.BtnDocumentos.ButtonText = "DOCUMENTOS";
            this.BtnDocumentos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnDocumentos.DisabledColor = System.Drawing.Color.Gray;
            this.BtnDocumentos.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnDocumentos.Iconcolor = System.Drawing.Color.Transparent;
            this.BtnDocumentos.Iconimage = null;
            this.BtnDocumentos.Iconimage_right = ((System.Drawing.Image)(resources.GetObject("BtnDocumentos.Iconimage_right")));
            this.BtnDocumentos.Iconimage_right_Selected = null;
            this.BtnDocumentos.Iconimage_Selected = null;
            this.BtnDocumentos.IconMarginLeft = 0;
            this.BtnDocumentos.IconMarginRight = 0;
            this.BtnDocumentos.IconRightVisible = true;
            this.BtnDocumentos.IconRightZoom = 0D;
            this.BtnDocumentos.IconVisible = true;
            this.BtnDocumentos.IconZoom = 55D;
            this.BtnDocumentos.IsTab = false;
            this.BtnDocumentos.Location = new System.Drawing.Point(0, 67);
            this.BtnDocumentos.Name = "BtnDocumentos";
            this.BtnDocumentos.Normalcolor = System.Drawing.Color.Transparent;
            this.BtnDocumentos.OnHovercolor = System.Drawing.Color.DarkGoldenrod;
            this.BtnDocumentos.OnHoverTextColor = System.Drawing.Color.White;
            this.BtnDocumentos.selected = false;
            this.BtnDocumentos.Size = new System.Drawing.Size(191, 37);
            this.BtnDocumentos.TabIndex = 38;
            this.BtnDocumentos.Text = "DOCUMENTOS";
            this.BtnDocumentos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnDocumentos.Textcolor = System.Drawing.Color.White;
            this.BtnDocumentos.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDocumentos.Click += new System.EventHandler(this.BtnDocumentos_Click);
            // 
            // PnlLogo
            // 
            this.PnlLogo.BackColor = System.Drawing.Color.Transparent;
            this.PnlLogo.Controls.Add(this.LblRheagerCode);
            this.PnlLogo.Controls.Add(this.LblLogoEmpresa);
            this.PnlLogo.Controls.Add(this.BnfLineSidebar);
            this.PnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlLogo.Location = new System.Drawing.Point(0, 0);
            this.PnlLogo.Margin = new System.Windows.Forms.Padding(2);
            this.PnlLogo.Name = "PnlLogo";
            this.PnlLogo.Size = new System.Drawing.Size(191, 67);
            this.PnlLogo.TabIndex = 35;
            // 
            // LblRheagerCode
            // 
            this.LblRheagerCode.AutoSize = true;
            this.LblRheagerCode.BackColor = System.Drawing.Color.Transparent;
            this.LblRheagerCode.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRheagerCode.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.LblRheagerCode.Location = new System.Drawing.Point(73, 20);
            this.LblRheagerCode.Name = "LblRheagerCode";
            this.LblRheagerCode.Size = new System.Drawing.Size(113, 18);
            this.LblRheagerCode.TabIndex = 31;
            this.LblRheagerCode.Text = "ESVALHOLDING";
            // 
            // LblLogoEmpresa
            // 
            this.LblLogoEmpresa.AutoSize = true;
            this.LblLogoEmpresa.BackColor = System.Drawing.Color.Transparent;
            this.LblLogoEmpresa.Font = new System.Drawing.Font("Broadway", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblLogoEmpresa.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.LblLogoEmpresa.Location = new System.Drawing.Point(-6, -1);
            this.LblLogoEmpresa.Name = "LblLogoEmpresa";
            this.LblLogoEmpresa.Size = new System.Drawing.Size(94, 55);
            this.LblLogoEmpresa.TabIndex = 33;
            this.LblLogoEmpresa.Text = "EV";
            // 
            // BnfLineSidebar
            // 
            this.BnfLineSidebar.BackColor = System.Drawing.Color.Transparent;
            this.BnfLineSidebar.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BnfLineSidebar.LineThickness = 1;
            this.BnfLineSidebar.Location = new System.Drawing.Point(4, 50);
            this.BnfLineSidebar.Margin = new System.Windows.Forms.Padding(4);
            this.BnfLineSidebar.Name = "BnfLineSidebar";
            this.BnfLineSidebar.Size = new System.Drawing.Size(182, 9);
            this.BnfLineSidebar.TabIndex = 32;
            this.BnfLineSidebar.Transparency = 255;
            this.BnfLineSidebar.Vertical = false;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 5;
            this.bunifuElipse1.TargetControl = this;
            // 
            // BnfCurvaSidebar
            // 
            this.BnfCurvaSidebar.ElipseRadius = 7;
            this.BnfCurvaSidebar.TargetControl = this.BnfGradientPanel;
            // 
            // MoverDashBoard
            // 
            this.MoverDashBoard.Fixed = true;
            this.MoverDashBoard.Horizontal = true;
            this.MoverDashBoard.TargetControl = this.PnlMenuTop;
            this.MoverDashBoard.Vertical = true;
            // 
            // BnfRadioPanelChart
            // 
            this.BnfRadioPanelChart.ElipseRadius = 5;
            this.BnfRadioPanelChart.TargetControl = this;
            // 
            // PnlWraper
            // 
            this.PnlWraper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.PnlWraper.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PnlWraper.BackgroundImage")));
            this.PnlWraper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PnlWraper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlWraper.Location = new System.Drawing.Point(194, 49);
            this.PnlWraper.Name = "PnlWraper";
            this.PnlWraper.Size = new System.Drawing.Size(1001, 631);
            this.PnlWraper.TabIndex = 2;
            // 
            // FrmMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(1195, 680);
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
            this.BnfGradientPanel.ResumeLayout(false);
            this.PnlTablasSubMenu.ResumeLayout(false);
            this.PnlBancosSubMenu.ResumeLayout(false);
            this.PnlLogo.ResumeLayout(false);
            this.PnlLogo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlMenuTop;
        private System.Windows.Forms.Panel PnlSidebarWraper;
        private System.Windows.Forms.PictureBox PbxSalir;
        private System.Windows.Forms.Label LblDashBoard;
        private System.Windows.Forms.PictureBox PbxMenuSidebar;
        private Bunifu.Framework.UI.BunifuGradientPanel BnfGradientPanel;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse BnfCurvaSidebar;
        private Bunifu.Framework.UI.BunifuDragControl MoverDashBoard;
        private Bunifu.Framework.UI.BunifuElipse BnfRadioPanelChart;
        private System.Windows.Forms.Panel PnlWraper;
        private System.Windows.Forms.PictureBox PbxMinimizar;
        private System.Windows.Forms.Timer ColapzarBancos;
        private System.Windows.Forms.Timer ColapzarTablas;
        private System.Windows.Forms.Panel PnlLogo;
        private System.Windows.Forms.Label LblRheagerCode;
        private System.Windows.Forms.Label LblLogoEmpresa;
        private Bunifu.Framework.UI.BunifuSeparator BnfLineSidebar;
        private System.Windows.Forms.Panel PnlTablasSubMenu;
        private Bunifu.Framework.UI.BunifuFlatButton BtnUsuarios;
        private Bunifu.Framework.UI.BunifuFlatButton BtnProveedores;
        private Bunifu.Framework.UI.BunifuFlatButton BtnPlanCuentas;
        private Bunifu.Framework.UI.BunifuFlatButton BtnEmpresas;
        private Bunifu.Framework.UI.BunifuFlatButton BtnEmpleados;
        private Bunifu.Framework.UI.BunifuFlatButton BtnAreas;
        private Bunifu.Framework.UI.BunifuFlatButton BtnCodigoCuentas;
        private Bunifu.Framework.UI.BunifuFlatButton BtnCarpetas;
        private Bunifu.Framework.UI.BunifuFlatButton BtnTablas;
        private Bunifu.Framework.UI.BunifuFlatButton BtnVacaciones;
        private Bunifu.Framework.UI.BunifuFlatButton BtnPrestamos;
        private Bunifu.Framework.UI.BunifuFlatButton BtnActivosFijos;
        private System.Windows.Forms.Panel PnlBancosSubMenu;
        private Bunifu.Framework.UI.BunifuFlatButton BtnCargarArchivo;
        private Bunifu.Framework.UI.BunifuFlatButton BtnMovimientos;
        private Bunifu.Framework.UI.BunifuFlatButton BtnBancos;
        private Bunifu.Framework.UI.BunifuFlatButton BtnDocumentos;
    }
}