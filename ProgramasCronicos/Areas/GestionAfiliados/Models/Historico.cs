using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Areas.GestionAfiliados.Models
{
    public class Historico
    {
        public int id { get; set; }
        public string id_candidato_programa { get; set; }
        public string cdperson { get; set; }
        public string afiliado { get; set; }
        public string prestador { get; set; }
        public string telefono { get; set; }
        public string comentario { get; set; }
        public string estatus { get; set; }
        public string usuario { get; set; }
        public string fecha { get; set; }
    }
}