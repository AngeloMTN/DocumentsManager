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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.TpgListado = new System.Windows.Forms.TabPage();
            this.TvwNodosCarpetas = new System.Windows.Forms.TreeView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.LblFiltroEstado = new System.Windows.Forms.Label();
            this.CmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.BtnFiltroBuscar = new System.Windows.Forms.Button();
            this.TxtFiltroNombre = new System.Windows.Forms.TextBox();
            this.LblFiltroNombre = new System.Windows.Forms.Label();
            this.DgvDocumentos = new System.Windows.Forms.DataGridView();
            this.TpgMantenimiento = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BtnReemplazarDocumento = new System.Windows.Forms.Button();
            this.BtnCargarDocumento = new System.Windows.Forms.Button();
            this.TxtExtencion = new System.Windows.Forms.TextBox();
            this.LblExtencion = new System.Windows.Forms.Label();
            this.TvwCarpetas = new System.Windows.Forms.TreeView();
            this.LblReferencia = new System.Windows.Forms.Label();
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
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.BtnEliminar = new System.Windows.Forms.Button();
            this.BtnGrabar = new System.Windows.Forms.Button();
            this.BtnNuevo = new System.Windows.Forms.Button();
            this.BtnModificar = new System.Windows.Forms.Button();
            this.TpgCargaMasiva = new System.Windows.Forms.TabPage();
            this.BtnSubirBdd = new System.Windows.Forms.Button();
            this.BtnCargaMasiva = new System.Windows.Forms.Button();
            this.LblListaDeArchivos = new System.Windows.Forms.Label();
            this.TvwCarpetasMasivo = new System.Windows.Forms.TreeView();
            this.LblMasivoCarpeta = new System.Windows.Forms.Label();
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
            this.tabControl1.Location = new System.Drawing.Point(6, 10);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1023, 565);
            this.tabControl1.TabIndex = 20;
            // 
            // TpgListado
            // 
            this.TpgListado.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgListado.Controls.Add(this.TvwNodosCarpetas);
            this.TpgListado.Controls.Add(this.groupBox2);
            this.TpgListado.Controls.Add(this.DgvDocumentos);
            this.TpgListado.Location = new System.Drawing.Point(4, 34);
            this.TpgListado.Margin = new System.Windows.Forms.Padding(2);
            this.TpgListado.Name = "TpgListado";
            this.TpgListado.Padding = new System.Windows.Forms.Padding(2);
            this.TpgListado.Size = new System.Drawing.Size(1015, 527);
            this.TpgListado.TabIndex = 0;
            this.TpgListado.Text = "Listado";
            // 
            // TvwNodosCarpetas
            // 
            this.TvwNodosCarpetas.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwNodosCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwNodosCarpetas.Location = new System.Drawing.Point(8, 59);
            this.TvwNodosCarpetas.Margin = new System.Windows.Forms.Padding(2);
            this.TvwNodosCarpetas.Name = "TvwNodosCarpetas";
            this.TvwNodosCarpetas.Size = new System.Drawing.Size(330, 462);
            this.TvwNodosCarpetas.TabIndex = 4;
            this.TvwNodosCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwNodosCarpetas_AfterSelect);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.LblFiltroEstado);
            this.groupBox2.Controls.Add(this.CmbFiltroEstado);
            this.groupBox2.Controls.Add(this.BtnFiltroBuscar);
            this.groupBox2.Controls.Add(this.TxtFiltroNombre);
            this.groupBox2.Controls.Add(this.LblFiltroNombre);
            this.groupBox2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(8, 4);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(999, 45);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filtros:";
            // 
            // LblFiltroEstado
            // 
            this.LblFiltroEstado.AutoSize = true;
            this.LblFiltroEstado.Location = new System.Drawing.Point(534, 18);
            this.LblFiltroEstado.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFiltroEstado.Name = "LblFiltroEstado";
            this.LblFiltroEstado.Size = new System.Drawing.Size(51, 17);
            this.LblFiltroEstado.TabIndex = 9;
            this.LblFiltroEstado.Text = "Estado:";
            // 
            // CmbFiltroEstado
            // 
            this.CmbFiltroEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbFiltroEstado.FormattingEnabled = true;
            this.CmbFiltroEstado.Items.AddRange(new object[] {
            "<< TODOS >>",
            "ACTIVO",
            "INACTIVO"});
            this.CmbFiltroEstado.Location = new System.Drawing.Point(589, 12);
            this.CmbFiltroEstado.Margin = new System.Windows.Forms.Padding(2);
            this.CmbFiltroEstado.Name = "CmbFiltroEstado";
            this.CmbFiltroEstado.Size = new System.Drawing.Size(117, 25);
            this.CmbFiltroEstado.TabIndex = 8;
            // 
            // BtnFiltroBuscar
            // 
            this.BtnFiltroBuscar.BackColor = System.Drawing.Color.Honeydew;
            this.BtnFiltroBuscar.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnFiltroBuscar.Location = new System.Drawing.Point(905, 8);
            this.BtnFiltroBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnFiltroBuscar.Name = "BtnFiltroBuscar";
            this.BtnFiltroBuscar.Size = new System.Drawing.Size(90, 34);
            this.BtnFiltroBuscar.TabIndex = 3;
            this.BtnFiltroBuscar.Text = "Buscar...";
            this.BtnFiltroBuscar.UseVisualStyleBackColor = false;
            this.BtnFiltroBuscar.Click += new System.EventHandler(this.BtnFiltroBuscar_Click);
            // 
            // TxtFiltroNombre
            // 
            this.TxtFiltroNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtFiltroNombre.Location = new System.Drawing.Point(63, 14);
            this.TxtFiltroNombre.Margin = new System.Windows.Forms.Padding(2);
            this.TxtFiltroNombre.Name = "TxtFiltroNombre";
            this.TxtFiltroNombre.Size = new System.Drawing.Size(456, 23);
            this.TxtFiltroNombre.TabIndex = 2;
            // 
            // LblFiltroNombre
            // 
            this.LblFiltroNombre.AutoSize = true;
            this.LblFiltroNombre.Location = new System.Drawing.Point(5, 18);
            this.LblFiltroNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFiltroNombre.Name = "LblFiltroNombre";
            this.LblFiltroNombre.Size = new System.Drawing.Size(59, 17);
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
            this.DgvDocumentos.Location = new System.Drawing.Point(341, 59);
            this.DgvDocumentos.Margin = new System.Windows.Forms.Padding(2);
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
            this.DgvDocumentos.Size = new System.Drawing.Size(670, 462);
            this.DgvDocumentos.TabIndex = 5;
            this.DgvDocumentos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDocumentos_CellClick);
            // 
            // TpgMantenimiento
            // 
            this.TpgMantenimiento.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgMantenimiento.Controls.Add(this.groupBox1);
            this.TpgMantenimiento.Controls.Add(this.BtnCancelar);
            this.TpgMantenimiento.Controls.Add(this.BtnEliminar);
            this.TpgMantenimiento.Controls.Add(this.BtnGrabar);
            this.TpgMantenimiento.Controls.Add(this.BtnNuevo);
            this.TpgMantenimiento.Controls.Add(this.BtnModificar);
            this.TpgMantenimiento.Location = new System.Drawing.Point(4, 34);
            this.TpgMantenimiento.Margin = new System.Windows.Forms.Padding(2);
            this.TpgMantenimiento.Name = "TpgMantenimiento";
            this.TpgMantenimiento.Padding = new System.Windows.Forms.Padding(2);
            this.TpgMantenimiento.Size = new System.Drawing.Size(1015, 527);
            this.TpgMantenimiento.TabIndex = 1;
            this.TpgMantenimiento.Text = "Mantenimiento";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtnReemplazarDocumento);
            this.groupBox1.Controls.Add(this.BtnCargarDocumento);
            this.groupBox1.Controls.Add(this.TxtExtencion);
            this.groupBox1.Controls.Add(this.LblExtencion);
            this.groupBox1.Controls.Add(this.TvwCarpetas);
            this.groupBox1.Controls.Add(this.LblReferencia);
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
            this.groupBox1.Location = new System.Drawing.Point(7, 3);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(999, 457);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // BtnReemplazarDocumento
            // 
            this.BtnReemplazarDocumento.AutoSize = true;
            this.BtnReemplazarDocumento.BackColor = System.Drawing.Color.Red;
            this.BtnReemplazarDocumento.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnReemplazarDocumento.ForeColor = System.Drawing.Color.Yellow;
            this.BtnReemplazarDocumento.Location = new System.Drawing.Point(355, 361);
            this.BtnReemplazarDocumento.Margin = new System.Windows.Forms.Padding(2);
            this.BtnReemplazarDocumento.Name = "BtnReemplazarDocumento";
            this.BtnReemplazarDocumento.Size = new System.Drawing.Size(231, 39);
            this.BtnReemplazarDocumento.TabIndex = 32;
            this.BtnReemplazarDocumento.Text = "Reemplazar Documento.....";
            this.BtnReemplazarDocumento.UseVisualStyleBackColor = false;
            this.BtnReemplazarDocumento.Click += new System.EventHandler(this.BtnReemplazarDocumento_Click);
            // 
            // BtnCargarDocumento
            // 
            this.BtnCargarDocumento.AutoSize = true;
            this.BtnCargarDocumento.BackColor = System.Drawing.Color.White;
            this.BtnCargarDocumento.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCargarDocumento.ForeColor = System.Drawing.Color.Black;
            this.BtnCargarDocumento.Location = new System.Drawing.Point(5, 361);
            this.BtnCargarDocumento.Margin = new System.Windows.Forms.Padding(2);
            this.BtnCargarDocumento.Name = "BtnCargarDocumento";
            this.BtnCargarDocumento.Size = new System.Drawing.Size(194, 39);
            this.BtnCargarDocumento.TabIndex = 31;
            this.BtnCargarDocumento.Text = "Cargar Documento.....";
            this.BtnCargarDocumento.UseVisualStyleBackColor = false;
            this.BtnCargarDocumento.Click += new System.EventHandler(this.BtnCargarDocumento_Click);
            // 
            // TxtExtencion
            // 
            this.TxtExtencion.Enabled = false;
            this.TxtExtencion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtExtencion.Location = new System.Drawing.Point(320, 38);
            this.TxtExtencion.Margin = new System.Windows.Forms.Padding(2);
            this.TxtExtencion.Name = "TxtExtencion";
            this.TxtExtencion.Size = new System.Drawing.Size(91, 24);
            this.TxtExtencion.TabIndex = 0;
            // 
            // LblExtencion
            // 
            this.LblExtencion.AutoSize = true;
            this.LblExtencion.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblExtencion.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblExtencion.Location = new System.Drawing.Point(316, 20);
            this.LblExtencion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblExtencion.Name = "LblExtencion";
            this.LblExtencion.Size = new System.Drawing.Size(69, 17);
            this.LblExtencion.TabIndex = 30;
            this.LblExtencion.Text = "Extención:";
            // 
            // TvwCarpetas
            // 
            this.TvwCarpetas.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwCarpetas.Location = new System.Drawing.Point(603, 38);
            this.TvwCarpetas.Margin = new System.Windows.Forms.Padding(2);
            this.TvwCarpetas.Name = "TvwCarpetas";
            this.TvwCarpetas.Size = new System.Drawing.Size(383, 402);
            this.TvwCarpetas.TabIndex = 11;
            this.TvwCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwCarpetas_AfterSelect);
            // 
            // LblReferencia
            // 
            this.LblReferencia.AutoSize = true;
            this.LblReferencia.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblReferencia.Location = new System.Drawing.Point(2, 174);
            this.LblReferencia.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblReferencia.Name = "LblReferencia";
            this.LblReferencia.Size = new System.Drawing.Size(76, 17);
            this.LblReferencia.TabIndex = 28;
            this.LblReferencia.Text = "Referencia:";
            // 
            // TxtReferencia
            // 
            this.TxtReferencia.Enabled = false;
            this.TxtReferencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtReferencia.Location = new System.Drawing.Point(5, 193);
            this.TxtReferencia.Margin = new System.Windows.Forms.Padding(2);
            this.TxtReferencia.MaxLength = 150;
            this.TxtReferencia.Multiline = true;
            this.TxtReferencia.Name = "TxtReferencia";
            this.TxtReferencia.Size = new System.Drawing.Size(581, 70);
            this.TxtReferencia.TabIndex = 9;
            // 
            // CmbEstado
            // 
            this.CmbEstado.Enabled = false;
            this.CmbEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbEstado.FormattingEnabled = true;
            this.CmbEstado.Items.AddRange(new object[] {
            "ACTIVO",
            "INACTIVO"});
            this.CmbEstado.Location = new System.Drawing.Point(163, 293);
            this.CmbEstado.Margin = new System.Windows.Forms.Padding(2);
            this.CmbEstado.Name = "CmbEstado";
            this.CmbEstado.Size = new System.Drawing.Size(117, 25);
            this.CmbEstado.TabIndex = 7;
            // 
            // LblEstado
            // 
            this.LblEstado.AutoSize = true;
            this.LblEstado.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblEstado.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblEstado.Location = new System.Drawing.Point(160, 274);
            this.LblEstado.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblEstado.Name = "LblEstado";
            this.LblEstado.Size = new System.Drawing.Size(51, 17);
            this.LblEstado.TabIndex = 26;
            this.LblEstado.Text = "Estado:";
            // 
            // LblFechaDocumento
            // 
            this.LblFechaDocumento.AutoSize = true;
            this.LblFechaDocumento.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFechaDocumento.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblFechaDocumento.Location = new System.Drawing.Point(2, 274);
            this.LblFechaDocumento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblFechaDocumento.Name = "LblFechaDocumento";
            this.LblFechaDocumento.Size = new System.Drawing.Size(122, 17);
            this.LblFechaDocumento.TabIndex = 25;
            this.LblFechaDocumento.Text = "Fecha Documento:";
            // 
            // DtpFechaDocumento
            // 
            this.DtpFechaDocumento.CustomFormat = "yyyy/MM/dd";
            this.DtpFechaDocumento.Enabled = false;
            this.DtpFechaDocumento.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DtpFechaDocumento.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtpFechaDocumento.Location = new System.Drawing.Point(5, 293);
            this.DtpFechaDocumento.Margin = new System.Windows.Forms.Padding(2);
            this.DtpFechaDocumento.Name = "DtpFechaDocumento";
            this.DtpFechaDocumento.Size = new System.Drawing.Size(119, 23);
            this.DtpFechaDocumento.TabIndex = 6;
            this.DtpFechaDocumento.Value = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            // 
            // TxtUbicacionFisica
            // 
            this.TxtUbicacionFisica.Enabled = false;
            this.TxtUbicacionFisica.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtUbicacionFisica.Location = new System.Drawing.Point(319, 297);
            this.TxtUbicacionFisica.Margin = new System.Windows.Forms.Padding(2);
            this.TxtUbicacionFisica.MaxLength = 100;
            this.TxtUbicacionFisica.Multiline = true;
            this.TxtUbicacionFisica.Name = "TxtUbicacionFisica";
            this.TxtUbicacionFisica.Size = new System.Drawing.Size(267, 21);
            this.TxtUbicacionFisica.TabIndex = 10;
            this.TxtUbicacionFisica.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtUbicacionFisica_KeyPress);
            // 
            // LblUbicacionFisica
            // 
            this.LblUbicacionFisica.AutoSize = true;
            this.LblUbicacionFisica.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUbicacionFisica.Location = new System.Drawing.Point(316, 278);
            this.LblUbicacionFisica.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblUbicacionFisica.Name = "LblUbicacionFisica";
            this.LblUbicacionFisica.Size = new System.Drawing.Size(108, 17);
            this.LblUbicacionFisica.TabIndex = 15;
            this.LblUbicacionFisica.Text = "Ubicación Fisica:";
            // 
            // TxtArchivo
            // 
            this.TxtArchivo.Enabled = false;
            this.TxtArchivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtArchivo.Location = new System.Drawing.Point(156, 38);
            this.TxtArchivo.Margin = new System.Windows.Forms.Padding(2);
            this.TxtArchivo.Name = "TxtArchivo";
            this.TxtArchivo.Size = new System.Drawing.Size(102, 24);
            this.TxtArchivo.TabIndex = 0;
            // 
            // LblArchivo
            // 
            this.LblArchivo.AutoSize = true;
            this.LblArchivo.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblArchivo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblArchivo.Location = new System.Drawing.Point(153, 20);
            this.LblArchivo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblArchivo.Name = "LblArchivo";
            this.LblArchivo.Size = new System.Drawing.Size(58, 17);
            this.LblArchivo.TabIndex = 13;
            this.LblArchivo.Text = "Archivo:";
            // 
            // TxtNombre
            // 
            this.TxtNombre.Enabled = false;
            this.TxtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNombre.Location = new System.Drawing.Point(5, 91);
            this.TxtNombre.Margin = new System.Windows.Forms.Padding(2);
            this.TxtNombre.MaxLength = 250;
            this.TxtNombre.Multiline = true;
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(581, 71);
            this.TxtNombre.TabIndex = 8;
            this.TxtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtNombre_KeyPress);
            this.TxtNombre.Validated += new System.EventHandler(this.TxtNombre_Validated);
            // 
            // TxtId
            // 
            this.TxtId.Enabled = false;
            this.TxtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtId.Location = new System.Drawing.Point(5, 38);
            this.TxtId.Margin = new System.Windows.Forms.Padding(2);
            this.TxtId.MaxLength = 10;
            this.TxtId.Name = "TxtId";
            this.TxtId.Size = new System.Drawing.Size(90, 24);
            this.TxtId.TabIndex = 0;
            // 
            // LblCarpeta
            // 
            this.LblCarpeta.AutoSize = true;
            this.LblCarpeta.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCarpeta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblCarpeta.Location = new System.Drawing.Point(600, 18);
            this.LblCarpeta.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblCarpeta.Name = "LblCarpeta";
            this.LblCarpeta.Size = new System.Drawing.Size(61, 17);
            this.LblCarpeta.TabIndex = 2;
            this.LblCarpeta.Text = "Carpeta:";
            // 
            // LblNombre
            // 
            this.LblNombre.AutoSize = true;
            this.LblNombre.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNombre.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblNombre.Location = new System.Drawing.Point(2, 72);
            this.LblNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblNombre.Name = "LblNombre";
            this.LblNombre.Size = new System.Drawing.Size(59, 17);
            this.LblNombre.TabIndex = 1;
            this.LblNombre.Text = "Nombre:";
            // 
            // LblId
            // 
            this.LblId.AutoSize = true;
            this.LblId.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblId.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LblId.Location = new System.Drawing.Point(2, 18);
            this.LblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblId.Name = "LblId";
            this.LblId.Size = new System.Drawing.Size(22, 17);
            this.LblId.TabIndex = 0;
            this.LblId.Text = "Id:";
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.AutoSize = true;
            this.BtnCancelar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnCancelar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCancelar.ForeColor = System.Drawing.Color.Firebrick;
            this.BtnCancelar.Location = new System.Drawing.Point(508, 473);
            this.BtnCancelar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(120, 49);
            this.BtnCancelar.TabIndex = 19;
            this.BtnCancelar.Text = "CANCELAR";
            this.BtnCancelar.UseVisualStyleBackColor = false;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // BtnEliminar
            // 
            this.BtnEliminar.AutoSize = true;
            this.BtnEliminar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnEliminar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEliminar.ForeColor = System.Drawing.Color.Black;
            this.BtnEliminar.Location = new System.Drawing.Point(260, 473);
            this.BtnEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(120, 49);
            this.BtnEliminar.TabIndex = 17;
            this.BtnEliminar.Text = "ELIMINAR";
            this.BtnEliminar.UseVisualStyleBackColor = false;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // BtnGrabar
            // 
            this.BtnGrabar.AutoSize = true;
            this.BtnGrabar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnGrabar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGrabar.ForeColor = System.Drawing.Color.LawnGreen;
            this.BtnGrabar.Location = new System.Drawing.Point(384, 473);
            this.BtnGrabar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnGrabar.Name = "BtnGrabar";
            this.BtnGrabar.Size = new System.Drawing.Size(120, 49);
            this.BtnGrabar.TabIndex = 18;
            this.BtnGrabar.Text = "GRABAR";
            this.BtnGrabar.UseVisualStyleBackColor = false;
            this.BtnGrabar.Click += new System.EventHandler(this.BtnGrabar_Click);
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.AutoSize = true;
            this.BtnNuevo.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnNuevo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnNuevo.ForeColor = System.Drawing.Color.Black;
            this.BtnNuevo.Location = new System.Drawing.Point(12, 473);
            this.BtnNuevo.Margin = new System.Windows.Forms.Padding(2);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(120, 49);
            this.BtnNuevo.TabIndex = 15;
            this.BtnNuevo.Text = "NUEVO";
            this.BtnNuevo.UseVisualStyleBackColor = false;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // BtnModificar
            // 
            this.BtnModificar.AutoSize = true;
            this.BtnModificar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnModificar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnModificar.ForeColor = System.Drawing.Color.Black;
            this.BtnModificar.Location = new System.Drawing.Point(136, 473);
            this.BtnModificar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnModificar.Name = "BtnModificar";
            this.BtnModificar.Size = new System.Drawing.Size(120, 49);
            this.BtnModificar.TabIndex = 16;
            this.BtnModificar.Text = "MODIFICAR";
            this.BtnModificar.UseVisualStyleBackColor = false;
            this.BtnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // TpgCargaMasiva
            // 
            this.TpgCargaMasiva.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.TpgCargaMasiva.Controls.Add(this.BtnSubirBdd);
            this.TpgCargaMasiva.Controls.Add(this.BtnCargaMasiva);
            this.TpgCargaMasiva.Controls.Add(this.LblListaDeArchivos);
            this.TpgCargaMasiva.Controls.Add(this.TvwCarpetasMasivo);
            this.TpgCargaMasiva.Controls.Add(this.LblMasivoCarpeta);
            this.TpgCargaMasiva.Controls.Add(this.LblTotalArchivos);
            this.TpgCargaMasiva.Controls.Add(this.LbxListaArchivos);
            this.TpgCargaMasiva.Location = new System.Drawing.Point(4, 34);
            this.TpgCargaMasiva.Margin = new System.Windows.Forms.Padding(2);
            this.TpgCargaMasiva.Name = "TpgCargaMasiva";
            this.TpgCargaMasiva.Size = new System.Drawing.Size(1015, 527);
            this.TpgCargaMasiva.TabIndex = 2;
            this.TpgCargaMasiva.Text = "─┘";
            // 
            // BtnSubirBdd
            // 
            this.BtnSubirBdd.AutoSize = true;
            this.BtnSubirBdd.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnSubirBdd.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSubirBdd.ForeColor = System.Drawing.Color.LawnGreen;
            this.BtnSubirBdd.Location = new System.Drawing.Point(875, 466);
            this.BtnSubirBdd.Margin = new System.Windows.Forms.Padding(2);
            this.BtnSubirBdd.Name = "BtnSubirBdd";
            this.BtnSubirBdd.Size = new System.Drawing.Size(124, 49);
            this.BtnSubirBdd.TabIndex = 23;
            this.BtnSubirBdd.Text = "SUBIR a BBDD";
            this.BtnSubirBdd.UseVisualStyleBackColor = false;
            this.BtnSubirBdd.Click += new System.EventHandler(this.BtnSubirBdd_Click);
            // 
            // BtnCargaMasiva
            // 
            this.BtnCargaMasiva.AutoSize = true;
            this.BtnCargaMasiva.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnCargaMasiva.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCargaMasiva.ForeColor = System.Drawing.Color.Black;
            this.BtnCargaMasiva.Location = new System.Drawing.Point(640, 466);
            this.BtnCargaMasiva.Margin = new System.Windows.Forms.Padding(2);
            this.BtnCargaMasiva.Name = "BtnCargaMasiva";
            this.BtnCargaMasiva.Size = new System.Drawing.Size(213, 49);
            this.BtnCargaMasiva.TabIndex = 22;
            this.BtnCargaMasiva.Text = "CARGAR DOCUMENTOS";
            this.BtnCargaMasiva.UseVisualStyleBackColor = false;
            this.BtnCargaMasiva.Click += new System.EventHandler(this.BtnCargaMasiva_Click);
            // 
            // LblListaDeArchivos
            // 
            this.LblListaDeArchivos.AutoSize = true;
            this.LblListaDeArchivos.Location = new System.Drawing.Point(453, 6);
            this.LblListaDeArchivos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblListaDeArchivos.Name = "LblListaDeArchivos";
            this.LblListaDeArchivos.Size = new System.Drawing.Size(210, 17);
            this.LblListaDeArchivos.TabIndex = 31;
            this.LblListaDeArchivos.Text = "Lista de Archivos para la Carga:";
            // 
            // TvwCarpetasMasivo
            // 
            this.TvwCarpetasMasivo.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwCarpetasMasivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwCarpetasMasivo.Location = new System.Drawing.Point(18, 29);
            this.TvwCarpetasMasivo.Margin = new System.Windows.Forms.Padding(2);
            this.TvwCarpetasMasivo.Name = "TvwCarpetasMasivo";
            this.TvwCarpetasMasivo.Size = new System.Drawing.Size(380, 486);
            this.TvwCarpetasMasivo.TabIndex = 21;
            this.TvwCarpetasMasivo.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwCarpetasMasivo_AfterSelect);
            // 
            // LblMasivoCarpeta
            // 
            this.LblMasivoCarpeta.AutoSize = true;
            this.LblMasivoCarpeta.Location = new System.Drawing.Point(15, 6);
            this.LblMasivoCarpeta.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblMasivoCarpeta.Name = "LblMasivoCarpeta";
            this.LblMasivoCarpeta.Size = new System.Drawing.Size(209, 17);
            this.LblMasivoCarpeta.TabIndex = 21;
            this.LblMasivoCarpeta.Text = "Carpeta Destino o Relacionada:";
            // 
            // LblTotalArchivos
            // 
            this.LblTotalArchivos.AutoSize = true;
            this.LblTotalArchivos.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTotalArchivos.ForeColor = System.Drawing.Color.Green;
            this.LblTotalArchivos.Location = new System.Drawing.Point(1012, 6);
            this.LblTotalArchivos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblTotalArchivos.Name = "LblTotalArchivos";
            this.LblTotalArchivos.Size = new System.Drawing.Size(14, 21);
            this.LblTotalArchivos.TabIndex = 2;
            this.LblTotalArchivos.Text = ".";
            // 
            // LbxListaArchivos
            // 
            this.LbxListaArchivos.BackColor = System.Drawing.Color.AliceBlue;
            this.LbxListaArchivos.FormattingEnabled = true;
            this.LbxListaArchivos.ItemHeight = 17;
            this.LbxListaArchivos.Location = new System.Drawing.Point(405, 29);
            this.LbxListaArchivos.Margin = new System.Windows.Forms.Padding(2);
            this.LbxListaArchivos.Name = "LbxListaArchivos";
            this.LbxListaArchivos.Size = new System.Drawing.Size(594, 412);
            this.LbxListaArchivos.TabIndex = 0;
            // 
            // clsDatosDocumentosBindingSource
            // 
            this.clsDatosDocumentosBindingSource.DataSource = typeof(DocumentsManager.Clases.ClsDatosDocumentos);
            // 
            // FrmMantenimientoDocumentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1040, 577);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(2);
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
            this.TpgMantenimiento.PerformLayout();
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
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnNuevo;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnCancelar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnGrabar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnEliminar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnModificar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnReportes;
        private System.Windows.Forms.Button BtnFiltroBuscar;
        private System.Windows.Forms.TabPage TpgCargaMasiva;
        private System.Windows.Forms.ListBox LbxListaArchivos;
        private System.Windows.Forms.Label LblTotalArchivos;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnCargar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnSubirBdd;
        private System.Windows.Forms.Label LblMasivoCarpeta;
        private System.Windows.Forms.TreeView TvwNodosCarpetas;
        private System.Windows.Forms.TreeView TvwCarpetas;
        private System.Windows.Forms.TreeView TvwCarpetasMasivo;
        private System.Windows.Forms.TextBox TxtExtencion;
        private System.Windows.Forms.Label LblExtencion;
        private System.Windows.Forms.Label LblListaDeArchivos;
        private System.Windows.Forms.BindingSource clsDatosDocumentosBindingSource;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button BtnGrabar;
        private System.Windows.Forms.Button BtnEliminar;
        private System.Windows.Forms.Button BtnModificar;
        private System.Windows.Forms.Button BtnNuevo;
        private System.Windows.Forms.Button BtnSubirBdd;
        private System.Windows.Forms.Button BtnCargaMasiva;
        private System.Windows.Forms.Button BtnCargarDocumento;
        private System.Windows.Forms.Label LblFiltroEstado;
        private System.Windows.Forms.ComboBox CmbFiltroEstado;
        private System.Windows.Forms.Button BtnReemplazarDocumento;
    }
}