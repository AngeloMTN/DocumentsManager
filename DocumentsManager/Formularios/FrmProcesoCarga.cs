using DocumentsManager.Clases;
using System;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Drawing;

namespace DocumentsManager.Formularios
{
    public partial class FrmProcesoCarga : Form
    {
        readonly ClsQueryProcesoCarga sql = new ClsQueryProcesoCarga();
        public FrmProcesoCarga()
        {
            InitializeComponent();
        }

        private void DgvMovimientos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (this.DgvMovimientos.Columns[e.ColumnIndex].Name == "movEstado")
            {
                if (Convert.ToString(e.Value) != "")
                {
                    if (Convert.ToString(e.Value) != "PROCESO OK")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.BackColor = Color.Orange;
                    }
                }
            }
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folder = new FolderBrowserDialog();
            string ruta = null;
            if (folder.ShowDialog() == DialogResult.OK)
            {
                ruta = folder.SelectedPath;
            }

            if (ruta is null)
            {
                //Cuando se selecciona cancelar en el explorador
                MessageBox.Show("Error al seleccionar la Carpeta...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string fileMov = "";
                string fileBus = "";
                for (int i = 0; i < Directory.EnumerateFiles(ruta).Count(); i++)
                {
                    FileInfo k = new FileInfo(Directory.GetFiles(ruta)[i]);
                    if (k.Name == "Movimientos.csv")
                    {
                        fileMov = ruta + "\\" + k.Name;
                    }
                    if (k.Name == "Busqueda.csv")
                    {
                        fileBus = ruta + "\\" + k.Name;
                    }
                }

                if (fileMov == "" && fileBus == "")
                {
                    MessageBox.Show("Los archivos Movimientos.csv y Busqueda.csv No existen en la carpeta seleccionada...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (fileMov != "" && fileBus == "")
                    {
                        MessageBox.Show("El archivo Movimientos.csv No existen en la carpeta seleccionada...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        if (fileMov == "" && fileBus != "")
                        {
                            MessageBox.Show("El archivo Busqueda.csv No existen en la carpeta seleccionada...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                string validarOk = sql.ValidarArchivo(fileMov);
                if (validarOk == "YaExiste")
                {
                    MessageBox.Show("El período a cargarse Ya existe en la Base de Datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string leerOk = sql.LeerArchivo(DgvMovimientos, DgvBusqueda, fileMov);
                var valores = leerOk.Split('|');
                TxtTotalRegistros.Text = valores[0];
                TxtTotalValores.Text = Double.Parse(valores[1]).ToString("$#,###.00");
                TxtTotalRegistrosOk.Text = valores[2];
                TxtTotalValoresOk.Text = Double.Parse(valores[3]).ToString("$#,###.00");
                LblTotRegErr.Text = "Error(es): " + valores[4];

                _ = sql.LeerArchivo(DgvMovimientos, DgvBusqueda, fileBus);

                BtnGrabar.Visible = true;
                BtnCargar.Visible = false;
            }
        }

        private void BtnGrabar_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Confirma que desea Realizar la Carga...?", "Cargar a la BDD", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resp == DialogResult.Yes)
            {
                string CargaOk = sql.CargarArchivoMovimientos(DgvMovimientos);
                MessageBox.Show("Se cargaron [ " + (CargaOk) + " ] Registros", "Carga", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnGrabar.Visible = false;
                BtnCargar.Visible = true;
                TxtTotalValoresOk.Text = "";
                TxtTotalRegistrosOk.Text = "";
                DgvBusqueda.Rows.Clear();
                DgvMovimientos.Rows.Clear();
            }

        }
    }
}
