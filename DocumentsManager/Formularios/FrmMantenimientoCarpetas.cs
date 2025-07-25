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
            //RecargarTreeView(opcion);

            dsNodos = sql.CargarNodosCarpetas();
            CrearNodosDelPadre(0, null);
            CrearNodosPapa(0, null);


            //Al abandonar el control TreeView queda seleccionado el Nodo (Carpeta) 
            TvwNodosCarpetas.HideSelection = false;

            BtnNuevo.Visible = true;
            BtnModificar.Visible = false;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;

            GbxCarpeta.Visible = false;

            TxtNodoPadre.Enabled = false;
            TxtNodoHijo.Enabled = false;
            TxtNombre.Enabled = false;
        }

        private void TvwNodosCarpetas_Click(object sender, EventArgs e)
        {
            if (opcion == "add")
            {
                BtnModificar.Visible = false;
                BtnEliminar.Visible = false;
            }
            else
            {
                BtnModificar.Visible = true;
                BtnEliminar.Visible = true;
                BtnCancelar.Visible = true;
            }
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
                {
                    TvwNodosCarpetas.Nodes.Add(nuevoNodo);
                }

                else
                    nodoPadre.Nodes.Add(nuevoNodo);

                //Llamada recurrente al mismo metodo para agregar los nodos hijos
                CrearNodosDelPadre(Int32.Parse(dataRowCurrent["carIdHijo"].ToString()), nuevoNodo);
            }
        }

        public void CrearNodosPapa(int indicePadre, TreeNode nodoPadre)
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
                {
                    TvwCarpetas.Nodes.Add(nuevoNodo);
                }

                else
                    nodoPadre.Nodes.Add(nuevoNodo);

                //Llamada recurrente al mismo metodo para agregar los nodos hijos
                CrearNodosPapa(Int32.Parse(dataRowCurrent["carIdHijo"].ToString()), nuevoNodo);
            }
        }


        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(1);

            opcion = "add";

            BtnNuevo.Visible = false;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = true;
            BtnCancelar.Visible = true;
            BtnModificar.Visible = false;
            GbxCarpeta.Visible = true;
            TvwCarpetas.HideSelection = false;

            RbtRaiz.Checked = true;
            RbtRama.Checked = false;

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
                //Validar que no exista el codigo que se va a borrar en la tabla Documentos
                //int nroFilas = sql.Relacionados(TxtNodoPadre.Text);
                int nroFilas = sql.Relacionados(TxtNodoHijo.Text);
                if (nroFilas == 0)
                {
                    if (sql.Eliminar(TxtNodoPadre.Text, TxtNodoHijo.Text))
                    {
                        RecargarNodosCarpetasTreeView(opcion);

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
            BtnCancelar.PerformClick();
        }

        private void BtnGrabar_Click(object sender, EventArgs e)
        {
            if (TxtNombre.Text.Trim() != "")
            {
                if (opcion == "add")
                {
                    if (sql.Insertar(TxtNodoPadre.Text, TxtNodoHijo.Text, TxtNombre.Text))
                    {
                        RecargarNodosCarpetasTreeView(opcion);
                        MessageBox.Show("Datos Insertados OK...", "Inserción", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        tabControl1.SelectTab(0);
                    }
                    else
                    {
                        MessageBox.Show("Error al Insertar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                if (opcion == "upd")
                {
                    if (sql.Actualizar(TxtNodoPadre.Text, TxtNodoHijo.Text, TxtNombre.Text))
                    {
                        RecargarNodosCarpetasTreeView(opcion);

                        MessageBox.Show("Datos Modificados OK...", "Modificación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Error al Modificar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                BtnNuevo.Visible = true;
                BtnEliminar.Visible = false;
                BtnGrabar.Visible = false;
                BtnCancelar.Visible = false;
                BtnModificar.Visible = false;
                GbxCarpeta.Visible = false;
                RbtRaiz.Checked = false;
                RbtRama.Checked = false;

                TxtNodoPadre.Enabled = false;
                TxtNodoHijo.Enabled = false;
                TxtNombre.Enabled = false;

                TxtNodoPadre.Text = "";
                TxtNodoHijo.Text = "";
                TxtNombre.Text = "";
                opcion = "";

            }
            else
            {
                MessageBox.Show("Falta llenar nombre de la Carpeta, Imposible Grabar...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            BtnNuevo.Visible = true;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = false;
            GbxCarpeta.Visible = false;

            TxtNodoPadre.Enabled = false;
            TxtNodoHijo.Enabled = false;
            TxtNombre.Enabled = false;

            TxtNodoPadre.Text = "";
            TxtNodoHijo.Text = "";
            TxtNombre.Text = "";
            opcion = "";
            tabControl1.SelectTab(0);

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

        private void RecargarNodosCarpetasTreeView(string opcion)
        {
            TvwNodosCarpetas.Nodes.Clear();
            TvwCarpetas.Nodes.Clear();

            dsNodos = sql.CargarNodosCarpetas();

            CrearNodosPapa(0, null);
            TvwCarpetas.ExpandAll();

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
            TxtNombre.Text = "";
        }

        private void RbtRama_CheckedChanged(object sender, EventArgs e)
        {
            if (TvwCarpetas.SelectedNode == null)
            {
                MessageBox.Show("Primero seleccione una Carpeta para poder crear la Sub-Carpeta...", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RbtRama.Checked = false;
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

        private void TvwCarpetas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string np = TvwCarpetas.SelectedNode.Text.Trim();
            string[] valores = np.Split('|');
            nodPP = valores[0].Substring(1);
            nodHH = TvwCarpetas.SelectedNode.Name.Trim();
            TxtNodoPadre.Text = nodPP.Trim();
            TxtNodoHijo.Text = nodHH.Trim();
            TxtNombre.Text = np.Substring(np.IndexOf(']') + 1).Trim();

            //if (TvwCarpetas.SelectedNode == null)
            //{
            //    MessageBox.Show("Primero seleccione una Carpeta para poder crear la Sub-Carpeta...", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    RbtRama.Checked = false;
            //}
            //else
            //{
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
            //}
        }
    }
}
