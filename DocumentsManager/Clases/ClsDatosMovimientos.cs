using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentsManager.Clases
{
    public class ClsDatosMovimientos
    {
        public Int32 MovId { get; set; }
        public string MovCodigo { get; set; }
        public DateTime MovFecha { get; set; }
        public string MovBanco { get; set; }
        public string MovCuenta { get; set; }
        public string MovBeneficiario { get; set; }
        public double MovValor { get; set; }
        public string MovEstado { get; set; }
        public string MovReferencia { get; set; }
        public Int32 MovIdOrden { get; set; }
        public string CctNombre { get; set; }
        public string MovDescripcion { get; set; }
        public Int32 MovNroRefBco { get; set; }
        public string MovCedula { get; set; }

    }
}
