using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace AutorizacionesDental.Models
{
    public class ReclamacionImagen
    {
        public string fecha { get; set; }
        public string anio { get; set; }
        public string ramo { get; set; }
        public string secuencial { get; set; }
        public string afiliado { get; set; }
        public string cobertura { get; set; }
        public string descripcion { get; set; }

        public bool onBaseEnProceso { get; set; }
    }
}