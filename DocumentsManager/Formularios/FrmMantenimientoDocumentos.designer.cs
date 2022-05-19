namespace DocumentsManager.Formularios
{
    partial class FrmMantenimientoDocumentos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMantenimientoDocumentos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.TpgListado = new System.Windows.Forms.TabPage();
            this.TvwNodosCarpetas = new System.Windows.Forms.TreeView();
            this.BtnReportes = new Bunifu.Framework.UI.BunifuThinButton2();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.BtnFiltroBuscar = new System.Windows.Forms.Button();
            this.TxtFiltroNombre = new System.Windows.Forms.TextBox();
            this.LblFiltroNombre = new System.Windows.Forms.Label();
            this.DgvDocumentos = new System.Windows.Forms.DataGridView();
            this.TpgMantenimiento = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BtnCancelar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.TxtExtencion = new System.Windows.Forms.TextBox();
            this.BtnGrabar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.LblExtencion = new System.Windows.Forms.Label();
            this.BtnEliminar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.TvwCarpetas = new System.Windows.Forms.TreeView();
            this.BtnModificar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.LblReferencia = new System.Windows.Forms.Label();
            this.BtnNuevo = new Bunifu.Framework.UI.BunifuThinButton2();
            this.TxtReferencia = new System.Windows.Forms.TextBox();
            this.CmbEstado = new System.Windows.Forms.ComboBox();
            this.LblEstado = new System.Windows.Forms.Label();
            this.LblFechaDocumento = new System.Windows.Forms.Label();
            this.DtpFechaDocumento = new System.Windows.Forms.DateTimePicker();
            this.TxtUbicacionFisica = new System.Windows.Forms.TextBox();
            this.LblUbicacionFisica = new System.Windows.Forms.Label();
            this.TxtArchivo = new System.Windows.Forms.TextBox();
            this.LblArchivo = new System.Windows.Forms.Label();
            this.TxtNombre = new System.Windows.Forms.TextBox();
            this.TxtId = new System.Windows.Forms.TextBox();
            this.LblCarpeta = new System.Windows.Forms.Label();
            this.LblNombre = new System.Windows.Forms.Label();
            this.LblId = new System.Windows.Forms.Label();
            this.TpgCargaMasiva = new System.Windows.Forms.TabPage();
            this.LblListaDeArchivos = new System.Windows.Forms.Label();
            this.TvwCarpetasMasivo = new System.Windows.Forms.TreeView();
            this.LblMasivoCarpeta = new System.Windows.Forms.Label();
            this.BtnSubirBdd = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnCargar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.LblTotalArchivos = new System.Windows.Forms.Label();
            this.LbxListaArchivos = new System.Windows.Forms.ListBox();
            this.clsDatosDocumentosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tabControl1.SuspendLayout();
            this.TpgListado.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDocumentos)).BeginInit();
            this.TpgMantenimiento.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.TpgCargaMasiva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clsDatosDocumentosBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.TpgListado);
            this.tabControl1.Controls.Add(this.TpgMantenimiento);
            this.tabControl1.Controls.Add(this.TpgCargaMasiva);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.ItemSize = new System.Drawing.Size(56, 30);
            this.tabControl1.Location = new System.Drawing.Point(8, 12);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1260, 695);
            this.tabControl1.TabIndex = 5;
            // 
            // TpgListado
            // 
            this.TpgListado.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgListado.Controls.Add(this.TvwNodosCarpetas);
            this.TpgListado.Controls.Add(this.BtnReportes);
            this.TpgListado.Controls.Add(this.groupBox2);
            this.TpgListado.Controls.Add(this.DgvDocumentos);
            this.TpgListado.Location = new System.Drawing.Point(4, 34);
            this.TpgListado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TpgListado.Name = "TpgListado";
            this.TpgListado.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TpgListado.Size = new System.Drawing.Size(1252, 657);
            this.TpgListado.TabIndex = 0;
            this.TpgListado.Text = "Listado";
            // 
            // TvwNodosCarpetas
            // 
            this.TvwNodosCarpetas.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwNodosCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwNodosCarpetas.Location = new System.Drawing.Point(11, 73);
            this.TvwNodosCarpetas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TvwNodosCarpetas.Name = "TvwNodosCarpetas";
            this.TvwNodosCarpetas.Size = new System.Drawing.Size(439, 568);
            this.TvwNodosCarpetas.TabIndex = 28;
            this.TvwNodosCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwNodosCarpetas_AfterSelect);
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
            this.BtnReportes.Location = new System.Drawing.Point(1064, 5);
            this.BtnReportes.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnReportes.Name = "BtnReportes";
            this.BtnReportes.Size = new System.Drawing.Size(160, 64);
            this.BtnReportes.TabIndex = 26;
            this.BtnReportes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnReportes.Click += new System.EventHandler(this.BtnReportes_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.BtnFiltroBuscar);
            this.groupBox2.Controls.Add(this.TxtFiltroNombre);
            this.groupBox2.Controls.Add(this.LblFiltroNombre);
            this.groupBox2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(11, 5);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(848, 55);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filtro:";
            // 
            // BtnFiltroBuscar
            // 
            this.BtnFiltroBuscar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnFiltroBuscar.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnFiltroBuscar.Location = new System.Drawing.Point(711, 10);
            this.BtnFiltroBuscar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BtnFiltroBuscar.Name = "BtnFiltroBuscar";
            this.BtnFiltroBuscar.Size = new System.Drawing.Size(120, 42);
            this.BtnFiltroBuscar.TabIndex = 3;
            this.BtnFiltroBuscar.Text = "Buscar...";
            this.BtnFiltroBuscar.UseVisualStyleBackColor = false;
            this.BtnFiltroBuscar.Click += new System.EventHandler(this.BtnFiltroBuscar_Click);
            // 
            // TxtFiltroNombre
            // 
            this.TxtFiltroNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtFiltroNombre.Location = new System.Drawing.Point(84, 17);
            this.TxtFiltroNombre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtFiltroNombre.Name = "TxtFiltroNombre";
            this.TxtFiltroNombre.Size = new System.Drawing.Size(607, 27);
            this.TxtFiltroNombre.TabIndex = 1;
            // 
            // LblFiltroNombre
            // 
            this.LblFiltroNombre.AutoSize = true;
            this.LblFiltroNombre.Location = new System.Drawing.Point(7, 22);
            this.LblFiltroNombre.Name = "LblFiltroNombre";
            this.LblFiltroNombre.Size = new System.Drawing.Size(72, 20);
            this.LblFiltroNombre.TabIndex = 0;
            this.LblFiltroNombre.Text = "Nombre:";
            // 
            // DgvDocumentos
            // 
            this.DgvDocumentos.AllowUserToDeleteRows = false;
            this.DgvDocumentos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DgvDocumentos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DgvDocumentos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            this.DgvDocumentos.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DgvDocumentos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.DgvDocumentos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvDocumentos.ColumnHeadersHeight = 30;
            this.DgvDocumentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvDocumentos.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvDocumentos.EnableHeadersVisualStyles = false;
            this.DgvDocumentos.GridColor = System.Drawing.Color.SteelBlue;
            this.DgvDocumentos.Location = new System.Drawing.Point(455, 73);
            this.DgvDocumentos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DgvDocumentos.Name = "DgvDocumentos";
            this.DgvDocumentos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.DgvDocumentos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DgvDocumentos.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.DgvDocumentos.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.DgvDocumentos.RowTemplate.Height = 24;
            this.DgvDocumentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvDocumentos.Size = new System.Drawing.Size(789, 569);
            this.DgvDocumentos.TabIndex = 5;
            this.DgvDocumentos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDocumentos_CellClick);
            // 
            // TpgMantenimiento
            // 
            this.TpgMantenimiento.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgMantenimiento.Controls.Add(this.groupBox1);
            this.TpgMantenimiento.Location = new System.Drawing.Point(4, 34);
            this.TpgMantenimiento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TpgMantenimiento.Name = "TpgMantenimiento";
            this.TpgMantenimiento.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TpgMantenimiento.Size = new System.Drawing.Size(1252, 657);
            this.TpgMantenimiento.TabIndex = 1;
            this.TpgMantenimiento.Text = "Mantenimiento";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtnCancelar);
            this.groupBox1.Controls.Add(this.TxtExtencion);
            this.groupBox1.Controls.Add(this.BtnGrabar);
            this.groupBox1.Controls.Add(this.LblExtencion);
            this.groupBox1.Controls.Add(this.BtnEliminar);
            this.groupBox1.Controls.Add(this.TvwCarpetas);
            this.groupBox1.Controls.Add(this.BtnModificar);
            this.groupBox1.Controls.Add(this.LblReferencia);
            this.groupBox1.Controls.Add(this.BtnNuevo);
            this.groupBox1.Controls.Add(this.TxtReferencia);
            this.groupBox1.Controls.Add(this.CmbEstado);
            this.groupBox1.Controls.Add(this.LblEstado);
            this.groupBox1.Controls.Add(this.LblFechaDocumento);
            this.groupBox1.Controls.Add(this.DtpFechaDocumento);
            this.groupBox1.Controls.Add(this.TxtUbicacionFisica);
            this.groupBox1.Controls.Add(this.LblUbicacionFisica);
            this.groupBox1.Controls.Add(this.TxtArchivo);
            this.groupBox1.Controls.Add(this.LblArchivo);
            this.groupBox1.Controls.Add(this.TxtNombre);
            this.groupBox1.Controls.Add(this.TxtId);
            this.groupBox1.Controls.Add(this.LblCarpeta);
            this.groupBox1.Controls.Add(this.LblNombre);
            this.groupBox1.Controls.Add(this.LblId);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(9, 5);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(1229, 639);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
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
            this.BtnCancelar.Location = new System.Drawing.Point(13, 553);
            this.BtnCancelar.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(160, 70);
            this.BtnCancelar.TabIndex = 18;
            this.BtnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // TxtExtencion
            // 
            this.TxtExtencion.Enabled = false;
            this.TxtExtencion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtExtencion.Location = new System.Drawing.Point(171, 165);
            this.TxtExtencion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtExtencion.Name = "TxtExtencion";
            this.TxtExtencion.Size = new System.Drawing.Size(135, 28);
            this.TxtExtencion.TabIndex = 31;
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
            this.BtnGrabar.Location = new System.Drawing.Point(13, 485);
            this.BtnGrabar.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnGrabar.Name = "BtnGrabar";
            this.BtnGrabar.Size = new System.Drawing.Size(160, 70);
            this.BtnGrabar.TabIndex = 17;
            this.BtnGrabar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnGrabar.Click += new System.EventHandler(this.BtnGrabar_Click);
            // 
            // LblExtencion
            // 
            this.LblExtencion.AutoSize = true;
            this.LblExtencion.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblExtencion.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblExtencion.Location = new System.Drawing.Point(61, 167);
            this.LblExtencion.Name = "LblExtencion";
            this.LblExtencion.Size = new System.Drawing.Size(84, 20);
            this.LblExtencion.TabIndex = 30;
            this.LblExtencion.Text = "Extención:";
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
            this.BtnEliminar.Location = new System.Drawing.Point(13, 416);
            this.BtnEliminar.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(160, 70);
            this.BtnEliminar.TabIndex = 16;
            this.BtnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // TvwCarpetas
            // 
            this.TvwCarpetas.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwCarpetas.Location = new System.Drawing.Point(429, 242);
            this.TvwCarpetas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TvwCarpetas.Name = "TvwCarpetas";
            this.TvwCarpetas.Size = new System.Drawing.Size(673, 379);
            this.TvwCarpetas.TabIndex = 29;
            this.TvwCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwCarpetas_AfterSelect);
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
            this.BtnModificar.Location = new System.Drawing.Point(13, 346);
            this.BtnModificar.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnModificar.Name = "BtnModificar";
            this.BtnModificar.Size = new System.Drawing.Size(160, 70);
            this.BtnModificar.TabIndex = 15;
            this.BtnModificar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // LblReferencia
            // 
            this.LblReferencia.AutoSize = true;
            this.LblReferencia.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblReferencia.Location = new System.Drawing.Point(327, 122);
            this.LblReferencia.Name = "LblReferencia";
            this.LblReferencia.Size = new System.Drawing.Size(94, 20);
            this.LblReferencia.TabIndex = 28;
            this.LblReferencia.Text = "Referencia:";
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.ActiveBorderThickness = 1;
            this.BtnNuevo.ActiveCornerRadius = 20;
            this.BtnNuevo.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnNuevo.ActiveForecolor = System.Drawing.Color.White;
            this.BtnNuevo.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnNuevo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnNuevo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnNuevo.BackgroundImage")));
            this.BtnNuevo.ButtonText = "NUEVO";
            this.BtnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnNuevo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnNuevo.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnNuevo.IdleBorderThickness = 1;
            this.BtnNuevo.IdleCornerRadius = 20;
            this.BtnNuevo.IdleFillColor = System.Drawing.Color.Black;
            this.BtnNuevo.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnNuevo.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnNuevo.Location = new System.Drawing.Point(13, 277);
            this.BtnNuevo.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(160, 70);
            this.BtnNuevo.TabIndex = 14;
            this.BtnNuevo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // TxtReferencia
            // 
            this.TxtReferencia.Enabled = false;
            this.TxtReferencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtReferencia.Location = new System.Drawing.Point(429, 119);
            this.TxtReferencia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtReferencia.MaxLength = 100;
            this.TxtReferencia.Multiline = true;
            this.TxtReferencia.Name = "TxtReferencia";
            this.TxtReferencia.Size = new System.Drawing.Size(673, 74);
            this.TxtReferencia.TabIndex = 27;
            // 
            // CmbEstado
            // 
            this.CmbEstado.Enabled = false;
            this.CmbEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbEstado.FormattingEnabled = true;
            this.CmbEstado.Items.AddRange(new object[] {
            "ACTIVO",
            "INACTIVO"});
            this.CmbEstado.Location = new System.Drawing.Point(171, 129);
            this.CmbEstado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CmbEstado.Name = "CmbEstado";
            this.CmbEstado.Size = new System.Drawing.Size(135, 28);
            this.CmbEstado.TabIndex = 5;
            // 
            // LblEstado
            // 
            this.LblEstado.AutoSize = true;
            this.LblEstado.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblEstado.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblEstado.Location = new System.Drawing.Point(84, 132);
            this.LblEstado.Name = "LblEstado";
            this.LblEstado.Size = new System.Drawing.Size(62, 20);
            this.LblEstado.TabIndex = 26;
            this.LblEstado.Text = "Estado:";
            // 
            // LblFechaDocumento
            // 
            this.LblFechaDocumento.AutoSize = true;
            this.LblFechaDocumento.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFechaDocumento.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblFechaDocumento.Location = new System.Drawing.Point(11, 62);
            this.LblFechaDocumento.Name = "LblFechaDocumento";
            this.LblFechaDocumento.Size = new System.Drawing.Size(150, 20);
            this.LblFechaDocumento.TabIndex = 25;
            this.LblFechaDocumento.Text = "Fecha Documento:";
            // 
            // DtpFechaDocumento
            // 
            this.DtpFechaDocumento.CustomFormat = "yyyy/MM/dd";
            this.DtpFechaDocumento.Enabled = false;
            this.DtpFechaDocumento.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DtpFechaDocumento.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtpFechaDocumento.Location = new System.Drawing.Point(171, 58);
            this.DtpFechaDocumento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DtpFechaDocumento.Name = "DtpFechaDocumento";
            this.DtpFechaDocumento.Size = new System.Drawing.Size(135, 27);
            this.DtpFechaDocumento.TabIndex = 4;
            this.DtpFechaDocumento.Value = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            // 
            // TxtUbicacionFisica
            // 
            this.TxtUbicacionFisica.Enabled = false;
            this.TxtUbicacionFisica.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtUbicacionFisica.Location = new System.Drawing.Point(171, 202);
            this.TxtUbicacionFisica.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtUbicacionFisica.MaxLength = 100;
            this.TxtUbicacionFisica.Multiline = true;
            this.TxtUbicacionFisica.Name = "TxtUbicacionFisica";
            this.TxtUbicacionFisica.Size = new System.Drawing.Size(935, 25);
            this.TxtUbicacionFisica.TabIndex = 8;
            this.TxtUbicacionFisica.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtUbicacionFisica_KeyPress);
            // 
            // LblUbicacionFisica
            // 
            this.LblUbicacionFisica.AutoSize = true;
            this.LblUbicacionFisica.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUbicacionFisica.Location = new System.Drawing.Point(29, 207);
            this.LblUbicacionFisica.Name = "LblUbicacionFisica";
            this.LblUbicacionFisica.Size = new System.Drawing.Size(132, 20);
            this.LblUbicacionFisica.TabIndex = 15;
            this.LblUbicacionFisica.Text = "Ubicación Fisica:";
            // 
            // TxtArchivo
            // 
            this.TxtArchivo.Enabled = false;
            this.TxtArchivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtArchivo.Location = new System.Drawing.Point(171, 94);
            this.TxtArchivo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtArchivo.Name = "TxtArchivo";
            this.TxtArchivo.Size = new System.Drawing.Size(135, 28);
            this.TxtArchivo.TabIndex = 0;
            // 
            // LblArchivo
            // 
            this.LblArchivo.AutoSize = true;
            this.LblArchivo.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblArchivo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblArchivo.Location = new System.Drawing.Point(91, 94);
            this.LblArchivo.Name = "LblArchivo";
            this.LblArchivo.Size = new System.Drawing.Size(71, 20);
            this.LblArchivo.TabIndex = 13;
            this.LblArchivo.Text = "Archivo:";
            // 
            // TxtNombre
            // 
            this.TxtNombre.Enabled = false;
            this.TxtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNombre.Location = new System.Drawing.Point(429, 23);
            this.TxtNombre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtNombre.MaxLength = 300;
            this.TxtNombre.Multiline = true;
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(673, 86);
            this.TxtNombre.TabIndex = 7;
            this.TxtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtNombre_KeyPress);
            // 
            // TxtId
            // 
            this.TxtId.Enabled = false;
            this.TxtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtId.Location = new System.Drawing.Point(171, 23);
            this.TxtId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TxtId.MaxLength = 10;
            this.TxtId.Name = "TxtId";
            this.TxtId.Size = new System.Drawing.Size(136, 28);
            this.TxtId.TabIndex = 0;
            // 
            // LblCarpeta
            // 
            this.LblCarpeta.AutoSize = true;
            this.LblCarpeta.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCarpeta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblCarpeta.Location = new System.Drawing.Point(344, 235);
            this.LblCarpeta.Name = "LblCarpeta";
            this.LblCarpeta.Size = new System.Drawing.Size(75, 20);
            this.LblCarpeta.TabIndex = 2;
            this.LblCarpeta.Text = "Carpeta:";
            // 
            // LblNombre
            // 
            this.LblNombre.AutoSize = true;
            this.LblNombre.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNombre.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblNombre.Location = new System.Drawing.Point(349, 28);
            this.LblNombre.Name = "LblNombre";
            this.LblNombre.Size = new System.Drawing.Size(72, 20);
            this.LblNombre.TabIndex = 1;
            this.LblNombre.Text = "Nombre:";
            // 
            // LblId
            // 
            this.LblId.AutoSize = true;
            this.LblId.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblId.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblId.Location = new System.Drawing.Point(133, 28);
            this.LblId.Name = "LblId";
            this.LblId.Size = new System.Drawing.Size(28, 20);
            this.LblId.TabIndex = 0;
            this.LblId.Text = "Id:";
            // 
            // TpgCargaMasiva
            // 
            this.TpgCargaMasiva.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgCargaMasiva.Controls.Add(this.LblListaDeArchivos);
            this.TpgCargaMasiva.Controls.Add(this.TvwCarpetasMasivo);
            this.TpgCargaMasiva.Controls.Add(this.LblMasivoCarpeta);
            this.TpgCargaMasiva.Controls.Add(this.BtnSubirBdd);
            this.TpgCargaMasiva.Controls.Add(this.BtnCargar);
            this.TpgCargaMasiva.Controls.Add(this.LblTotalArchivos);
            this.TpgCargaMasiva.Controls.Add(this.LbxListaArchivos);
            this.TpgCargaMasiva.Location = new System.Drawing.Point(4, 34);
            this.TpgCargaMasiva.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TpgCargaMasiva.Name = "TpgCargaMasiva";
            this.TpgCargaMasiva.Size = new System.Drawing.Size(1252, 657);
            this.TpgCargaMasiva.TabIndex = 2;
            this.TpgCargaMasiva.Text = "─┘";
            // 
            // LblListaDeArchivos
            // 
            this.LblListaDeArchivos.AutoSize = true;
            this.LblListaDeArchivos.Location = new System.Drawing.Point(604, 7);
            this.LblListaDeArchivos.Name = "LblListaDeArchivos";
            this.LblListaDeArchivos.Size = new System.Drawing.Size(250, 20);
            this.LblListaDeArchivos.TabIndex = 31;
            this.LblListaDeArchivos.Text = "Lista de Archivos para la Carga:";
            // 
            // TvwCarpetasMasivo
            // 
            this.TvwCarpetasMasivo.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwCarpetasMasivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwCarpetasMasivo.Location = new System.Drawing.Point(24, 36);
            this.TvwCarpetasMasivo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TvwCarpetasMasivo.Name = "TvwCarpetasMasivo";
            this.TvwCarpetasMasivo.Size = new System.Drawing.Size(505, 530);
            this.TvwCarpetasMasivo.TabIndex = 30;
            this.TvwCarpetasMasivo.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwCarpetasMasivo_AfterSelect);
            // 
            // LblMasivoCarpeta
            // 
            this.LblMasivoCarpeta.AutoSize = true;
            this.LblMasivoCarpeta.Location = new System.Drawing.Point(20, 7);
            this.LblMasivoCarpeta.Name = "LblMasivoCarpeta";
            this.LblMasivoCarpeta.Size = new System.Drawing.Size(247, 20);
            this.LblMasivoCarpeta.TabIndex = 21;
            this.LblMasivoCarpeta.Text = "Carpeta Destino o Relacionada:";
            // 
            // BtnSubirBdd
            // 
            this.BtnSubirBdd.ActiveBorderThickness = 1;
            this.BtnSubirBdd.ActiveCornerRadius = 20;
            this.BtnSubirBdd.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnSubirBdd.ActiveForecolor = System.Drawing.Color.White;
            this.BtnSubirBdd.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnSubirBdd.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnSubirBdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnSubirBdd.BackgroundImage")));
            this.BtnSubirBdd.ButtonText = "SUBIR - BDD";
            this.BtnSubirBdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSubirBdd.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSubirBdd.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnSubirBdd.IdleBorderThickness = 1;
            this.BtnSubirBdd.IdleCornerRadius = 20;
            this.BtnSubirBdd.IdleFillColor = System.Drawing.Color.Black;
            this.BtnSubirBdd.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnSubirBdd.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnSubirBdd.Location = new System.Drawing.Point(205, 574);
            this.BtnSubirBdd.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnSubirBdd.Name = "BtnSubirBdd";
            this.BtnSubirBdd.Size = new System.Drawing.Size(160, 70);
            this.BtnSubirBdd.TabIndex = 20;
            this.BtnSubirBdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnSubirBdd.Visible = false;
            this.BtnSubirBdd.Click += new System.EventHandler(this.BtnSubirBdd_Click);
            // 
            // BtnCargar
            // 
            this.BtnCargar.ActiveBorderThickness = 1;
            this.BtnCargar.ActiveCornerRadius = 20;
            this.BtnCargar.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnCargar.ActiveForecolor = System.Drawing.Color.White;
            this.BtnCargar.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnCargar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BtnCargar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnCargar.BackgroundImage")));
            this.BtnCargar.ButtonText = "CARGAR";
            this.BtnCargar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCargar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCargar.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnCargar.IdleBorderThickness = 1;
            this.BtnCargar.IdleCornerRadius = 20;
            this.BtnCargar.IdleFillColor = System.Drawing.Color.Black;
            this.BtnCargar.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnCargar.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnCargar.Location = new System.Drawing.Point(24, 574);
            this.BtnCargar.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.BtnCargar.Name = "BtnCargar";
            this.BtnCargar.Size = new System.Drawing.Size(160, 70);
            this.BtnCargar.TabIndex = 19;
            this.BtnCargar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnCargar.Click += new System.EventHandler(this.BtnCargar_Click);
            // 
            // LblTotalArchivos
            // 
            this.LblTotalArchivos.AutoSize = true;
            this.LblTotalArchivos.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTotalArchivos.ForeColor = System.Drawing.Color.Green;
            this.LblTotalArchivos.Location = new System.Drawing.Point(1349, 7);
            this.LblTotalArchivos.Name = "LblTotalArchivos";
            this.LblTotalArchivos.Size = new System.Drawing.Size(15, 23);
            this.LblTotalArchivos.TabIndex = 2;
            this.LblTotalArchivos.Text = ".";
            // 
            // LbxListaArchivos
            // 
            this.LbxListaArchivos.BackColor = System.Drawing.Color.LightBlue;
            this.LbxListaArchivos.FormattingEnabled = true;
            this.LbxListaArchivos.ItemHeight = 20;
            this.LbxListaArchivos.Location = new System.Drawing.Point(540, 36);
            this.LbxListaArchivos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.LbxListaArchivos.Name = "LbxListaArchivos";
            this.LbxListaArchivos.Size = new System.Drawing.Size(697, 504);
            this.LbxListaArchivos.TabIndex = 1;
            // 
            // clsDatosDocumentosBindingSource
            // 
            this.clsDatosDocumentosBindingSource.DataSource = typeof(DocumentsManager.Clases.ClsDatosDocumentos);
            // 
            // FrmMantenimientoDocumentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1307, 716);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMantenimientoDocumentos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Documentos";
            this.Load += new System.EventHandler(this.FrmMantenimientoDocumentos_Load);
            this.tabControl1.ResumeLayout(false);
            this.TpgListado.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDocumentos)).EndInit();
            this.TpgMantenimiento.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.TpgCargaMasiva.ResumeLayout(false);
            this.TpgCargaMasiva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clsDatosDocumentosBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage TpgListado;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox TxtFiltroNombre;
        private System.Windows.Forms.Label LblFiltroNombre;
        private System.Windows.Forms.DataGridView DgvDocumentos;
        private System.Windows.Forms.TabPage TpgMantenimiento;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox CmbEstado;
        private System.Windows.Forms.Label LblEstado;
        private System.Windows.Forms.Label LblFechaDocumento;
        private System.Windows.Forms.DateTimePicker DtpFechaDocumento;
        private System.Windows.Forms.TextBox TxtUbicacionFisica;
        private System.Windows.Forms.Label LblUbicacionFisica;
        private System.Windows.Forms.TextBox TxtArchivo;
        private System.Windows.Forms.Label LblArchivo;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.TextBox TxtId;
        private System.Windows.Forms.Label LblCarpeta;
        private System.Windows.Forms.Label LblNombre;
        private System.Windows.Forms.Label LblId;
        private System.Windows.Forms.Label LblReferencia;
        private System.Windows.Forms.TextBox TxtReferencia;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnNuevo;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnCancelar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnGrabar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnEliminar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnModificar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnReportes;
        private System.Windows.Forms.Button BtnFiltroBuscar;
        private System.Windows.Forms.TabPage TpgCargaMasiva;
        private System.Windows.Forms.ListBox LbxListaArchivos;
        private System.Windows.Forms.Label LblTotalArchivos;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnCargar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnSubirBdd;
        private System.Windows.Forms.Label LblMasivoCarpeta;
        private System.Windows.Forms.TreeView TvwNodosCarpetas;
        private System.Windows.Forms.TreeView TvwCarpetas;
        private System.Windows.Forms.TreeView TvwCarpetasMasivo;
        private System.Windows.Forms.TextBox TxtExtencion;
        private System.Windows.Forms.Label LblExtencion;
        private System.Windows.Forms.Label LblListaDeArchivos;
        private System.Windows.Forms.BindingSource clsDatosDocumentosBindingSource;
    }
}