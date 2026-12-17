using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Models
{
    public class Inscripcion
    {
        public string id { get; set; }
        public string nombre { get; set; }
        public string tipoCarrera { get; set; }
        public string telefono { get; set; }
        public string cedula { get; set; }
        public string talla { get; set; }
        public string tiposangre { get; set; }
        public string telefonoEmergencia { get; set; }
        public string informacionAdicional { get; set; }
    }
}