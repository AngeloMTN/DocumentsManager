using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentsManager.Clases
{
    class ClsDatosVacacionesSolicitud
    {
        public Int32 VacId { get; set; }
        public string EplCedula { get; set; }
        public string EplNombre { get; set; }
        public DateTime EplFechaEntrada { get; set; }
        public string EplAntiguedad { get; set; }
        public DateTime VacFechaDesde { get; set; }
        public DateTime VacFechaHasta { get; set; }
        public Decimal VacDiasPendiente { get; set; }
        public Decimal VacDiasTomados { get; set; }
        public Decimal VacDiasSaldo { get; set; }
        public string VacObservaciones { get; set; }
        public Int32 VacDiasAdiPorAnio { get; set; }
        public string EmpRuc { get; set; }
        public string EmpNombre { get; set; }
        public DateTime VacFechaProceso { get; set; }
    }
}
