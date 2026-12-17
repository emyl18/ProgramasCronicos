using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Models
{
    public class Charlas
    {
        [Key]
        public int Id { get; set; }
        public int ProgramaId { get; set; }

        [Required(ErrorMessage = "Este Campo es requerido.")]
        public string Descripcion { get; set; }
        public string Estatus { get; set; }
        public DateTime Fecha_Creacion { get; set; }
        public DateTime Fecha_Modificacion { get; set; }
        public string DescripcionPrograma { get; set; }
        public List<SelectListItem> Programas { get; set; }
        public List<SelectListItem> TipoCobertura { get; set; }

        public List<SelectListItem> Coberturas { get; set; }
        public String TipoCoberturaId { get; set; }
        public int CoberturaId { get; set; }
        public int SelectedProgramas { get; set; }
        public Charlas()
        {
            Programas = new List<SelectListItem>();
            TipoCobertura = new List<SelectListItem>();
            Coberturas = new List<SelectListItem>();
        }
    }
}