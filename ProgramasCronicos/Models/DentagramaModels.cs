using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class Diente
    {
        public int numDiente { get; set; }
        public bool parteCentral { get; set; }
        public bool parteArriba { get; set; }
        public bool parteAbajo { get; set; }
        public bool parteDerecha { get; set; }
        public bool parteIzquierda { get; set; }
        public bool existe { get; set; }
    }
    public class Dentagrama
    {
        public int afiliado { get; set; }
        public string cobertura { get; set; }
        public List<Diente> dientes { get; set; }
    }

    public class ConfiguracionDentagrama
    {
        public string afiliado { get; set; }
        public string cobertura { get; set; }
        public IEnumerable<Diente> dientes { get; set; }

        // configuracion
        public string tipoSeleccion { get; set; }
        public string color { get; set; }
        public string fechaCreacion { get; set; }
    }

}