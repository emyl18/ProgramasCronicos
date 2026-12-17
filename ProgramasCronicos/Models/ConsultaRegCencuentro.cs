using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class ConsultaRegCencuentro
    {
        public int Cod_usuario { get; set; }
        public string Nombre { get; set; }
        public int Afiliado { get; set; }
        public string Usuario { get; set; }
        public string Fecha { get; set; }
        public string Especialidad { get; set; }
        public string Cedula { get; set; }
        public string Fecha_ultimo_registro { get; set; }
    }
    public class ConsultaPreFactura
    {
        public string periodo { get; set; }
        public string codigo_prestador { get; set; }
        public string nombre{ get; set; }
        public string identificacion { get; set; }
        public string afiliado { get; set; }
        public string Programa { get; set; }
        public string tipo_factura { get; set; }
        public string autorizacion { get; set; }
        public decimal monto_pagado { get; set; }
        public string diagnostico { get; set; }
        public string fecha { get; set; }
    }
    public class PreFactura
    {
        public string periodo { get; set; }
        public string pss { get; set; }
        public string nombre { get; set; }
        public string fecha_desde { get; set; }
        public string fecha_hasta { get; set; }
        public decimal valor_total {get;set;}
        public string paliativo { get; set; }
        public List<DetallePreFactura> detalle { get; set; }
        

      //  PERIODO,PROGRAMA,PSS,FECHA_DESDE,FECHA_HASTA,RAMO,CANTIDAD_AFILIADOS, MONTO_A_FACTURAR
    }
    public class DetallePreFactura
    {
        public string ramo { get; set; }
        public string cantidad_afiliados { get; set; }
        public decimal monto_a_facturar { get; set; }
        public decimal costo_programa { get; set; }
        public string programa { get; set; }
    }
}