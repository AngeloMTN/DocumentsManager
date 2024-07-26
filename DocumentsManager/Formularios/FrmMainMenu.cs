using System;
using System.Windows.Forms;

namespace DocumentsManager.Formularios
{
    public partial class FrmMainMenu : Form
    {
        public FrmMainMenu(string usuario)
        {
            InitializeComponent();
            PersonalizarDisenio();

            ////if (usuario == "contabilidad")
            ////{
            ////    BtnDocumentos.Enabled = false;
            ////    BtnBancos.Enabled = false;
            ////    BtnActivosFijos.Enabled = false;
            ////}
        }

        private void PbxSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PbxMinimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void PbxMenuSidebar_Click(object sender, EventArgs e)
        {
            //if(BnfGradientPanel.Width == 180)
            //{
            //    BnfGradientPanel.Width = 50;
            //    PnlSidebarWraper.Width = 68;
            //    BnfLineSidebar.Width = 40;
            //}
            //else
            //{
            //    BnfGradientPanel.Width = 180;
            //    PnlSidebarWraper.Width = 200;
            //    BnfLineSidebar.Width = 172;
            //}
        }

        private void AbrirFormularioHijo(object formhijo)
        {
            if (this.PnlWraper.Controls.Count > 0)
                this.PnlWraper.Controls.RemoveAt(0);
            Form fh = formhijo as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.PnlWraper.Controls.Add(fh);
            this.PnlWraper.Tag = fh;
            fh.Show();
        }

        private void PersonalizarDisenio()
        {
            //PnlBancosSubMenu.Visible = false;
            PnlTablasSubMenu.Visible = false;
        }

        private void OcultarSubMenu()
        {
            //if (PnlBancosSubMenu.Visible == true)
            //    PnlBancosSubMenu.Visible = false;
            if (PnlTablasSubMenu.Visible == true)
                PnlTablasSubMenu.Visible = false;
        }

        private void MostrarSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                OcultarSubMenu();
                subMenu.Visible = true;
            }
            else
                subMenu.Visible = false;
        }


        ////private void BtnDocumentos_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoDocumentos());
        ////    //AbrirFormularioHijo(new FrmNodosCarpetas());
        ////}

        ////private void BtnBancos_Click(object sender, EventArgs e)
        ////{
        ////    MostrarSubMenu(PnlBancosSubMenu);
        ////}

        ////private void BtnMovimientos_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoMovimientos());
        ////    OcultarSubMenu();
        ////}

        ////private void BtnCargarArchivo_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmProcesoCarga());
        ////    OcultarSubMenu();
        ////}

        private void BtnActivosFijos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmMantenimientoActivosFijos());
            OcultarSubMenu();
        }

        ////private void BtnPrestamos_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoPrestamos());
        ////    OcultarSubMenu();
        ////}

        ////private void BtnVacaciones_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoVacaciones());
        ////    OcultarSubMenu();
        ////}

        private void BtnTablas_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(PnlTablasSubMenu);
        }

        ////private void BtnCarpetas_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoCarpetas());
        ////    OcultarSubMenu();
        ////}

        ////private void BtnCodigoCuentas_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoCodigoCuentas());
        ////    OcultarSubMenu();
        ////}

        ////private void BtnAreas_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoAreas());
        ////    OcultarSubMenu();
        ////}

        private void BtnEmpleados_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmMantenimientoEmpleados());
            OcultarSubMenu();
        }

        ////private void BtnEmpresas_Click(object sender, EventArgs e)
        ////{
        ////    AbrirFormularioHijo(new FrmMantenimientoEmpresas());
        ////    OcultarSubMenu();
        ////}

        private void BtnPlanCuentas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmMantenimientoPlanCuentas());
            OcultarSubMenu();
        }

        private void BtnProveedores_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmMantenimientoProveedores());
            OcultarSubMenu();
        }

        ////private void BtnUsuarios_Click(object sender, EventArgs e)
        ////{
        ////    //AbrirFormularioHijo(new FrmMantenimientoUsuarios());
        ////}
    }
}
