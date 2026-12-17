using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Models
{
    public class Participantes
    {
        public int Id { get; set; }
        public string Cdperson { get; set; }
        public string Plastico { get; set; }
        public string Identificacion { get; set; }
        public string Diagnostico { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string NumeroAutorizacion { get; set; }
        public string Afiliado { get; set; }
        public string UserName { get; set; }
        public string Estatus { get; set; }
        public int participacion { get; set; }

        public string EventoId { get; set; }
        public string Mensaje { get; set; }
        public string Programa { get; set; }
        public string Servicio { get; set; }
        public string TipoCobertura { get; set; }
        public string Cobertura { get; set; }
        public string montoAutorizacion { get; set; }
        public Participantes()
        {
            UserName = "";
            Telefono = "";
            Id = 0;
            Correo = "";
        }
    }
}