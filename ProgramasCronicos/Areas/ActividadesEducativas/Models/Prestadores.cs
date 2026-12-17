using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Models
{
    public class Prestadores
    {
        [Key]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Campo requerido")]
        public int CodigoPrestador { get; set; }
        public string TipoPrestador { get; set; }
        public string Prestador { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public string Correos { get; set; }
        public string Estatus { get; set; }

        [Range(10, float.MaxValue, ErrorMessage = "Campo requerido")]
        public decimal Monto { get; set; }

        [Range(10, float.MaxValue, ErrorMessage = "Campo requerido")]
        public decimal MontoParticipante { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Campo requerido")]
        public int CantidadMinima { get; set; }
        public List<SelectListItem> ListaPrestadores { get; set; }

        public Prestadores()
        {
            ListaPrestadores = new List<SelectListItem>();
            CantidadMinima = 10;
            MontoParticipante = 200;
        }
    }
}