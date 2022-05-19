namespace DocumentsManager.Formularios
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.PbxSalir = new System.Windows.Forms.PictureBox();
            this.LblLogin = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LblLogoEmpresa = new System.Windows.Forms.Label();
            this.LblRheagerCode = new System.Windows.Forms.Label();
            this.TxtUserName = new System.Windows.Forms.TextBox();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.BtnAcceder = new Bunifu.Framework.UI.BunifuThinButton2();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbxSalir)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(47)))), ((int)(((byte)(66)))));
            this.panel1.Controls.Add(this.PbxSalir);
            this.panel1.Controls.Add(this.LblLogin);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(322, 50);
            this.panel1.TabIndex = 0;
            // 
            // PbxSalir
            // 
            this.PbxSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PbxSalir.Image = ((System.Drawing.Image)(resources.GetObject("PbxSalir.Image")));
            this.PbxSalir.Location = new System.Drawing.Point(284, 9);
            this.PbxSalir.Margin = new System.Windows.Forms.Padding(4);
            this.PbxSalir.Name = "PbxSalir";
            this.PbxSalir.Size = new System.Drawing.Size(28, 28);
            this.PbxSalir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbxSalir.TabIndex = 3;
            this.PbxSalir.TabStop = false;
            this.PbxSalir.Click += new System.EventHandler(this.PbxSalir_Click);
            // 
            // LblLogin
            // 
            this.LblLogin.AutoSize = true;
            this.LblLogin.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblLogin.ForeColor = System.Drawing.Color.DarkGray;
            this.LblLogin.Location = new System.Drawing.Point(109, 9);
            this.LblLogin.Name = "LblLogin";
            this.LblLogin.Size = new System.Drawing.Size(90, 30);
            this.LblLogin.TabIndex = 0;
            this.LblLogin.Text = "LOGIN";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 507);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(322, 50);
            this.panel2.TabIndex = 0;
            // 
            // LblLogoEmpresa
            // 
            this.LblLogoEmpresa.AutoSize = true;
            this.LblLogoEmpresa.BackColor = System.Drawing.Color.Transparent;
            this.LblLogoEmpresa.Font = new System.Drawing.Font("Broadway", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblLogoEmpresa.ForeColor = System.Drawing.Color.Olive;
            this.LblLogoEmpresa.Location = new System.Drawing.Point(73, 76);
            this.LblLogoEmpresa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblLogoEmpresa.Name = "LblLogoEmpresa";
            this.LblLogoEmpresa.Size = new System.Drawing.Size(193, 113);
            this.LblLogoEmpresa.TabIndex = 0;
            this.LblLogoEmpresa.Text = "EV";
            // 
            // LblRheagerCode
            // 
            this.LblRheagerCode.AutoSize = true;
            this.LblRheagerCode.BackColor = System.Drawing.Color.Transparent;
            this.LblRheagerCode.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRheagerCode.ForeColor = System.Drawing.SystemColors.Window;
            this.LblRheagerCode.Location = new System.Drawing.Point(51, 179);
            this.LblRheagerCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblRheagerCode.Name = "LblRheagerCode";
            this.LblRheagerCode.Size = new System.Drawing.Size(212, 22);
            this.LblRheagerCode.TabIndex = 0;
            this.LblRheagerCode.Text = "E S V A L H O L D I N G";
            // 
            // TxtUserName
            // 
            this.TxtUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(47)))), ((int)(((byte)(66)))));
            this.TxtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtUserName.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtUserName.ForeColor = System.Drawing.Color.DarkGray;
            this.TxtUserName.Location = new System.Drawing.Point(46, 293);
            this.TxtUserName.Name = "TxtUserName";
            this.TxtUserName.Size = new System.Drawing.Size(229, 30);
            this.TxtUserName.TabIndex = 2;
            this.TxtUserName.Text = "USUARIO";
            this.TxtUserName.Enter += new System.EventHandler(this.TxtUserName_Enter);
            this.TxtUserName.Leave += new System.EventHandler(this.TxtUserName_Leave);
            // 
            // TxtPassword
            // 
            this.TxtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(47)))), ((int)(((byte)(66)))));
            this.TxtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtPassword.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtPassword.ForeColor = System.Drawing.Color.DarkGray;
            this.TxtPassword.Location = new System.Drawing.Point(46, 346);
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new System.Drawing.Size(229, 30);
            this.TxtPassword.TabIndex = 3;
            this.TxtPassword.Text = "CONTRASEÑA";
            this.TxtPassword.Enter += new System.EventHandler(this.TxtPassword_Enter);
            this.TxtPassword.Leave += new System.EventHandler(this.TxtPassword_Leave);
            // 
            // BtnAcceder
            // 
            this.BtnAcceder.ActiveBorderThickness = 1;
            this.BtnAcceder.ActiveCornerRadius = 20;
            this.BtnAcceder.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.BtnAcceder.ActiveForecolor = System.Drawing.Color.White;
            this.BtnAcceder.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.BtnAcceder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(38)))), ((int)(((byte)(70)))));
            this.BtnAcceder.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnAcceder.BackgroundImage")));
            this.BtnAcceder.ButtonText = "ACCEDER";
            this.BtnAcceder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAcceder.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAcceder.ForeColor = System.Drawing.Color.DarkGray;
            this.BtnAcceder.IdleBorderThickness = 1;
            this.BtnAcceder.IdleCornerRadius = 20;
            this.BtnAcceder.IdleFillColor = System.Drawing.Color.Black;
            this.BtnAcceder.IdleForecolor = System.Drawing.Color.DarkKhaki;
            this.BtnAcceder.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.BtnAcceder.Location = new System.Drawing.Point(46, 401);
            this.BtnAcceder.Margin = new System.Windows.Forms.Padding(5);
            this.BtnAcceder.Name = "BtnAcceder";
            this.BtnAcceder.Size = new System.Drawing.Size(229, 64);
            this.BtnAcceder.TabIndex = 1;
            this.BtnAcceder.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BtnAcceder.Click += new System.EventHandler(this.BtnAcceder_Click);
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(38)))), ((int)(((byte)(70)))));
            this.ClientSize = new System.Drawing.Size(322, 557);
            this.Controls.Add(this.BtnAcceder);
            this.Controls.Add(this.TxtPassword);
            this.Controls.Add(this.TxtUserName);
            this.Controls.Add(this.LblRheagerCode);
            this.Controls.Add(this.LblLogoEmpresa);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmLogin";
            this.Opacity = 0.8D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmLogin";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbxSalir)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label LblLogin;
        private System.Windows.Forms.Label LblLogoEmpresa;
        private System.Windows.Forms.Label LblRheagerCode;
        private System.Windows.Forms.TextBox TxtUserName;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.PictureBox PbxSalir;
        private Bunifu.Framework.UI.BunifuThinButton2 BtnAcceder;
    }
}