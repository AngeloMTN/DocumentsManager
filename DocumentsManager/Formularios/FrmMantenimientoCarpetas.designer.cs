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
            this.TvwNodosCarpetas = new System.Windows.Forms.TreeView();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.BtnGrabar = new System.Windows.Forms.Button();
            this.BtnEliminar = new System.Windows.Forms.Button();
            this.BtnModificar = new System.Windows.Forms.Button();
            this.BtnNuevo = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.TvwCarpetas = new System.Windows.Forms.TreeView();
            this.groupBox1.SuspendLayout();
            this.GbxCarpeta.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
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
            this.groupBox1.Size = new System.Drawing.Size(634, 88);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // GbxCarpeta
            // 
            this.GbxCarpeta.Controls.Add(this.RbtRaiz);
            this.GbxCarpeta.Controls.Add(this.RbtRama);
            this.GbxCarpeta.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GbxCarpeta.Location = new System.Drawing.Point(449, 8);
            this.GbxCarpeta.Margin = new System.Windows.Forms.Padding(2);
            this.GbxCarpeta.Name = "GbxCarpeta";
            this.GbxCarpeta.Padding = new System.Windows.Forms.Padding(2);
            this.GbxCarpeta.Size = new System.Drawing.Size(164, 41);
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
            this.RbtRama.Location = new System.Drawing.Point(88, 16);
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
            this.TxtNombre.Size = new System.Drawing.Size(521, 24);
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
            // TvwNodosCarpetas
            // 
            this.TvwNodosCarpetas.BackColor = System.Drawing.Color.SkyBlue;
            this.TvwNodosCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwNodosCarpetas.ForeColor = System.Drawing.Color.Black;
            this.TvwNodosCarpetas.Location = new System.Drawing.Point(5, 6);
            this.TvwNodosCarpetas.Margin = new System.Windows.Forms.Padding(2);
            this.TvwNodosCarpetas.Name = "TvwNodosCarpetas";
            this.TvwNodosCarpetas.Size = new System.Drawing.Size(613, 388);
            this.TvwNodosCarpetas.TabIndex = 29;
            this.TvwNodosCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwNodosCarpetas_AfterSelect);
            this.TvwNodosCarpetas.Click += new System.EventHandler(this.TvwNodosCarpetas_Click);
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.AutoSize = true;
            this.BtnCancelar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnCancelar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCancelar.ForeColor = System.Drawing.Color.Firebrick;
            this.BtnCancelar.Location = new System.Drawing.Point(523, 528);
            this.BtnCancelar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(120, 49);
            this.BtnCancelar.TabIndex = 34;
            this.BtnCancelar.Text = "CANCELAR";
            this.BtnCancelar.UseVisualStyleBackColor = false;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // BtnGrabar
            // 
            this.BtnGrabar.AutoSize = true;
            this.BtnGrabar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnGrabar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGrabar.ForeColor = System.Drawing.Color.LawnGreen;
            this.BtnGrabar.Location = new System.Drawing.Point(394, 528);
            this.BtnGrabar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnGrabar.Name = "BtnGrabar";
            this.BtnGrabar.Size = new System.Drawing.Size(120, 49);
            this.BtnGrabar.TabIndex = 33;
            this.BtnGrabar.Text = "GRABAR";
            this.BtnGrabar.UseVisualStyleBackColor = false;
            this.BtnGrabar.Click += new System.EventHandler(this.BtnGrabar_Click);
            // 
            // BtnEliminar
            // 
            this.BtnEliminar.AutoSize = true;
            this.BtnEliminar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnEliminar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEliminar.ForeColor = System.Drawing.Color.Black;
            this.BtnEliminar.Location = new System.Drawing.Point(265, 528);
            this.BtnEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(120, 49);
            this.BtnEliminar.TabIndex = 32;
            this.BtnEliminar.Text = "ELIMINAR";
            this.BtnEliminar.UseVisualStyleBackColor = false;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // BtnModificar
            // 
            this.BtnModificar.AutoSize = true;
            this.BtnModificar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnModificar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnModificar.ForeColor = System.Drawing.Color.Black;
            this.BtnModificar.Location = new System.Drawing.Point(138, 528);
            this.BtnModificar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnModificar.Name = "BtnModificar";
            this.BtnModificar.Size = new System.Drawing.Size(120, 49);
            this.BtnModificar.TabIndex = 31;
            this.BtnModificar.Text = "MODIFICAR";
            this.BtnModificar.UseVisualStyleBackColor = false;
            this.BtnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.AutoSize = true;
            this.BtnNuevo.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnNuevo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnNuevo.ForeColor = System.Drawing.Color.Black;
            this.BtnNuevo.Location = new System.Drawing.Point(11, 528);
            this.BtnNuevo.Margin = new System.Windows.Forms.Padding(2);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(120, 49);
            this.BtnNuevo.TabIndex = 30;
            this.BtnNuevo.Text = "NUEVO";
            this.BtnNuevo.UseVisualStyleBackColor = false;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(9, 95);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(634, 428);
            this.tabControl1.TabIndex = 35;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Transparent;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage1.Controls.Add(this.TvwNodosCarpetas);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(626, 402);
            this.tabPage1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage2.Controls.Add(this.TvwCarpetas);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(626, 402);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // TvwCarpetas
            // 
            this.TvwCarpetas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            this.TvwCarpetas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TvwCarpetas.ForeColor = System.Drawing.Color.White;
            this.TvwCarpetas.Location = new System.Drawing.Point(5, 5);
            this.TvwCarpetas.Margin = new System.Windows.Forms.Padding(2);
            this.TvwCarpetas.Name = "TvwCarpetas";
            this.TvwCarpetas.Size = new System.Drawing.Size(613, 390);
            this.TvwCarpetas.TabIndex = 30;
            this.TvwCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvwCarpetas_AfterSelect);
            // 
            // FrmMantenimientoCarpetas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(980, 582);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.BtnGrabar);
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
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.TextBox TxtNodoPadre;
        private System.Windows.Forms.Label LblNombre;
        private System.Windows.Forms.Label LblNodoPadre;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnNuevo;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnModificar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnEliminar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnCancelar;
        //private Bunifu.Framework.UI.BunifuThinButton2 BtnGrabar;
        private System.Windows.Forms.Label LblNodoHijo;
        private System.Windows.Forms.TextBox TxtNodoHijo;
        private System.Windows.Forms.TreeView TvwNodosCarpetas;
        private System.Windows.Forms.GroupBox GbxCarpeta;
        private System.Windows.Forms.RadioButton RbtRaiz;
        private System.Windows.Forms.RadioButton RbtRama;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button BtnGrabar;
        private System.Windows.Forms.Button BtnEliminar;
        private System.Windows.Forms.Button BtnModificar;
        private System.Windows.Forms.Button BtnNuevo;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TreeView TvwCarpetas;
    }
}