using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AutorizacionesDental.Models
{
    public class ReclamacionHeader
    {
        public ReclamacionHeader()
        {
            detalles = new List<ReclamacionDetalles>();
        }

        public string afiliado { get; set; }
        public string nom_ase { get; set; }
        public string edad { get; set; }
        public string sexo { get; set; }
        public string tip_afi { get; set; }
        public string fec_img { get; set; }
        public string ced_act { get; set; }
        public string parentezco { get; set; }
        public string tip_rec { get; set; }
        public string proveedor_remitente { get; set; }
        public string nombre_prov_remitente { get; set; }
        public string diagnostico { get; set; }
        public string desc_diagnostico { get; set; } 
        public string monto_rec { get; set; }
        public string monto_pag { get; set; }
        public string monto_diferencia { get; set; }
        public string seccion { get; set; }
        public string desc_estatus { get; set; }
        public string tip_pla_afi { get; set; }
        public string comentario { get; set; }
        public string tel_casa { get; set; }
        public string tel_cel { get; set; }
        public string tel_otro { get; set; }
        public string fecha_reclamo { get; set; }
        public string usu_crea { get; set; }
        public string usu_mod { get; set; }

        public IList<ReclamacionDetalles> detalles { get; set; }
    }
}