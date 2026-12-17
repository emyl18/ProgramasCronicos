using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Areas.GestionAfiliados.Models
{
    public class CandidatoPrograma
    {
        public int id { get; set; } 
        public string prestador { get; set; }
        public string descripcion { get; set; }
        public string estatus { get; set; }
        public string usuario { get; set; }
        public string fecha {  get; set; }
        public string usuario_actualiza { get; set; } 
        public string fecha_actualiza { get; set;}
        public int cantidad { get; set; }
        public int cantidad_acepto { get; set; }

        public double porciento { get; set; }   
        

    }
}