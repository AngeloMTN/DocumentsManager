using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentsManager.Clases
{
    public class ClsDatosDocumentos
    {
        public Int32 DocId { get; set; }
        public string DocFecha { get; set; }
        public string DocNombre { get; set; }
        public string DocReferencia { get; set; }
        public string DocUbicacionFisica { get; set; }
        public string DocArchivo { get; set; }
        public string DocEstado { get; set; }
        public Int32 CarIdHijo { get; set; }
        public string DocExtencion { get; set; }

    }
}
