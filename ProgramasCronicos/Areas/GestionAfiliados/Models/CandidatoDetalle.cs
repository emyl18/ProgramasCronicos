using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Areas.GestionAfiliados.Models
{
    public class CandidatoDetalle
    {
        public int id { get; set; }
        public int id_candidato_programa { get; set; }
        public string cdperson { get; set; }
        public string identificacion { get; set; }
        public string afiliado { get; set; }
        public string telefono { get; set; }
        public string comentario { get; set; }
        public string estatus { get; set; }
        public string usuario { get; set; }
        public string fecha { get; set; }
        public string usuario_actualiza { get; set; }
        public string fecha_actualiza { get; set; }
        public string diagnostico { get; set; }

    }
}