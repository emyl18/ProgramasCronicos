using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Models
{
    public class ResumenActividad
    {
        public Actividades Header { get; set; }
        public List<Participantes> Partipante { get; set; }
        public bool ParticipantesConfigurados { get; set; }
        public ResumenActividad()
        {
            Header = new Actividades();
            Partipante = new List<Models.Participantes>();
            ParticipantesConfigurados = true;
        }
    }
}