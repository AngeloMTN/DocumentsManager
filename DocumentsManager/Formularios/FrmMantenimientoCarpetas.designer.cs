namespace DocumentsManager.Formularios
{
    partial class FrmMantenimientoCarpetas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMantenimientoCarpetas));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.GbxCarpeta = new System.Windows.Forms.GroupBox();
            this.RbtRaiz = new System.Windows.Forms.RadioButton();
            this.RbtRama = new System.Windows.Forms.RadioButton();
            this.LblNodoHijo = new System.Windows.Forms.Label();
            this.TxtNodoHijo = new System.Windows.Forms.TextBox();
            this.TxtNombre = new System.Windows.Forms.TextBox();
            this.TxtNodoPadre = new System.Windows.Forms.TextBox();
            this.LblNombre = new System.Windows.Forms.Label();
            this.LblNodoPadre = new System.Windows.Forms.Label();
            this.BtnNuevo = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnModificar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnEliminar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnCancelar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.BtnGrabar = new Bunifu.Framework.UI.BunifuThinButton2();
            this.TvwNodosCarpetas = new System.Windows.Forms.TreeView();
            this.groupBox1.SuspendLayout();
            this.GbxCarpeta.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.GbxCarpeta);
            this.groupBox1.Controls.Add(this.LblNodoHijo);
            this.groupBox1.Controls.Add(this.TxtNodoHijo);
            this.groupBox1.Controls.Add(this.TxtNombre);
            this.groupBox1.Controls.Add(this.TxtNodoPadre);
            this.groupBox1.Controls.Add(this.LblNombre);
            this.groupBox1.Controls.Add(this.LblNodoPadre);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(9, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(557, 88);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // GbxCarpeta
            // 
            this.GbxCarpeta.Controls.Add(this.RbtRaiz);
            this.GbxCarpeta.Controls.Add(this.RbtRama);
            this.GbxCarpeta.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GbxCarpeta.Location = new System.Drawing.Point(418, 8);
            this.GbxCarpeta.Margin = new System.Windows.Forms.Padding(2);
            this.GbxCarpeta.Name = "GbxCarpeta";
            this.GbxCarpeta.Padding = new System.Windows.Forms.Padding(2);
            this.GbxCarpeta.Size = new System.Drawing.Size(131, 41);
            this.GbxCarpeta.TabIndex = 8;
            this.GbxCarpeta.TabStop = false;
            this.GbxCarpeta.Text = "Tipo Carpeta";
            // 
            // RbtRaiz
            // 
            this.RbtRaiz.AutoSize = true;
            this.RbtRaiz.Checked = true;
            this.RbtRaiz.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RbtRaiz.Location = new System.Drawing.Point(8, 16);
            this.RbtRaiz.Margin = new System.Windows.Forms.Padding(2);
            this.RbtRaiz.Name = "RbtRaiz";
            this.RbtRaiz.Size = new System.Drawing.Size(55, 23);
            this.RbtRaiz.TabIndex = 14;
            this.RbtRaiz.TabStop = true;
            this.RbtRaiz.Text = "Raíz";
            this.RbtRaiz.UseVisualStyleBackColor = true;
            this.RbtRaiz.CheckedChanged += new System.EventHandler(this.RbtRaiz_CheckedChanged);
            // 
            // RbtRama
            // 
            this.RbtRama.AutoSize = true;
            this.RbtRama.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RbtRama.Location = new System.Drawing.Point(66, 16);
            this.RbtRama.Margin = new System.Windows.Forms.Padding(2);
            this.RbtRama.Name = "RbtRama";
            this.RbtRama.Size = new System.Drawing.Size(69, 23);
            this.RbtRama.TabIndex = 15;
            this.RbtRama.Text = "Rama";
            this.RbtRama.UseVisualStyleBackColor = true;
            this.RbtRama.CheckedChanged += new System.EventHandler(this.RbtRama_CheckedChanged);
            // 
            // LblNodoHijo
            // 
            this.LblNodoHijo.AutoSize = true;
            this.LblNodoHijo.Location = new System.Drawing.Point(181, 21);
            this.LblNodoHijo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblNodoHijo.Name = "LblNodoHijo";
            this.LblNodoHijo.Size = new System.Drawing.Size(66, 17);
            this.LblNodoHijo.TabIndex = 7;
            this.LblNodoHijo.Text = "NodoHijo:";
            // 
            // TxtNodoHijo
            // 
            this.TxtNodoHijo.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.TxtNodoHijo.Enabled = false;
            this.TxtNodoHijo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNodoHijo.Location = new System.Drawing.Point(257, 17);
            this.TxtNodoHijo.Margin = new System.Windows.Forms.Padding(2);
            this.TxtNodoHijo.MaxLength = 10;
            this.TxtNodoHijo.Name = "TxtNodoHijo";
            this.TxtNodoHijo.Size = new System.Drawing.Size(98, 24);
            this.TxtNodoHijo.TabIndex = 6;
            // 
            // TxtNombre
            // 
            this.TxtNombre.Enabled = false;
            this.TxtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNombre.Location = new System.Drawing.Point(93, 54);
            this.TxtNombre.Margin = new System.Windows.Forms.Padding(2);
            this.TxtNombre.MaxLength = 50;
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(458, 24);
            this.TxtNombre.TabIndex = 5;
            this.TxtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtNombre_KeyPress);
            // 
            // TxtNodoPadre
            // 
            this.TxtNodoPadre.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.TxtNodoPadre.Enabled = false;
            this.TxtNodoPadre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNodoPadre.Location = new System.Drawing.Point(93, 17);
            this.TxtNodoPadre.Margin = new System.Windows.Forms.Padding(2);
            this.TxtNodoPadre.MaxLength = 10;
            this.TxtNodoPadre.Name = "TxtNodoPadre";
            this.TxtNodoPadre.Size = new System.Drawing.Size(68, 24);
            this.TxtNodoPadre.TabIndex = 3;
            // 
            // LblNombre
            // 
            this.LblNombre.AutoSize = true;
            this.LblNombre.Location = new System.Drawing.Point(32, 58);
            this.LblNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblNombre.Name = "LblNombre";
            this.LblNombre.Size = new System.Drawing.Size(59, 17);
            this.LblNombre.TabIndex = 1;
            this.LblNombre.Text = "Nombre:";
            // 
            // LblNodoPadre
            // 
            this.LblNodoPadre.AutoSize = true;
            this.LblNodoPadre.Location = new System.Drawing.Point(12, 21);
            this.LblNodoPadre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LblNodoPadre.Name = "LblNodoPadre";
            this.LblNodoPadre.Size = new System.Drawing.Size(79, 17);
            this.LblNodoPadre.TabIndex = 0;
            this.LblNodoPadre.Text = "NodoPadre:";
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
            this.BtnNuevo.Location = new System.Drawing.Point(9, 530);
            this.BtnNuevo.Margin = new System.Windows.Forms.Padding(4);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(105, 49);
            this.BtnNuevo.TabIndex = 6;
            this.BtnNuevo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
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
            this.BtnModificar.Location = new System.Drawing.Point(122, 530);
            this.BtnModificar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnModificar.Name = "BtnModificar";
            this.BtnModificar.Size = new System.Drawing.Size(105, 49);
            this.BtnModificar.TabIndex = 7;
            this.BtnModificar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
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
            this.BtnEliminar.Location = new System.Drawing.Point(234, 530);
            this.BtnEliminar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(105, 49);
            this.BtnEliminar.TabIndex = 8;
            this.BtnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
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
            this.BtnCancelar.Location = new System.Drawing.Point(346, 530);
            this.BtnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(105, 49);
            this.BtnCancelar.TabIndex = 9;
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
            this.BtnGrabar.Location = new System.Drawing.Point(462, 530);
            this.BtnGrabar.Margin = new System.Windows.Forms.Padding(4);
            this.BtnGrabar.Name = "BtnGrabar";
            this.BtnGrabar.Size = new System.Drawing.Size(105, 49);
            this.BtnGrabar.TabIndex = 10;
            this.BtnGrabar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnGrabar.Click += new System.EventHandler(this.BtnGrabar_Click);
            // 
            // TvwNodosCarpetas
            // 
            this.TvwNodosCarpetas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            this.TvwNodosCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwNodosCarpetas.ForeColor = System.Drawing.Color.White;
            this.TvwNodosCarpetas.Location = new System.Drawing.Point(10, 93);
            this.TvwNodosCarpetas.Margin = new System.Windows.Forms.Padding(2);
            this.TvwNodosCarpetas.Name = "TvwNodosCarpetas";
            this.TvwNodosCarpetas.Size = new System.Drawing.Size(557, 431);
            this.TvwNodosCarpetas.TabIndex = 29;
            this.TvwNodosCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwNodosCarpetas_AfterSelect);
            // 
            // FrmMantenimientoCarpetas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(980, 582);
            this.Controls.Add(this.TvwNodosCarpetas);
            this.Controls.Add(this.BtnGrabar);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.BtnEliminar);
            this.Controls.Add(this.BtnModificar);
            this.Controls.Add(this.BtnNuevo);
            this.Controls.Add(this.groupBox1);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMantenimientoCarpetas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mantenimiento de Carpetas";
            this.Load += new System.EventHandler(this.FrmMantenimientoCarpetas_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GbxCarpeta.ResumeLayout(false);
            this.GbxCarpeta.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.TextBox TxtNodoPadre;
        private System.Windows.Forms.Label LblNombre;
        private System.Windows.Forms.Label LblNodoPadre;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnNuevo;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnModificar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnEliminar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnCancelar;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnGrabar;
        private System.Windows.Forms.Label LblNodoHijo;
        private System.Windows.Forms.TextBox TxtNodoHijo;
        private System.Windows.Forms.TreeView TvwNodosCarpetas;
        private System.Windows.Forms.GroupBox GbxCarpeta;
        private System.Windows.Forms.RadioButton RbtRaiz;
        private System.Windows.Forms.RadioButton RbtRama;
    }
}