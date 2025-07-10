using DocumentsManager.Clases;
using System;
using System.Data;
using System.Windows.Forms;

namespace DocumentsManager.Formularios
{
    public partial class FrmMantenimientoCarpetas : Form
    {
        readonly ClsQueryCarpetas sql = new ClsQueryCarpetas();
        public DataSet dsNodos = null;
        public string nodPP = null;
        public string nodHH = null;
        public string opcion = null;
        public string secNew = null;

        public FrmMantenimientoCarpetas()
        {
            InitializeComponent();
        }

        private void TxtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClsObtenerConexion.ValidarCaracteres(e);
        }

        private void FrmMantenimientoCarpetas_Load(object sender, EventArgs e)
        {
            RecargarTreeView(opcion);

            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            GbxCarpeta.Visible = false;

            TxtNodoPadre.Enabled = false;
            TxtNodoHijo.Enabled = false;
            TxtNombre.Enabled = false;
        }

        public void CrearNodosDelPadre(int indicePadre, TreeNode nodoPadre)
        {
            //Creamos un DataView con los Nodos Hijos que dependen del Nodo Padre pasado como parametro
            DataView dataViewHijos = new DataView(dsNodos.Tables["Nodos"])
            {
                RowFilter = dsNodos.Tables["Nodos"].Columns["carIdPadre"].ColumnName + " = " + indicePadre
            };
            //Agregamos el TreeView los Nodos Hijos que se han obtenido
            foreach (DataRowView dataRowCurrent in dataViewHijos)
            {
                TreeNode nuevoNodo = new TreeNode
                {
                    Text = "[" + dataRowCurrent["carIdPadre"].ToString().Trim() + "|" +
                           dataRowCurrent["carIdHijo"].ToString().Trim() + "]   " +
                           dataRowCurrent["carNombre"].ToString().Trim(),
                    Name = dataRowCurrent["carIdHijo"].ToString().Trim()
                };

                //Si el parametro nodoPadre es nulo es porque es la primera llamada, son
                //los Nodos del primer nivel
                if (nodoPadre == null)
                    TvwNodosCarpetas.Nodes.Add(nuevoNodo);
                else
                    nodoPadre.Nodes.Add(nuevoNodo);

                //Llamada recurrente al mismo metodo para agregar los nodos hijos
                CrearNodosDelPadre(Int32.Parse(dataRowCurrent["carIdHijo"].ToString()), nuevoNodo);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            opcion = "add";

            BtnNuevo.Visible = false;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = true;
            BtnCancelar.Visible = true;
            BtnModificar.Visible = false;
            GbxCarpeta.Visible = true;

            RecargarTreeView(opcion);

            TvwNodosCarpetas.CollapseAll();

            string chek;
            if (RbtRaiz.Checked == true)
                chek = "Raiz";
            else
                chek = "Rama";

            string secMax = sql.Secuencial(chek);
            if (secMax == "")
                secMax = "0";

            Int32 secNew = Convert.ToInt32(secMax) + 1;
            TxtNodoPadre.Text = "0";
            TxtNodoHijo.Text = secNew.ToString();
            TxtNombre.Text = "";
            TxtNombre.Enabled = true;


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
                //Validar que no exista el codigo que se va a borrar el la tabla Documentos
                int nroFilas = sql.Relacionados(TxtNodoPadre.Text);
                if (nroFilas == 0)
                {
                    if (sql.Eliminar(TxtNodoPadre.Text, TxtNodoHijo.Text))
                    {
                        RecargarTreeView(opcion);

                        TxtNodoPadre.Text = "";
                        TxtNodoHijo.Text = "";
                        TxtNombre.Text = "";

                        MessageBox.Show("Datos Eliminados OK...", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Error al Eliminar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                    MessageBox.Show("Error: No se puede Eliminar porque existe registro(s) Relacionados en la tabla Documentos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGrabar_Click(object sender, EventArgs e)
        {
            if (opcion == "add")
            {
                //string secMax = "";
                //if (secMax == "")
                //    secMax = "0";

                //Int32 secNew = Convert.ToInt32(secMax) + 1;
                //string newSec = String.Format("{0:000}", secNew);
                if (TxtNombre.Text.Trim() != "")
                {
                    if (sql.Insertar(TxtNodoPadre.Text, TxtNodoHijo.Text, TxtNombre.Text))
                    {
                        RecargarTreeView(opcion);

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
                if (sql.Actualizar(TxtNodoPadre.Text, TxtNodoHijo.Text, TxtNombre.Text))
                {
                    RecargarTreeView(opcion);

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

            TxtNodoPadre.Enabled = false;
            TxtNodoHijo.Enabled = false;
            TxtNombre.Enabled = false;

            TxtNodoPadre.Text = "";
            TxtNodoHijo.Text = "";
            TxtNombre.Text = "";
            opcion = "";

            RecargarTreeView(opcion);

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            BtnNuevo.Visible = true;
            BtnEliminar.Visible = true;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = true;
            GbxCarpeta.Visible = false;

            TxtNodoPadre.Enabled = false;
            TxtNodoHijo.Enabled = false;
            TxtNombre.Enabled = false;

            TxtNodoPadre.Text = "";
            TxtNodoHijo.Text = "";
            TxtNombre.Text = "";

            RecargarTreeView(opcion);

        }


        private void TvwNodosCarpetas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string np = TvwNodosCarpetas.SelectedNode.Text.Trim();
            string[] valores = np.Split('|');
            nodPP = valores[0].Substring(1);
            nodHH = TvwNodosCarpetas.SelectedNode.Name.Trim();
            TxtNodoPadre.Text = nodPP.Trim();
            TxtNodoHijo.Text = nodHH.Trim();
            TxtNombre.Text = np.Substring(np.IndexOf(']') + 1).Trim();
        }

        private void RecargarTreeView(string opcion)
        {
            TvwNodosCarpetas.Nodes.Clear();
            dsNodos = sql.CargarNodosCarpetas(opcion);
            CrearNodosDelPadre(0, null);
            TvwNodosCarpetas.ExpandAll();

        }

        private void RbtRaiz_CheckedChanged(object sender, EventArgs e)
        {
            string chek;
            if (RbtRaiz.Checked == true)
                chek = "Raiz";
            else
                chek = "Rama";

            string secMax = sql.Secuencial(chek);
            if (secMax == "")
                secMax = "0";

            Int32 secNew = Convert.ToInt32(secMax) + 1;

            TxtNodoPadre.Text = "0";
            TxtNodoHijo.Text = secNew.ToString();

        }

        private void RbtRama_CheckedChanged(object sender, EventArgs e)
        {
            if (TvwNodosCarpetas.SelectedNode == null)
            {
                MessageBox.Show("Primero seleccione una carpeta padre...", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string chek;
                if (RbtRaiz.Checked == true)
                    chek = "Raiz";
                else
                    chek = "Rama";

                string secMax = sql.Secuencial(chek);
                if (secMax == "")
                    secMax = "0";

                Int32 secNew = Convert.ToInt32(secMax) + 1;

                TxtNodoPadre.Text = nodHH;
                TxtNodoHijo.Text = secNew.ToString();
                TxtNombre.Text = "";
            }
        }

    }
}
