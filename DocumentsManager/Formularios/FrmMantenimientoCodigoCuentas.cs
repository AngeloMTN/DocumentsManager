using DocumentsManager.Clases;
using System;
using System.Windows.Forms;

namespace DocumentsManager
{
    public partial class FrmMantenimientoCodigoCuentas : Form
    {
        readonly ClsQueryCodigoCuentas sql = new ClsQueryCodigoCuentas();

        public FrmMantenimientoCodigoCuentas()
        {
            InitializeComponent();
        }

        public string opcion = null;

        private void DgvCodigoCuentas_CellClick(object sender, DataGridViewCellEventArgs e)

        {
            if (e.RowIndex != -1)
            {
                int totalFilas = DgvCodigoCuentas.Rows.Count;
                int filaSeleccionada = DgvCodigoCuentas.CurrentRow.Index;
                if (filaSeleccionada >= 0 && filaSeleccionada != totalFilas - 1)
                {
                    DataGridViewRow fila = DgvCodigoCuentas.Rows[e.RowIndex];
                    TxtCodigo.Text = Convert.ToString(fila.Cells[0].Value);
                    TxtNombre.Text = Convert.ToString(fila.Cells[1].Value);

                    TxtNombre.Enabled = false;
                }
            }
        }

        private void FrmMantenimientoCodigoCuentas_Load(object sender, EventArgs e)
        {
            DgvCodigoCuentas.DataSource = sql.MostrarDatos();
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;

        }


        private void BtnFiltroBuscar_Click(object sender, EventArgs e)
        {
            if (TxtFiltroNombre.Text != "")
            {
                DgvCodigoCuentas.DataSource = sql.Buscar(TxtFiltroNombre.Text);
            }
            else
            {
                DgvCodigoCuentas.DataSource = sql.MostrarDatos();
            }

        }

        private void TxtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClsObtenerConexion.ValidarCaracteres(e);
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            opcion = "add";

            BtnNuevo.Visible = false;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = true;
            BtnCancelar.Visible = true;
            BtnModificar.Visible = false;

            TxtNombre.Enabled = true;

            TxtCodigo.Text = "";
            TxtNombre.Text = "";

        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            opcion = "upd";

            BtnNuevo.Visible = false;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = true;
            BtnCancelar.Visible = true;
            BtnModificar.Visible = false;

            TxtNombre.Enabled = true;

        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Confirma que desea Eliminar el Nivel...?", "", MessageBoxButtons.YesNo);
            if (resp == DialogResult.Yes)
            {
                if (sql.Eliminar(TxtCodigo.Text))
                {
                    DgvCodigoCuentas.DataSource = sql.MostrarDatos();

                    TxtCodigo.Text = "";
                    TxtNombre.Text = "";

                    MessageBox.Show("Datos Eliminados OK...", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al Eliminar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            BtnNuevo.Visible = true;
            BtnEliminar.Visible = true;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = true;

            TxtCodigo.Text = "";
            TxtNombre.Text = "";

            TxtNombre.Enabled = false;

        }

        private void BtnGrabar_Click(object sender, EventArgs e)
        {
            if (opcion == "add")
            {
                string secMax = sql.SecuenciaId();
                if (secMax == "")
                    secMax = "0";

                Int32 secNew = Convert.ToInt32(secMax) + 1;
                string newSec = String.Format("{0:000}", secNew);
                if (TxtNombre.Text.Trim() != "")
                {
                    if (sql.Insertar(newSec.ToString(), TxtNombre.Text))
                    {
                        DgvCodigoCuentas.DataSource = sql.MostrarDatos();
                        MessageBox.Show("Datos Insertados OK...", "Inserción", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Error al Insertar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Falta llenar datos, imposible Grabar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //cmbNivel1.Enabled = false;
            }

            if (opcion == "upd")
            {
                if (sql.Actualizar(TxtCodigo.Text, TxtNombre.Text))
                {
                    DgvCodigoCuentas.DataSource = sql.MostrarDatos();
                    MessageBox.Show("Datos Modificados OK...", "Modificación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al Modificar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            BtnNuevo.Visible = true;
            BtnEliminar.Visible = true;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = true;

            TxtCodigo.Text = "";
            TxtNombre.Text = "";

            TxtNombre.Enabled = false;

        }
    }
}
