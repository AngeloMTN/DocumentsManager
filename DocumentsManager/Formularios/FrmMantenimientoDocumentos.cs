using DocumentsManager.Clases;
using DocumentsManager.Properties;
//using DocumentsManager.Reportes;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace DocumentsManager.Formularios
{
    public partial class FrmMantenimientoDocumentos : Form
    {
        private static readonly string rutaArchivo = Settings.Default.RutaDocumentoDigitalizado;
        public string nombreArchivo = null;
        public string opcion = null;
        public string folder = null;
        public string chek = null;
        public string nodHH = null;
        public string nodHHnew = null;
        public string archExt = null;

        readonly ClsQueryDocumentos sql = new ClsQueryDocumentos();
        public DataSet dsNodos = null;

        public FrmMantenimientoDocumentos()
        {
            InitializeComponent();

        }

        private void DgvDocumentos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int totalFilas = DgvDocumentos.Rows.Count - 2;
                int filaSeleccionada = DgvDocumentos.CurrentRow.Index;

                if (filaSeleccionada >= 0 && filaSeleccionada <= totalFilas)
                {
                    BtnModificar.Visible = true;
                    BtnEliminar.Visible = true;

                    DataGridViewRow fila = DgvDocumentos.Rows[e.RowIndex];
                    TxtId.Text = Convert.ToString(fila.Cells[1].Value).Trim();
                    TxtNombre.Text = Convert.ToString(fila.Cells[2].Value).Trim();
                    TxtReferencia.Text = Convert.ToString(fila.Cells[3].Value).Trim();
                    TxtUbicacionFisica.Text = Convert.ToString(fila.Cells[4].Value).Trim();
                    DtpFechaDocumento.Value = Convert.ToDateTime(fila.Cells[5].Value);
                    TxtArchivo.Text = Convert.ToString(fila.Cells[6].Value).Trim();
                    if (Convert.ToString(fila.Cells[7].Value).Trim() == "ACTIVO")
                        CmbEstado.SelectedIndex = 0;
                    else
                        CmbEstado.SelectedIndex = 1;
                    nodHH = Convert.ToString(fila.Cells[8].Value);
                    TxtExtencion.Text = Convert.ToString(fila.Cells[9].Value);
                    archExt = TxtExtencion.Text.Trim();
                    TvwCarpetas.ExpandAll();

                    DtpFechaDocumento.Enabled = false;
                    TxtNombre.Enabled = false;
                    TxtReferencia.Enabled = false;
                    TxtUbicacionFisica.Enabled = false;

                    //BtnVisualizar.Enabled = true;
                    BtnModificar.Visible = true;
                    BtnEliminar.Visible = true;

                    nombreArchivo = null;

                    var _Files = from file in new DirectoryInfo(rutaArchivo).GetFiles()
                                 where file.Name.Equals(Convert.ToString(fila.Cells[5].Value) + archExt)
                                 select file;

                    if (_Files.Count() == 0)
                    {
                        nombreArchivo = null;
                    }
                    else
                    {
                        nombreArchivo += Convert.ToString(fila.Cells[5].Value) + archExt;
                    }
                    //Cambio 2020-10-01
                    if (e.ColumnIndex != -1)
                    {
                        if (this.DgvDocumentos.Columns[e.ColumnIndex].Name == "boton")
                        {
                            if (TxtId.Text.Trim() != "")
                            {
                                string nomArch = TxtArchivo.Text.Trim() + archExt;
                                var _Imagen = from file in new DirectoryInfo(rutaArchivo).GetFiles()
                                             where file.Name.Equals(nomArch)
                                             select file;

                                if (_Imagen.Count() > 0)
                                {
                                    Process.Start(rutaArchivo + nomArch);
                                }
                                else
                                {
                                    MessageBox.Show("No existe Documento digitalizado...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    //--
                }
                else
                {
                    sql.LimpiarCampos(this, groupBox1);
                }
            }
        }

        private void FrmMantenimientoDocumentos_Load(object sender, EventArgs e)
        {
            TvwNodosCarpetas.HideSelection = false;
            TvwCarpetas.HideSelection = false;
            TvwCarpetasMasivo.HideSelection = false;

            //Corregido 2020-10-01
            DataGridViewButtonColumn botonVerFoto = new DataGridViewButtonColumn
            {
                HeaderText = "DOC",
                Name = "boton",
                Text = "Ver",
                UseColumnTextForButtonValue = true
            };
            DgvDocumentos.Columns.Add(botonVerFoto);
            //--

            DgvDocumentos.DataSource = sql.MostrarDatos();
            dsNodos = sql.CargarNodosCarpetas();
            CrearNodosDelPadre(0, null);
            CrearNodosPapa(0, null);
            CrearNodosPapaMasivo(0, null);
            //TvwNodosCarpetas.ExpandAll();

            BtnModificar.Visible = false;
            BtnEliminar.Visible = false;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;

            //BtnVisualizar.Enabled = false;

            DtpFechaDocumento.Value = Convert.ToDateTime("1900/01/01");
            CmbEstado.SelectedIndex = 0;
        }

        private void TxtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClsObtenerConexion.ValidarCaracteres(e);
        }

        private void TxtUbicacionFisica_KeyPress(object sender, KeyPressEventArgs e)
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
            BtnReportes.Visible = false;

            DtpFechaDocumento.Enabled = true;
            TxtNombre.Enabled = true;
            TxtReferencia.Enabled = true;
            TxtUbicacionFisica.Enabled = true;
            CmbEstado.Enabled = true;
            TxtFiltroNombre.Enabled = false;

            TxtId.Text = "";
            TxtArchivo.Text = "";
            DtpFechaDocumento.Value = Convert.ToDateTime("1900/01/01");
            TxtNombre.Text = "";
            TxtReferencia.Text = "";
            TxtUbicacionFisica.Text = "";
            CmbEstado.SelectedIndex = 0;
            TxtExtencion.Text = "";

        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (TxtId.Text.Trim() != "")
            {
                opcion = "upd";

                BtnNuevo.Visible = false;
                BtnEliminar.Visible = false;
                BtnGrabar.Visible = true;
                BtnCancelar.Visible = true;
                BtnModificar.Visible = false;
                BtnReportes.Visible = false;

                DtpFechaDocumento.Enabled = true;
                TxtNombre.Enabled = true;
                TxtReferencia.Enabled = true;
                TxtUbicacionFisica.Enabled = true;
                CmbEstado.Enabled = true;
                TxtFiltroNombre.Enabled = false;

            }
            else
            {
                MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Modificacion...", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (TxtId.Text.Trim() != "")
            {
                DialogResult resp = MessageBox.Show("Confirma que desea Eliminar el Documento...?", "", MessageBoxButtons.YesNo);
                if (resp == DialogResult.Yes)
                {
                    if (sql.Eliminar(TxtId.Text))
                    {
                        Computer myComputer = new Computer();
                        DgvDocumentos.DataSource = sql.MostrarDatos();
                        MessageBox.Show("Datos Eliminados OK...", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        //Validar que el archivo exista para poder eliminarlo
                        var _Files = from file in new DirectoryInfo(rutaArchivo).GetFiles()
                                     where file.Name.Equals(Convert.ToString(TxtArchivo.Text).Trim() + archExt)
                                     select file;

                        if (_Files.Count() > 0)
                        {
                            myComputer.FileSystem.DeleteFile(rutaArchivo + Convert.ToString(TxtArchivo.Text).Trim() + archExt);
                            MessageBox.Show("El archivo asociado " + TxtArchivo.Text.Trim() + archExt + " se Elimino OK...", "Eliminación Archivo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        sql.LimpiarCampos(this, groupBox1);
                        CmbEstado.SelectedIndex = 0;
                        DtpFechaDocumento.Value = Convert.ToDateTime("1900/01/01");
                        BtnFiltroBuscar.PerformClick();

                    }
                    else
                    {
                        MessageBox.Show("Error al Eliminar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Modificacion...", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnGrabar_Click(object sender, EventArgs e)
        {
            Computer myComputer = new Computer();
            if (opcion == "add")
            {
                string secMax = sql.SecuenciaId();
                if (secMax == "")
                    secMax = "0";

                Int32 secNew = Convert.ToInt32(secMax) + 1;
                string archivo = "D" + string.Format("{0:000000}", secNew);
                string estado = "";
                string extencion = "";

                if (CmbEstado.SelectedIndex == 0)
                    estado = "ACTIVO";
                else
                    estado = "INACTIVO";

                //Asignar el nombre correspondiente al archivo con su respectiva extención.
                OpenFileDialog ofd = new OpenFileDialog
                {
                    //Filter = "Archivos|*.pdf|Todos|*.*"
                    Filter = "Archivos Todos(*.*)|*.*"
                };
                var resultado = ofd.ShowDialog();
                if (resultado == DialogResult.OK)
                {
                    extencion = ofd.FileName.Substring(ofd.FileName.IndexOf("."));
                }

                if (sql.Insertar(secNew.ToString(),
                                 DtpFechaDocumento.Value,
                                 TxtNombre.Text,
                                 TxtReferencia.Text,
                                 TxtUbicacionFisica.Text,
                                 archivo,
                                 estado,
                                 nodHHnew,
                                 extencion))
                {
                    TxtId.Text = secNew.ToString();
                    TxtArchivo.Text = archivo;
                    DgvDocumentos.DataSource = sql.MostrarDatos();
                    MessageBox.Show("Datos Insertados OK...", "Inserción", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (resultado == DialogResult.OK)
                    {
                        //string extencion = ofd.FileName.Substring(ofd.FileName.IndexOf("."));
                        string nomArch = ofd.SafeFileName;
                        string oldName = ofd.FileName;
                        string newName = rutaArchivo + nomArch;

                        //Validar que el archivo NO exista en la carpeta DIGITALIZADOS para poder crearlo 
                        var _Files = from file in new DirectoryInfo(rutaArchivo).GetFiles()
                                        where file.Name.Equals(Convert.ToString(TxtArchivo.Text).Trim() + extencion)
                                        select file;

                        if (_Files.Count() == 0)
                        {
                            myComputer.FileSystem.MoveFile(oldName, newName);
                            myComputer.FileSystem.RenameFile(newName, archivo + extencion);
                            MessageBox.Show("El archivo se guardo OK...", "Creación Archivo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("El archivo [" + archivo + extencion + "ya existe en la carpeta DIGITALIZADOS, revisar con el administrador del sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se guardo el archivo...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Error al Insertar datos...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //cmbNivel1.Enabled = false;
            }

            if (opcion == "upd")
            {
                if (true)
                {

                }
                string estado;
                if (CmbEstado.SelectedIndex == 0)
                    estado = "ACTIVO";
                else
                    estado = "INACTIVO";


                if (sql.Actualizar(TxtId.Text,
                                   Convert.ToDateTime(DtpFechaDocumento.Value),
                                   TxtNombre.Text,
                                   TxtReferencia.Text,
                                   TxtUbicacionFisica.Text,
                                   estado,
                                   nodHHnew))
                {
                    DgvDocumentos.DataSource = sql.MostrarDatos();
                    MessageBox.Show("Datos Modificados OK...", "Modificación", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //Asignar el nombre correspondiente al archivo jpg
                    OpenFileDialog ofd = new OpenFileDialog
                    {
                        Filter = "Archivos|Todos|*.*"
                    };
                    var resultado = ofd.ShowDialog();

                    if (resultado == DialogResult.OK)
                    {
                        string extencion = ofd.FileName.Substring(ofd.FileName.IndexOf("."));
                        string nomArch = ofd.SafeFileName;
                        string oldName = ofd.FileName;
                        string newName = rutaArchivo + nomArch;

                        //Validar que el archivo no exista para poder crearlo en caso de que selecciono
                        //Cancelar en el cuadro de dialogo que se selecciona el documento
                        var _Files = from file in new DirectoryInfo(rutaArchivo).GetFiles()
                                     where file.Name.Equals(Convert.ToString(TxtArchivo.Text).Trim() + extencion)
                                     select file;

                        if (_Files.Count() == 0)
                        {
                            myComputer.FileSystem.MoveFile(oldName, newName);
                            myComputer.FileSystem.RenameFile(newName, TxtArchivo.Text.Trim() + extencion);
                            MessageBox.Show("El archivo se guardo OK...", "Creación Archivo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("El archivo [" + TxtArchivo.Text.Trim() + extencion + "] ya existe en la carpeta DIGITALIZADOS, revisar con el administrador del sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se guardo el Archivo...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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
            BtnReportes.Visible = true;

            DtpFechaDocumento.Enabled = false;
            TxtNombre.Enabled = false;
            TxtReferencia.Enabled = false;
            TxtUbicacionFisica.Enabled = false;
            CmbEstado.Enabled = false;
            TxtFiltroNombre.Enabled = true;
            opcion = "";

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            BtnNuevo.Visible = true;
            BtnEliminar.Visible = true;
            BtnGrabar.Visible = false;
            BtnCancelar.Visible = false;
            BtnModificar.Visible = true;
            BtnReportes.Visible = true;

            DtpFechaDocumento.Enabled = false;
            TxtNombre.Enabled = false;
            TxtReferencia.Enabled = false;
            TxtUbicacionFisica.Enabled = false;
            CmbEstado.Enabled = false;
            TxtFiltroNombre.Enabled = true;

            DtpFechaDocumento.Value = Convert.ToDateTime("1900/01/01");
            CmbEstado.SelectedIndex = 0;
            //Sirve para activar/desactivar el control TreeView de Carpetas en Mantenimiento
            opcion = "";
        }

        private void BtnReportes_Click(object sender, EventArgs e)
        {
        //    FrmReporteDocumentos rpt = new FrmReporteDocumentos();

        //    for (int i = 0; i < DgvDocumentos.Rows.Count - 1; i++)
        //    {
        //        ClsDatosDocumentos data = new ClsDatosDocumentos
        //        {
        //            DocId = Convert.ToInt32(DgvDocumentos.Rows[i].Cells[1].Value),
        //            DocNombre = Convert.ToString(DgvDocumentos.Rows[i].Cells[2].Value),
        //            DocReferencia = Convert.ToString(DgvDocumentos.Rows[i].Cells[3].Value),
        //            DocUbicacionFisica = Convert.ToString(DgvDocumentos.Rows[i].Cells[4].Value),
        //            DocFecha = Convert.ToString(DgvDocumentos.Rows[i].Cells[5].Value),
        //            DocArchivo = Convert.ToString(DgvDocumentos.Rows[i].Cells[6].Value),
        //            DocEstado = Convert.ToString(DgvDocumentos.Rows[i].Cells[7].Value),
        //            CarIdHijo = Convert.ToInt32(DgvDocumentos.Rows[i].Cells[8].Value)
        //        };

        //        rpt.Datos.Add(data);
        //    }
        //    rpt.ShowDialog();
        }

        private void BtnFiltroBuscar_Click(object sender, EventArgs e)
        {
            TvwNodosCarpetas.HideSelection = true;

            if (TxtFiltroNombre.Text != "")
                DgvDocumentos.DataSource = sql.Buscar(TxtFiltroNombre.Text);
            else
                DgvDocumentos.DataSource = sql.MostrarDatos();
        }

        //private void BtnVisualizar_Click(object sender, EventArgs e)
        //{
        //    if (TxtId.Text.Trim() != "")
        //    {
        //        string nomArch = TxtArchivo.Text.Trim() + archExt;
        //        var _Files = from file in new DirectoryInfo(rutaArchivo).GetFiles()
        //                     where file.Name.Equals(nomArch)
        //                     select file;

        //        if (_Files.Count() > 0)
        //        {
        //            Process.Start(rutaArchivo + nomArch);
        //        }
        //        else
        //        {
        //            MessageBox.Show("No existe la Imagen del Archivo...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Primero seleccione cualquier fila dando click para proceder con la Visualizacion...", "Ver Imagen", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }

        //}

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            if (nodHHnew != null)
            {
                BtnCargar.Visible = false;

                Computer myComputer = new Computer();
                LblTotalArchivos.Text = "";
                LbxListaArchivos.Items.Clear();

                using (var fldrDlg = new FolderBrowserDialog())
                {
                    if (fldrDlg.ShowDialog() == DialogResult.OK)
                    {
                        folder = fldrDlg.SelectedPath;

                        //Busca en todos los subdirectorios internos
                        //var _Files = from file in new DirectoryInfo(folder).GetFiles(chek, System.IO.SearchOption.AllDirectories)

                        //Solo busca en el directorio actual
                        var _Files = from file in new DirectoryInfo(folder).GetFiles("*.*")
                                     select file;

                        foreach (var file in _Files)
                        {
                            LbxListaArchivos.Items.Add(file);
                        }
                        LblTotalArchivos.Text = "Se Cargarán [ " + _Files.Count().ToString() + " ] Archivos";
                        if (_Files.Count() > 0)
                            BtnSubirBdd.Visible = true;
                        else
                            BtnCargar.Visible = true;
                    }
                    else
                    {
                        BtnCargar.Visible = true;
                    }
                }
            }
            else
            {
                MessageBox.Show("Primero seleccione la Carpeta Destino...", "Cargar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSubirBdd_Click(object sender, EventArgs e)
        {
            BtnSubirBdd.Visible = false;
            Computer myComputer = new Computer();
            foreach (var file in LbxListaArchivos.Items)
            {
                string secMax = sql.SecuenciaId();
                if (secMax == "")
                    secMax = "0";

                Int32 secNew = Convert.ToInt32(secMax) + 1;
                string archivo = "D" + string.Format("{0:000000}", secNew);
                string extencion = file.ToString().Substring(file.ToString().IndexOf("."));
                string nombreDoc = file.ToString().Substring(0, file.ToString().IndexOf("."));
                string rutaOrigen = folder + "\\";
                string oldName = folder + "\\" + file;
                string newName = rutaArchivo + archivo + extencion;
                string nomArch = file.ToString();

                if (sql.InsertarMasivo(secNew.ToString(),
                                 Convert.ToDateTime("1900/01/01"),
                                 nombreDoc,
                                 "",
                                 "",
                                 archivo,
                                 "ACTIVO", 
                                 nodHHnew,
                                 extencion))
                {
                    //Posiblemente se deba validar que no exista en la ruta destino (rutaArchivo)

                    //Busca el archivo en la ruta origen y en caso de que exista copia en la ruta destino.
                    var _Arch = from arch in new DirectoryInfo(rutaOrigen).GetFiles()
                                 where arch.Name.Equals(nomArch)
                                 select arch;

                    if (_Arch.Count() == 1)
                    {
                        myComputer.FileSystem.CopyFile(oldName, newName);
                    }
                    else
                    {
                        MessageBox.Show("No existe la Imagen del Archivo...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            MessageBox.Show("La Carga Masiva se guardo OK...", "Carga Masiva Archivos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LbxListaArchivos.Items.Clear();
            BtnCargar.Visible = true;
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
                    Text = dataRowCurrent["carNombre"].ToString().Trim(),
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

        private void TvwNodosCarpetas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //Recuperamos el nodo seleccionado para mostrar los elementos que estan contenidos en el.
            string nh = TvwNodosCarpetas.SelectedNode.Name.Trim();
            DgvDocumentos.DataSource = sql.BuscarNodosCarpetas(nh);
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
                    Text = dataRowCurrent["carNombre"].ToString().Trim(),
                    Name = dataRowCurrent["carIdHijo"].ToString().Trim()
                };

                //Si el parametro nodoPadre es nulo es porque es la primera llamada, son
                //los Nodos del primer nivel
                if (nodoPadre == null)
                    TvwCarpetas.Nodes.Add(nuevoNodo);
                else
                    nodoPadre.Nodes.Add(nuevoNodo);

                //Llamada recurrente al mismo metodo para agregar los nodos hijos
                CrearNodosPapa(Int32.Parse(dataRowCurrent["carIdHijo"].ToString()), nuevoNodo);
            }
        }

        private void TvwCarpetas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (opcion == "upd" || opcion == "add")
            {
                nodHHnew = TvwCarpetas.SelectedNode.Name.Trim();
            }
            else
            {
                TreeNode[] tvn = TvwCarpetas.Nodes.Find(nodHH, true);
                if (tvn != null && tvn.Length > 0)
                {
                    TvwCarpetas.SelectedNode = tvn[0];
                }
            }
        }

        public void CrearNodosPapaMasivo(int indicePadre, TreeNode nodoPadre)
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
                    Text = dataRowCurrent["carNombre"].ToString().Trim(),
                    Name = dataRowCurrent["carIdHijo"].ToString().Trim()
                };

                //Si el parametro nodoPadre es nulo es porque es la primera llamada, son
                //los Nodos del primer nivel
                if (nodoPadre == null)
                    TvwCarpetasMasivo.Nodes.Add(nuevoNodo);
                else
                    nodoPadre.Nodes.Add(nuevoNodo);

                //Llamada recurrente al mismo metodo para agregar los nodos hijos
                CrearNodosPapa(Int32.Parse(dataRowCurrent["carIdHijo"].ToString()), nuevoNodo);
            }
        }

        private void TvwCarpetasMasivo_AfterSelect(object sender, TreeViewEventArgs e)
        {
            nodHHnew = TvwCarpetasMasivo.SelectedNode.Name.Trim();
        }
    }
}
