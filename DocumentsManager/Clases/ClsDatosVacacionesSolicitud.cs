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
        public string EplAniosAntiguedad { get; set; }
        public DateTime VacFechaSalida { get; set; }
        public DateTime VacFechaRetorno { get; set; }
        public Int32 VacDiasPendiente { get; set; }
        public Int32 VacDiasTomados { get; set; }
        public string VacObservaciones { get; set; }
        public DateTime VacFechaProceso { get; set; }

    }
}
