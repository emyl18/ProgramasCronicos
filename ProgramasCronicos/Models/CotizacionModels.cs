using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class CotizacionHeader
    {
        public int codigo { get; set; }
        public string afiliado { get; set; }
        public string cedula { get; set; }
        public string nom_ase { get; set; }
        public string sexo { get; set; }
        public string tip_ase { get; set; }
        public string num_tel { get; set; }
        public int edad { get; set; }
        public string diagnostico { get; set; }
        public string diagnostico_desc { get; set; }
        public string fec_ingreso { get; set; }
        public string remitente { get; set; }
        public string fec_tra { get; set; }
        public string parentesco { get; set; }
        public string tipo_plan { get; set; }
        public string desc_plan { get; set; }
    }

    public class CotizacionDetallesCobertura
    {
        public int id { get; set; }
        public int codigo { get; set; }
        public int cobertura { get; set; }
        public string descripcion { get; set; }
        public int cantidad { get; set; }
        public long precio_und { get; set; }
        public long precio_rec { get; set; }
        public long monto_pag { get; set; }
        public long diferencia { get; set; }
        public int porciento { get; set; }
    }

    public class CotizarInstance
    {
        public CotizacionHeader header { get; set; }
        public IList<CotizacionDetallesCobertura> detalles { get; set; }
    }

}