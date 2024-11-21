using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentsManager.Clases
{
    public class ClsDatosActivosFijos
    {
        public Int32 ActId { get; set; }
        public string ActCodBarra { get; set; }
        public string ActArchivo { get; set; }
        public Int32 ActCantidad { get; set; }
        public string ActNombre { get; set; }
        public string ActReferencia { get; set; }
        public string ActObservaciones { get; set; }
        public Int32 AreId { get; set; }
        public string AreNombre { get; set; }
        public string PctCuenta { get; set; }
        public string PctNombre { get; set; }
        public string EplCedula { get; set; }
        public string EplNombre { get; set; }
        public string ActFactura { get; set; }
        public string ActFechaCompra { get; set; }
        public string ProRuc { get; set; }
        public string ProNombre { get; set; }
        public double ActValorBase0 { get; set; }
        public double ActValorBaseIva { get; set; }
        public double ActPctjeIva { get; set; }
        public double ActValorIva { get; set; }
        public double ActValorTotal { get; set; }
        public double ActDepreDiaria { get; set; }
        public double ActDepreAcumulada { get; set; }
        public double ActValorActual { get; set; }
        public string ActFinVidaUtil { get; set; }
        public string ActFechaCorteDepre { get; set; }
        public string ActDepreciable { get; set; }
        public string ActEstado { get; set; }
        public Int32 EmpId { get; set; }
        public string EmpNombre { get; set; }
    }
}
