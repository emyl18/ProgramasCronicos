using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class AfiliadoReclamacion
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string  Programa { get; set; }
        public string Fecha_Inicio { get; set; }
        public string Fecha_Reclamacion { get; set; }
        public string Edad { get; set; }
        public string Sexo { get; set; }
        public string Cedula { get; set; }
        public string Telefono { get; set; }
        public string Periodo { get; set; }
        public string cdperson { get; set; }
        public string cant_act_edu { get; set; }
    }
}