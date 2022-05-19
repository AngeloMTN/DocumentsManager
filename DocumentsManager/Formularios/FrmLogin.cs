using DocumentsManager.Clases;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace DocumentsManager.Formularios
{
    public partial class FrmLogin : Form
    {
        readonly ClsQueryLogin sql = new ClsQueryLogin();

        public FrmLogin()
        {
            InitializeComponent();
        }
        [DllImport("user32.Dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.Dll", EntryPoint = "ReleaseCapture")]
        private extern static void SendMessage(System.IntPtr hund, int wmsg, int uparam, int lparam);

        private void TxtUserName_Enter(object sender, EventArgs e)
        {
            if (TxtUserName.Text == "USUARIO")
            {
                TxtUserName.Text = "";
                TxtUserName.ForeColor = Color.LightGray;
            }
        }

        private void PbxSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TxtUserName_Leave(object sender, EventArgs e)
        {
            if (TxtUserName.Text == "")
            {
                TxtUserName.Text = "USUARIO";
                TxtUserName.ForeColor = Color.DimGray;
            }
        }

        private void TxtPassword_Enter(object sender, EventArgs e)
        {
            if (TxtPassword.Text == "CONTRASEÑA")
            {
                TxtPassword.Text = "";
                TxtPassword.ForeColor = Color.LightGray;
                TxtPassword.UseSystemPasswordChar = true;
            }
        }

        private void TxtPassword_Leave(object sender, EventArgs e)
        {
            if (TxtPassword.Text == "")
            {
                TxtPassword.Text = "CONTRASEÑA";
                TxtPassword.ForeColor = Color.DimGray;
                TxtPassword.UseSystemPasswordChar = false;
            }
        }

        private void BtnAcceder_Click(object sender, EventArgs e)
        {
            string loginOk = sql.Buscar(TxtUserName.Text, TxtPassword.Text);
            if (loginOk != null)
            {
                //Cargar el menu principal
                FrmMainMenu mainMenu = new FrmMainMenu(TxtUserName.Text.Trim());
                //FrmMenuPrincipal mainMenu = new FrmMenuPrincipal();
                mainMenu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o Contraseña incorrecto...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
