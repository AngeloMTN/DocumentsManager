namespace DocumentsManager
{
    partial class FrmMantenimientoMovimientos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMantenimientoMovimientos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.TpgListado = new System.Windows.Forms.TabPage();
            this.BtnReportes = new Bunifu.Framework.UI.BunifuThinButton2();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.TxtTotalRegistros = new System.Windows.Forms.TextBox();
            this.TxtTotalValores = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.DtpFiltroHasta = new System.Windows.Forms.DateTimePicker();
            this.LblFiltroHasta = new System.Windows.Forms.Label();
            this.LblFiltroDesde = new System.Windows.Forms.Label();
            this.DtpFiltroDesde = new System.Windows.Forms.DateTimePicker();
            this.RbtBeneficiario = new System.Windows.Forms.RadioButton();
            this.RbtCedula = new System.Windows.Forms.RadioButton();
            this.RbtReferencia = new System.Windows.Forms.RadioButton();
            this.BtnFiltroBuscar = new System.Windows.Forms.Button();
            this.CmbFiltroCodigoCuentas = new System.Windows.Forms.ComboBox();
            this.TxtFiltroNombre = new System.Windows.Forms.TextBox();
            this.LblFiltroCodigoCuentas = new System.Windows.Forms.Label();
            this.DgvMovimientos = new System.Windows.Forms.DataGridView();
            this.TpgMantenimiento = new System.Windows.Forms.TabPage();
            this.BtnCancelar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnGrabar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnEliminar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnModificar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TxtCedula = new System.Windows.Forms.TextBox();
            this.LblCedula = new System.Windows.Forms.Label();
            this.TxtNroRefBco = new System.Windows.Forms.TextBox();
            this.LblNroRefBco = new System.Windows.Forms.Label();
            this.TxtId = new System.Windows.Forms.TextBox();
            this.LblId = new System.Windows.Forms.Label();
            this.TxtOrden = new System.Windows.Forms.TextBox();
            this.LblOrden = new System.Windows.Forms.Label();
            this.TxtEstado = new System.Windows.Forms.TextBox();
            this.LblEstado = new System.Windows.Forms.Label();
            this.TxtValor = new System.Windows.Forms.TextBox();
            this.TxtDescripcion = new System.Windows.Forms.TextBox();
            this.LblValor = new System.Windows.Forms.Label();
            this.TxtBeneficiario = new System.Windows.Forms.TextBox();
            this.LblBeneficiario = new System.Windows.Forms.Label();
            this.LblDescripcion = new System.Windows.Forms.Label();
            this.TxtBanco = new System.Windows.Forms.TextBox();
            this.TxtCuenta = new System.Windows.Forms.TextBox();
            this.LblCuenta = new System.Windows.Forms.Label();
            this.TxtReferencia = new System.Windows.Forms.TextBox();
            this.LblReferencia = new System.Windows.Forms.Label();
            this.TxtFecha = new System.Windows.Forms.TextBox();
            this.LblFecha = new System.Windows.Forms.Label();
            this.CmbCodigoCuentas = new System.Windows.Forms.ComboBox();
            this.TxtCodigo = new System.Windows.Forms.TextBox();
            this.LblCodigoCuentas = new System.Windows.Forms.Label();
            this.LblBanco = new System.Windows.Forms.Label();
            this.LblCodigo = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.TpgListado.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvMovimientos)).BeginInit();
            this.TpgMantenimiento.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.TpgListado);
            this.tabControl1.Controls.Add(this.TpgMantenimiento);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ItemSize = new System.Drawing.Size(56, 30);
            this.tabControl1.Location = new System.Drawing.Point(8, 6);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(968, 569);
            this.tabControl1.TabIndex = 23;
            // 
            // TpgListado
            // 
            this.TpgListado.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgListado.Controls.Add(this.BtnReportes);
            this.TpgListado.Controls.Add(this.groupBox3);
            this.TpgListado.Controls.Add(this.groupBox2);
            this.TpgListado.Controls.Add(this.DgvMovimientos);
            this.TpgListado.Location = new System.Drawing.Point(4, 34);
            this.TpgListado.Margin = new System.Windows.Forms.Padding(2);
            this.TpgListado.Name = "TpgListado";
            this.TpgListado.Padding = new System.Windows.Forms.Padding(2);
            this.TpgListado.Size = new System.Drawing.Size(960, 531);
            this.TpgListado.TabIndex = 0;
            this.TpgListado.Text = "Listado";
            // 
            // BtnReportes
            // 
            this.BtnReportes.ActiveBorderThickness = 1;
            this.BtnReportes.ActiveCornerRadius = 20;
            this.BtnReportes.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnReportes.ActiveForecolor = System.Drawing.Color.White;
            this.BtnReportes.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnReportes.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnReportes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnReportes.BackgroundImage")));
            this.BtnReportes.ButtonText = "REPORTES";
            this.BtnReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnReportes.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnReportes.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnReportes.IdleBorderThickness = 1;
            this.BtnReportes.IdleCornerRadius = 20;
            this.BtnReportes.IdleFillColor = System.Drawing.Color.Black;
            this.BtnReportes.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnReportes.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnReportes.Location = new System.Drawing.Point(831, 9);
            this.BtnReportes.Margin = new System.Windows.Forms.Padding(4);
            this.BtnReportes.Name = "BtnReportes";
            this.BtnReportes.Size = new System.Drawing.Size(120, 57);
            this.BtnReportes.TabIndex = 27;
            this.BtnReportes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnReportes.Click += new System.EventHandler(this.BtnReportes_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.TxtTotalRegistros);
            this.groupBox3.Controls.Add(this.TxtTotalValores);
            this.groupBox3.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(637, 2);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(177, 110);
            this.groupBox3.TabIndex = 25;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Totales:";
            // 
            // TxtTotalRegistros
            // 
            this.TxtTotalRegistros.Enabled = false;
            this.TxtTotalRegistros.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtTotalRegistros.Location = new System.Drawing.Point(16, 49);
            this.TxtTotalRegistros.Margin = new System.Windows.Forms.Padding(2);
            this.TxtTotalRegistros.Name = "TxtTotalRegistros";
            this.TxtTotalRegistros.Size = new System.Drawing.Size(143, 23);
            this.TxtTotalRegistros.TabIndex = 25;
            this.TxtTotalRegistros.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // TxtTotalValores
            // 
            this.TxtTotalValores.Enabled = false;
            this.TxtTotalValores.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtTotalValores.Location = new System.Drawing.Point(16, 20);
            this.TxtTotalValores.Margin = new System.Windows.Forms.Padding(2);
            this.TxtTotalValores.Name = "TxtTotalValores";
            this.TxtTotalValores.Size = new System.Drawing.Size(143, 23);
            this.TxtTotalValores.TabIndex = 24;
            this.TxtTotalValores.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.DtpFiltroHasta);
            this.groupBox2.Controls.Add(this.LblFiltroHasta);
            this.groupBox2.Controls.Add(this.LblFiltroDesde);
            this.groupBox2.Controls.Add(this.DtpFiltroDesde);
            this.groupBox2.Controls.Add(this.BtnFiltroBuscar);
            this.groupBox2.Controls.Add(this.RbtBeneficiario);
            this.groupBox2.Controls.Add(this.RbtCedula);
            this.groupBox2.Controls.Add(this.RbtReferencia);
            this.groupBox2.Controls.Add(this.CmbFiltroCodigoCuentas);
            this.groupBox2.Controls.Add(this.TxtFiltroNombre);
            this.groupBox2.Controls.Add(this.LblFiltroCodigoCuentas);
            this.groupBox2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(9, 4);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(625, 109);
            this.groupBox2.TabIndex = 24;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filtros:";
            // 
            // DtpFiltroHasta
            // 
            this.DtpFiltroHasta.CustomFormat = "yyyy/MM/dd";
            this.DtpFiltroHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtpFiltroHasta.Location = new System.Drawing.Point(201, 18);
            this.DtpFiltroHasta.Margin = new System.Windows.Forms.Padding(2);
            this.DtpFiltroHasta.Name = "DtpFiltroHasta";
            this.DtpFiltroHasta.Size = new System.Drawing.Size(94, 22);
            this.DtpFiltroHasta.TabIndex = 18;
            this.DtpFiltroHasta.Value = new System.DateTime(2020, 3, 27, 0, 0, 0, 0);
            // 
            // LblFiltroHasta
            // 
            this.LblFiltroHasta.AutoSize = true;
            this.LblFiltroHasta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblFiltroHasta.Location = new System.Drawing.Point(155, 19);
            this.LblFiltroHasta.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFiltroHasta.Name = "LblFiltroHasta";
            this.LblFiltroHasta.Size = new System.Drawing.Size(45, 17);
            this.LblFiltroHasta.TabIndex = 17;
            this.LblFiltroHasta.Text = "Hasta:";
            // 
            // LblFiltroDesde
            // 
            this.LblFiltroDesde.AutoSize = true;
            this.LblFiltroDesde.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblFiltroDesde.Location = new System.Drawing.Point(4, 20);
            this.LblFiltroDesde.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFiltroDesde.Name = "LblFiltroDesde";
            this.LblFiltroDesde.Size = new System.Drawing.Size(49, 17);
            this.LblFiltroDesde.TabIndex = 16;
            this.LblFiltroDesde.Text = "Desde:";
            // 
            // DtpFiltroDesde
            // 
            this.DtpFiltroDesde.CustomFormat = "yyyy/MM/dd";
            this.DtpFiltroDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtpFiltroDesde.Location = new System.Drawing.Point(54, 18);
            this.DtpFiltroDesde.Margin = new System.Windows.Forms.Padding(2);
            this.DtpFiltroDesde.Name = "DtpFiltroDesde";
            this.DtpFiltroDesde.Size = new System.Drawing.Size(94, 22);
            this.DtpFiltroDesde.TabIndex = 15;
            this.DtpFiltroDesde.Value = new System.DateTime(2020, 3, 27, 0, 0, 0, 0);
            // 
            // RbtBeneficiario
            // 
            this.RbtBeneficiario.AutoSize = true;
            this.RbtBeneficiario.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.RbtBeneficiario.Location = new System.Drawing.Point(315, 17);
            this.RbtBeneficiario.Margin = new System.Windows.Forms.Padding(2);
            this.RbtBeneficiario.Name = "RbtBeneficiario";
            this.RbtBeneficiario.Size = new System.Drawing.Size(97, 21);
            this.RbtBeneficiario.TabIndex = 12;
            this.RbtBeneficiario.TabStop = true;
            this.RbtBeneficiario.Text = "Beneficiario";
            this.RbtBeneficiario.UseVisualStyleBackColor = true;
            // 
            // RbtCedula
            // 
            this.RbtCedula.AutoSize = true;
            this.RbtCedula.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.RbtCedula.Location = new System.Drawing.Point(431, 17);
            this.RbtCedula.Margin = new System.Windows.Forms.Padding(2);
            this.RbtCedula.Name = "RbtCedula";
            this.RbtCedula.Size = new System.Drawing.Size(69, 21);
            this.RbtCedula.TabIndex = 13;
            this.RbtCedula.TabStop = true;
            this.RbtCedula.Text = "Cédula";
            this.RbtCedula.UseVisualStyleBackColor = true;
            // 
            // RbtReferencia
            // 
            this.RbtReferencia.AutoSize = true;
            this.RbtReferencia.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.RbtReferencia.Location = new System.Drawing.Point(519, 17);
            this.RbtReferencia.Margin = new System.Windows.Forms.Padding(2);
            this.RbtReferencia.Name = "RbtReferencia";
            this.RbtReferencia.Size = new System.Drawing.Size(91, 21);
            this.RbtReferencia.TabIndex = 14;
            this.RbtReferencia.TabStop = true;
            this.RbtReferencia.Text = "Referencia";
            this.RbtReferencia.UseVisualStyleBackColor = true;
            // 
            // BtnFiltroBuscar
            // 
            this.BtnFiltroBuscar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnFiltroBuscar.Location = new System.Drawing.Point(518, 52);
            this.BtnFiltroBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnFiltroBuscar.Name = "BtnFiltroBuscar";
            this.BtnFiltroBuscar.Size = new System.Drawing.Size(93, 41);
            this.BtnFiltroBuscar.TabIndex = 3;
            this.BtnFiltroBuscar.Text = "Buscar...";
            this.BtnFiltroBuscar.UseVisualStyleBackColor = false;
            this.BtnFiltroBuscar.Click += new System.EventHandler(this.BtnFiltroBuscar_Click);
            // 
            // CmbFiltroCodigoCuentas
            // 
            this.CmbFiltroCodigoCuentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbFiltroCodigoCuentas.FormattingEnabled = true;
            this.CmbFiltroCodigoCuentas.Location = new System.Drawing.Point(8, 76);
            this.CmbFiltroCodigoCuentas.Margin = new System.Windows.Forms.Padding(2);
            this.CmbFiltroCodigoCuentas.Name = "CmbFiltroCodigoCuentas";
            this.CmbFiltroCodigoCuentas.Size = new System.Drawing.Size(492, 25);
            this.CmbFiltroCodigoCuentas.TabIndex = 2;
            // 
            // TxtFiltroNombre
            // 
            this.TxtFiltroNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtFiltroNombre.Location = new System.Drawing.Point(8, 48);
            this.TxtFiltroNombre.Margin = new System.Windows.Forms.Padding(2);
            this.TxtFiltroNombre.Name = "TxtFiltroNombre";
            this.TxtFiltroNombre.Size = new System.Drawing.Size(492, 23);
            this.TxtFiltroNombre.TabIndex = 1;
            this.TxtFiltroNombre.TextChanged += new System.EventHandler(this.TxtFiltroNombre_TextChanged);
            // 
            // LblFiltroCodigoCuentas
            // 
            this.LblFiltroCodigoCuentas.AutoSize = true;
            this.LblFiltroCodigoCuentas.Location = new System.Drawing.Point(163, 58);
            this.LblFiltroCodigoCuentas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFiltroCodigoCuentas.Name = "LblFiltroCodigoCuentas";
            this.LblFiltroCodigoCuentas.Size = new System.Drawing.Size(104, 17);
            this.LblFiltroCodigoCuentas.TabIndex = 1;
            this.LblFiltroCodigoCuentas.Text = "CodigoCuentas:";
            // 
            // DgvMovimientos
            // 
            this.DgvMovimientos.AllowUserToDeleteRows = false;
            this.DgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DgvMovimientos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DgvMovimientos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            this.DgvMovimientos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DgvMovimientos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.DgvMovimientos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvMovimientos.ColumnHeadersHeight = 30;
            this.DgvMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvMovimientos.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvMovimientos.EnableHeadersVisualStyles = false;
            this.DgvMovimientos.GridColor = System.Drawing.Color.SteelBlue;
            this.DgvMovimientos.Location = new System.Drawing.Point(9, 118);
            this.DgvMovimientos.Margin = new System.Windows.Forms.Padding(2);
            this.DgvMovimientos.Name = "DgvMovimientos";
            this.DgvMovimientos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.DgvMovimientos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DgvMovimientos.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.DgvMovimientos.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.DgvMovimientos.RowTemplate.Height = 24;
            this.DgvMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvMovimientos.Size = new System.Drawing.Size(945, 400);
            this.DgvMovimientos.TabIndex = 23;
            this.DgvMovimientos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvMovimientos_CellClick);
            // 
            // TpgMantenimiento
            // 
            this.TpgMantenimiento.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgMantenimiento.Controls.Add(this.BtnCancelar);
            this.TpgMantenimiento.Controls.Add(this.BtnGrabar);
            this.TpgMantenimiento.Controls.Add(this.BtnEliminar);
            this.TpgMantenimiento.Controls.Add(this.BtnModificar);
            this.TpgMantenimiento.Controls.Add(this.groupBox1);
            this.TpgMantenimiento.Location = new System.Drawing.Point(4, 34);
            this.TpgMantenimiento.Margin = new System.Windows.Forms.Padding(2);
            this.TpgMantenimiento.Name = "TpgMantenimiento";
            this.TpgMantenimiento.Padding = new System.Windows.Forms.Padding(2);
            this.TpgMantenimiento.Size = new System.Drawing.Size(960, 531);
            this.TpgMantenimiento.TabIndex = 1;
            this.TpgMantenimiento.Text = "Mantenimiento";
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.ActiveBorderThickness = 1;
            this.BtnCancelar.ActiveCornerRadius = 20;
            this.BtnCancelar.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnCancelar.ActiveForecolor = System.Drawing.Color.White;
            this.BtnCancelar.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnCancelar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnCancelar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnCancelar.BackgroundImage")));
            this.BtnCancelar.ButtonText = "CANCELAR";
            this.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCancelar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCancelar.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnCancelar.IdleBorderThickness = 1;
            this.BtnCancelar.IdleCornerRadius = 20;
            this.BtnCancelar.IdleFillColor = System.Drawing.Color.Black;
            this.BtnCancelar.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnCancelar.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnCancelar.Location = new System.Drawing.Point(423, 466);
            this.BtnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(120, 57);
            this.BtnCancelar.TabIndex = 31;
            this.BtnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // BtnGrabar
            // 
            this.BtnGrabar.ActiveBorderThickness = 1;
            this.BtnGrabar.ActiveCornerRadius = 20;
            this.BtnGrabar.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnGrabar.ActiveForecolor = System.Drawing.Color.White;
            this.BtnGrabar.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnGrabar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnGrabar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnGrabar.BackgroundImage")));
            this.BtnGrabar.ButtonText = "GRABAR";
            this.BtnGrabar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGrabar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGrabar.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnGrabar.IdleBorderThickness = 1;
            this.BtnGrabar.IdleCornerRadius = 20;
            this.BtnGrabar.IdleFillColor = System.Drawing.Color.Black;
            this.BtnGrabar.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnGrabar.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnGrabar.Location = new System.Drawing.Point(283, 466);
            this.BtnGrabar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnGrabar.Name = "BtnGrabar";
            this.BtnGrabar.Size = new System.Drawing.Size(120, 57);
            this.BtnGrabar.TabIndex = 30;
            this.BtnGrabar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnGrabar.Click += new System.EventHandler(this.BtnGrabar_Click);
            // 
            // BtnEliminar
            // 
            this.BtnEliminar.ActiveBorderThickness = 1;
            this.BtnEliminar.ActiveCornerRadius = 20;
            this.BtnEliminar.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnEliminar.ActiveForecolor = System.Drawing.Color.White;
            this.BtnEliminar.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnEliminar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnEliminar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnEliminar.BackgroundImage")));
            this.BtnEliminar.ButtonText = "ELIMINAR";
            this.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEliminar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEliminar.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnEliminar.IdleBorderThickness = 1;
            this.BtnEliminar.IdleCornerRadius = 20;
            this.BtnEliminar.IdleFillColor = System.Drawing.Color.Black;
            this.BtnEliminar.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnEliminar.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnEliminar.Location = new System.Drawing.Point(145, 466);
            this.BtnEliminar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(120, 57);
            this.BtnEliminar.TabIndex = 29;
            this.BtnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // BtnModificar
            // 
            this.BtnModificar.ActiveBorderThickness = 1;
            this.BtnModificar.ActiveCornerRadius = 20;
            this.BtnModificar.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnModificar.ActiveForecolor = System.Drawing.Color.White;
            this.BtnModificar.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnModificar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnModificar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnModificar.BackgroundImage")));
            this.BtnModificar.ButtonText = "MODIFICAR";
            this.BtnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnModificar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnModificar.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnModificar.IdleBorderThickness = 1;
            this.BtnModificar.IdleCornerRadius = 20;
            this.BtnModificar.IdleFillColor = System.Drawing.Color.Black;
            this.BtnModificar.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnModificar.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnModificar.Location = new System.Drawing.Point(6, 466);
            this.BtnModificar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnModificar.Name = "BtnModificar";
            this.BtnModificar.Size = new System.Drawing.Size(120, 57);
            this.BtnModificar.TabIndex = 28;
            this.BtnModificar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TxtCedula);
            this.groupBox1.Controls.Add(this.LblCedula);
            this.groupBox1.Controls.Add(this.TxtNroRefBco);
            this.groupBox1.Controls.Add(this.LblNroRefBco);
            this.groupBox1.Controls.Add(this.TxtId);
            this.groupBox1.Controls.Add(this.LblId);
            this.groupBox1.Controls.Add(this.TxtOrden);
            this.groupBox1.Controls.Add(this.LblOrden);
            this.groupBox1.Controls.Add(this.TxtEstado);
            this.groupBox1.Controls.Add(this.LblEstado);
            this.groupBox1.Controls.Add(this.TxtValor);
            this.groupBox1.Controls.Add(this.TxtDescripcion);
            this.groupBox1.Controls.Add(this.LblValor);
            this.groupBox1.Controls.Add(this.TxtBeneficiario);
            this.groupBox1.Controls.Add(this.LblBeneficiario);
            this.groupBox1.Controls.Add(this.LblDescripcion);
            this.groupBox1.Controls.Add(this.TxtBanco);
            this.groupBox1.Controls.Add(this.TxtCuenta);
            this.groupBox1.Controls.Add(this.LblCuenta);
            this.groupBox1.Controls.Add(this.TxtReferencia);
            this.groupBox1.Controls.Add(this.LblReferencia);
            this.groupBox1.Controls.Add(this.TxtFecha);
            this.groupBox1.Controls.Add(this.LblFecha);
            this.groupBox1.Controls.Add(this.CmbCodigoCuentas);
            this.groupBox1.Controls.Add(this.TxtCodigo);
            this.groupBox1.Controls.Add(this.LblCodigoCuentas);
            this.groupBox1.Controls.Add(this.LblBanco);
            this.groupBox1.Controls.Add(this.LblCodigo);
            this.groupBox1.Location = new System.Drawing.Point(5, 4);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(945, 456);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // TxtCedula
            // 
            this.TxtCedula.Enabled = false;
            this.TxtCedula.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCedula.Location = new System.Drawing.Point(143, 188);
            this.TxtCedula.Margin = new System.Windows.Forms.Padding(2);
            this.TxtCedula.Name = "TxtCedula";
            this.TxtCedula.Size = new System.Drawing.Size(152, 24);
            this.TxtCedula.TabIndex = 33;
            // 
            // LblCedula
            // 
            this.LblCedula.AutoSize = true;
            this.LblCedula.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCedula.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblCedula.Location = new System.Drawing.Point(82, 189);
            this.LblCedula.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblCedula.Name = "LblCedula";
            this.LblCedula.Size = new System.Drawing.Size(54, 17);
            this.LblCedula.TabIndex = 32;
            this.LblCedula.Text = "Cédula:";
            // 
            // TxtNroRefBco
            // 
            this.TxtNroRefBco.Enabled = false;
            this.TxtNroRefBco.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNroRefBco.Location = new System.Drawing.Point(143, 102);
            this.TxtNroRefBco.Margin = new System.Windows.Forms.Padding(2);
            this.TxtNroRefBco.Name = "TxtNroRefBco";
            this.TxtNroRefBco.Size = new System.Drawing.Size(187, 24);
            this.TxtNroRefBco.TabIndex = 31;
            // 
            // LblNroRefBco
            // 
            this.LblNroRefBco.AutoSize = true;
            this.LblNroRefBco.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNroRefBco.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblNroRefBco.Location = new System.Drawing.Point(12, 103);
            this.LblNroRefBco.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblNroRefBco.Name = "LblNroRefBco";
            this.LblNroRefBco.Size = new System.Drawing.Size(129, 17);
            this.LblNroRefBco.TabIndex = 30;
            this.LblNroRefBco.Text = "# Referencia Banco:";
            // 
            // TxtId
            // 
            this.TxtId.Enabled = false;
            this.TxtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtId.Location = new System.Drawing.Point(143, 15);
            this.TxtId.Margin = new System.Windows.Forms.Padding(2);
            this.TxtId.MaxLength = 10;
            this.TxtId.Name = "TxtId";
            this.TxtId.Size = new System.Drawing.Size(62, 24);
            this.TxtId.TabIndex = 29;
            // 
            // LblId
            // 
            this.LblId.AutoSize = true;
            this.LblId.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblId.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblId.Location = new System.Drawing.Point(112, 20);
            this.LblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblId.Name = "LblId";
            this.LblId.Size = new System.Drawing.Size(22, 17);
            this.LblId.TabIndex = 28;
            this.LblId.Text = "Id:";
            // 
            // TxtOrden
            // 
            this.TxtOrden.Enabled = false;
            this.TxtOrden.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtOrden.Location = new System.Drawing.Point(143, 273);
            this.TxtOrden.Margin = new System.Windows.Forms.Padding(2);
            this.TxtOrden.Name = "TxtOrden";
            this.TxtOrden.Size = new System.Drawing.Size(151, 24);
            this.TxtOrden.TabIndex = 27;
            // 
            // LblOrden
            // 
            this.LblOrden.AutoSize = true;
            this.LblOrden.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblOrden.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblOrden.Location = new System.Drawing.Point(74, 276);
            this.LblOrden.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblOrden.Name = "LblOrden";
            this.LblOrden.Size = new System.Drawing.Size(62, 17);
            this.LblOrden.TabIndex = 26;
            this.LblOrden.Text = "Orden Id:";
            // 
            // TxtEstado
            // 
            this.TxtEstado.Enabled = false;
            this.TxtEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtEstado.Location = new System.Drawing.Point(143, 244);
            this.TxtEstado.Margin = new System.Windows.Forms.Padding(2);
            this.TxtEstado.MaxLength = 10;
            this.TxtEstado.Name = "TxtEstado";
            this.TxtEstado.Size = new System.Drawing.Size(152, 24);
            this.TxtEstado.TabIndex = 25;
            // 
            // LblEstado
            // 
            this.LblEstado.AutoSize = true;
            this.LblEstado.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblEstado.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblEstado.Location = new System.Drawing.Point(86, 245);
            this.LblEstado.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblEstado.Name = "LblEstado";
            this.LblEstado.Size = new System.Drawing.Size(51, 17);
            this.LblEstado.TabIndex = 24;
            this.LblEstado.Text = "Estado:";
            // 
            // TxtValor
            // 
            this.TxtValor.Enabled = false;
            this.TxtValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtValor.Location = new System.Drawing.Point(143, 159);
            this.TxtValor.Margin = new System.Windows.Forms.Padding(2);
            this.TxtValor.Name = "TxtValor";
            this.TxtValor.Size = new System.Drawing.Size(152, 24);
            this.TxtValor.TabIndex = 23;
            this.TxtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // TxtDescripcion
            // 
            this.TxtDescripcion.Enabled = false;
            this.TxtDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtDescripcion.Location = new System.Drawing.Point(142, 394);
            this.TxtDescripcion.Margin = new System.Windows.Forms.Padding(2);
            this.TxtDescripcion.MaxLength = 120;
            this.TxtDescripcion.Multiline = true;
            this.TxtDescripcion.Name = "TxtDescripcion";
            this.TxtDescripcion.Size = new System.Drawing.Size(755, 42);
            this.TxtDescripcion.TabIndex = 7;
            this.TxtDescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtDescripcion_KeyPress);
            // 
            // LblValor
            // 
            this.LblValor.AutoSize = true;
            this.LblValor.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblValor.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblValor.Location = new System.Drawing.Point(94, 160);
            this.LblValor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblValor.Name = "LblValor";
            this.LblValor.Size = new System.Drawing.Size(43, 17);
            this.LblValor.TabIndex = 22;
            this.LblValor.Text = "Valor:";
            // 
            // TxtBeneficiario
            // 
            this.TxtBeneficiario.Enabled = false;
            this.TxtBeneficiario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBeneficiario.Location = new System.Drawing.Point(142, 336);
            this.TxtBeneficiario.Margin = new System.Windows.Forms.Padding(2);
            this.TxtBeneficiario.Name = "TxtBeneficiario";
            this.TxtBeneficiario.Size = new System.Drawing.Size(446, 23);
            this.TxtBeneficiario.TabIndex = 21;
            // 
            // LblBeneficiario
            // 
            this.LblBeneficiario.AutoSize = true;
            this.LblBeneficiario.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblBeneficiario.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblBeneficiario.Location = new System.Drawing.Point(58, 336);
            this.LblBeneficiario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblBeneficiario.Name = "LblBeneficiario";
            this.LblBeneficiario.Size = new System.Drawing.Size(82, 17);
            this.LblBeneficiario.TabIndex = 20;
            this.LblBeneficiario.Text = "Beneficiario:";
            // 
            // LblDescripcion
            // 
            this.LblDescripcion.AutoSize = true;
            this.LblDescripcion.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblDescripcion.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblDescripcion.Location = new System.Drawing.Point(58, 395);
            this.LblDescripcion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblDescripcion.Name = "LblDescripcion";
            this.LblDescripcion.Size = new System.Drawing.Size(82, 17);
            this.LblDescripcion.TabIndex = 19;
            this.LblDescripcion.Text = "Descripcion:";
            // 
            // TxtBanco
            // 
            this.TxtBanco.Enabled = false;
            this.TxtBanco.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBanco.Location = new System.Drawing.Point(143, 217);
            this.TxtBanco.Margin = new System.Windows.Forms.Padding(2);
            this.TxtBanco.Name = "TxtBanco";
            this.TxtBanco.Size = new System.Drawing.Size(283, 23);
            this.TxtBanco.TabIndex = 18;
            // 
            // TxtCuenta
            // 
            this.TxtCuenta.Enabled = false;
            this.TxtCuenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCuenta.Location = new System.Drawing.Point(143, 74);
            this.TxtCuenta.Margin = new System.Windows.Forms.Padding(2);
            this.TxtCuenta.Name = "TxtCuenta";
            this.TxtCuenta.Size = new System.Drawing.Size(187, 24);
            this.TxtCuenta.TabIndex = 17;
            // 
            // LblCuenta
            // 
            this.LblCuenta.AutoSize = true;
            this.LblCuenta.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCuenta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblCuenta.Location = new System.Drawing.Point(82, 73);
            this.LblCuenta.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblCuenta.Name = "LblCuenta";
            this.LblCuenta.Size = new System.Drawing.Size(55, 17);
            this.LblCuenta.TabIndex = 16;
            this.LblCuenta.Text = "Cuenta:";
            // 
            // TxtReferencia
            // 
            this.TxtReferencia.Enabled = false;
            this.TxtReferencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtReferencia.Location = new System.Drawing.Point(142, 365);
            this.TxtReferencia.Margin = new System.Windows.Forms.Padding(2);
            this.TxtReferencia.MaxLength = 50;
            this.TxtReferencia.Multiline = true;
            this.TxtReferencia.Name = "TxtReferencia";
            this.TxtReferencia.Size = new System.Drawing.Size(754, 23);
            this.TxtReferencia.TabIndex = 8;
            this.TxtReferencia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtReferencia_KeyPress);
            // 
            // LblReferencia
            // 
            this.LblReferencia.AutoSize = true;
            this.LblReferencia.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblReferencia.Location = new System.Drawing.Point(62, 367);
            this.LblReferencia.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblReferencia.Name = "LblReferencia";
            this.LblReferencia.Size = new System.Drawing.Size(76, 17);
            this.LblReferencia.TabIndex = 15;
            this.LblReferencia.Text = "Referencia:";
            // 
            // TxtFecha
            // 
            this.TxtFecha.Enabled = false;
            this.TxtFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtFecha.Location = new System.Drawing.Point(143, 131);
            this.TxtFecha.Margin = new System.Windows.Forms.Padding(2);
            this.TxtFecha.Name = "TxtFecha";
            this.TxtFecha.Size = new System.Drawing.Size(152, 24);
            this.TxtFecha.TabIndex = 5;
            // 
            // LblFecha
            // 
            this.LblFecha.AutoSize = true;
            this.LblFecha.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFecha.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblFecha.Location = new System.Drawing.Point(88, 133);
            this.LblFecha.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFecha.Name = "LblFecha";
            this.LblFecha.Size = new System.Drawing.Size(48, 17);
            this.LblFecha.TabIndex = 13;
            this.LblFecha.Text = "Fecha:";
            // 
            // CmbCodigoCuentas
            // 
            this.CmbCodigoCuentas.Enabled = false;
            this.CmbCodigoCuentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbCodigoCuentas.FormattingEnabled = true;
            this.CmbCodigoCuentas.Location = new System.Drawing.Point(143, 302);
            this.CmbCodigoCuentas.Margin = new System.Windows.Forms.Padding(2);
            this.CmbCodigoCuentas.Name = "CmbCodigoCuentas";
            this.CmbCodigoCuentas.Size = new System.Drawing.Size(283, 25);
            this.CmbCodigoCuentas.TabIndex = 6;
            // 
            // TxtCodigo
            // 
            this.TxtCodigo.Enabled = false;
            this.TxtCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCodigo.Location = new System.Drawing.Point(143, 44);
            this.TxtCodigo.Margin = new System.Windows.Forms.Padding(2);
            this.TxtCodigo.MaxLength = 10;
            this.TxtCodigo.Name = "TxtCodigo";
            this.TxtCodigo.Size = new System.Drawing.Size(73, 24);
            this.TxtCodigo.TabIndex = 4;
            // 
            // LblCodigoCuentas
            // 
            this.LblCodigoCuentas.AutoSize = true;
            this.LblCodigoCuentas.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCodigoCuentas.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblCodigoCuentas.Location = new System.Drawing.Point(33, 305);
            this.LblCodigoCuentas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblCodigoCuentas.Name = "LblCodigoCuentas";
            this.LblCodigoCuentas.Size = new System.Drawing.Size(107, 17);
            this.LblCodigoCuentas.TabIndex = 2;
            this.LblCodigoCuentas.Text = "Codigo Cuentas:";
            // 
            // LblBanco
            // 
            this.LblBanco.AutoSize = true;
            this.LblBanco.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblBanco.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblBanco.Location = new System.Drawing.Point(87, 219);
            this.LblBanco.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblBanco.Name = "LblBanco";
            this.LblBanco.Size = new System.Drawing.Size(49, 17);
            this.LblBanco.TabIndex = 1;
            this.LblBanco.Text = "Banco:";
            // 
            // LblCodigo
            // 
            this.LblCodigo.AutoSize = true;
            this.LblCodigo.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCodigo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblCodigo.Location = new System.Drawing.Point(82, 46);
            this.LblCodigo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblCodigo.Name = "LblCodigo";
            this.LblCodigo.Size = new System.Drawing.Size(55, 17);
            this.LblCodigo.TabIndex = 0;
            this.LblCodigo.Text = "Codigo:";
            // 
            // FrmMantenimientoMovimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(984, 586);
            this.Controls.Add(this.tabControl1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmMantenimientoMovimientos";
            this.Text = "Mantenimiento de Movimientos Bancarios-Pagos";
            this.Load += new System.EventHandler(this.FrmMantenimientoMovimientos_Load);
            this.tabControl1.ResumeLayout(false);
            this.TpgListado.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvMovimientos)).EndInit();
            this.TpgMantenimiento.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage TpgListado;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox TxtTotalRegistros;
        private System.Windows.Forms.TextBox TxtTotalValores;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker DtpFiltroHasta;
        private System.Windows.Forms.Label LblFiltroHasta;
        private System.Windows.Forms.Label LblFiltroDesde;
        private System.Windows.Forms.DateTimePicker DtpFiltroDesde;
        private System.Windows.Forms.RadioButton RbtBeneficiario;
        private System.Windows.Forms.RadioButton RbtCedula;
        private System.Windows.Forms.RadioButton RbtReferencia;
        private System.Windows.Forms.Button BtnFiltroBuscar;
        private System.Windows.Forms.ComboBox CmbFiltroCodigoCuentas;
        private System.Windows.Forms.TextBox TxtFiltroNombre;
        private System.Windows.Forms.Label LblFiltroCodigoCuentas;
        private System.Windows.Forms.DataGridView DgvMovimientos;
        private System.Windows.Forms.TabPage TpgMantenimiento;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TxtCedula;
        private System.Windows.Forms.Label LblCedula;
        private System.Windows.Forms.TextBox TxtNroRefBco;
        private System.Windows.Forms.Label LblNroRefBco;
        private System.Windows.Forms.TextBox TxtId;
        private System.Windows.Forms.Label LblId;
        private System.Windows.Forms.TextBox TxtOrden;
        private System.Windows.Forms.Label LblOrden;
        private System.Windows.Forms.TextBox TxtEstado;
        private System.Windows.Forms.Label LblEstado;
        private System.Windows.Forms.TextBox TxtValor;
        private System.Windows.Forms.TextBox TxtDescripcion;
        private System.Windows.Forms.Label LblValor;
        private System.Windows.Forms.TextBox TxtBeneficiario;
        private System.Windows.Forms.Label LblBeneficiario;
        private System.Windows.Forms.Label LblDescripcion;
        private System.Windows.Forms.TextBox TxtBanco;
        private System.Windows.Forms.TextBox TxtCuenta;
        private System.Windows.Forms.Label LblCuenta;
        private System.Windows.Forms.TextBox TxtReferencia;
        private System.Windows.Forms.Label LblReferencia;
        private System.Windows.Forms.TextBox TxtFecha;
        private System.Windows.Forms.Label LblFecha;
        private System.Windows.Forms.ComboBox CmbCodigoCuentas;
        private System.Windows.Forms.TextBox TxtCodigo;
        private System.Windows.Forms.Label LblCodigoCuentas;
        private System.Windows.Forms.Label LblBanco;
        private System.Windows.Forms.Label LblCodigo;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnReportes;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnCancelar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnGrabar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnEliminar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnModificar;
    }
}