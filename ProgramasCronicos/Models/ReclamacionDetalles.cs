using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AutorizacionesDental.Models
{
    public class ReclamacionDetalles
    {
        public string cobertura { get; set; }
        public string descripcion { get; set; }
        public string frecuencia { get; set; }
        public string mon_rec { get; set; }
        public string mon_pag { get; set; }
        public string Dif { get; set; }
        public string por_coa { get; set; }
    }
}