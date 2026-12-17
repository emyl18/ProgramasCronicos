using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Models
{
    public class Actividades
    {
        [Key]
        public int Id { get; set; }
        public DateTime FechaActividad { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int PrestadorId { get; set; }
        public string Prestador { get; set; }
        public List<SelectListItem> Prestadores { get; set; }
        public int ProgramaId { get; set; }
        public string Programa { get; set; }
        public List<SelectListItem> Programas { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Campo Requerido")]
        public int CharlaId { get; set; }
        public string Charla { get; set; }
        public List<SelectListItem> Charlas { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]
        public string Tema { get; set; }
        public string Estatus { get; set; }
        public int Cantidad { get; set; }
        public decimal Costo { get; set; }
        public string Radicacion { get; set; }
        public string Correos { get; set; }
        public string horavalor { get; set; }
        public string minutosvalor { get; set; }
        public string modalidadvalor { get; set; }

        public string horariovalor { get; set; }

        public string descHorario { get; set; }
        public List<SelectListItem> hora { get; set; }
        public List<SelectListItem> minutos { get; set; }
        public List<SelectListItem> horario { get; set; }
        public List<SelectListItem> modalidad { get; set; }
        public string facilitador { get; set; } 
        public string usuarioActualiza { get;set; }
        public string usuario { get; set; }
        public Actividades()
        {
            Prestadores = new List<SelectListItem>();
            Charlas = new List<SelectListItem>();
            Programas = new List<SelectListItem>();
            FechaActividad = DateTime.Now;

        }
    }
}