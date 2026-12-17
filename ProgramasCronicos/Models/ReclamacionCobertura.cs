using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class ReclamacionCobertura
    {

        public string cdperson { get; set; }
        public string afiliado { get; set; }
        public string autorizacion { get; set; }
       public  string Nombre { get; set; }
        public string fecha { get; set; }
     
        public string estatus { get; set; }
        public string descripcion_estatus { get; set; }
        public string cobertura { get; set; }
        public string UserCrea { get; set; }
        public string nombreUser { get; set; }
        public string ind_telemedicina { get; set; }
        public string Telemedicina { get; set; }
        public string monto { get; set; }


    }
}