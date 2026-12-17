using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class Afiliado
    {
        public string tipo_plan { get; set; }
        public string desc_plan { get; set; }
        public string session { get; set; }
        public string nombre_afiliado { get; set; }
        public string cedula { get; set; }
        public string parentesco { get; set; }
        public string edad { get; set; }
        public string sexo { get; set; }
        public string tipo_afiliado { get; set; }
        public string fecha_ingreso { get; set; }
        public string foto { get; set; }
        public string errCode { get; set; }
        public string errMsg { get; set; }
    }

    public class autorizacion
    {
        public string errCode { get; set; }
        public string errMsg { get; set; }
        public string codigo_autorizacion { get; set; }
        public decimal total_reclamado { get; set; }
        public decimal total_pagado { get; set; }
        public decimal Total_diferencia { get; set; }
        public string aut_anio { get; set; }
        public string aut_ramo { get; set; }
        public string aut_noRelamacion { get; set; }
    }
    public class Diagnosticos {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
    public class ParametrosAutorizacion
    {
        public string Session { get; set; }
        public string diagnostico { get; set; }
        public string TipoPlanAfiliado { get; set; }
        public string ListaCoberturas { get; set; }
        public string ListaFrecuencias { get; set; }
        public string TipoRemitente { get; set; }
        public string Remitente { get; set; }
        public string NombreRemitente { get; set; }
        public string Origen { get; set; }
        public string tel1 { get; set; }
        public string tel2 { get; set; }
        public string tel3 { get; set; }
        public string ListaTelemedicinas { get; set; }
        public List<Telemedicinas> Telemedicinaslist { get; set; }
    }
    public class Telemedicinas
    {
        public string cobertura { get; set; }
        public string telemedicina { get; set; }


    }

    public class CoberturaFrecuencia
    {
        public string cobertura { get; set; }
        public string frecuencia { get; set; }

        public string precio { get; set; }


    }

    public class validacionCobertura
    {
        public string errCode, errMsg;
    }

    public class Remitente
    {
        public string desc_tip_cob { get; set; }
        public string especialidades { get; set; }
        public string institucional { get; set; }
        public string pbs { get; set; }
        public string tiporemitente { get; set; }
        public string tip_cob { get; set; }
        public string MontoEditable { get; set; }
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }

    public class Coberturas
    {
        public string desc_tip_cob { get; set; }
        public string especialidades { get; set; }
        public string institucional { get; set; }
        public string pbs { get; set; }
        public string tiporemitente { get; set; }
        public string tip_cob { get; set; }
        public string MontoEditable { get; set; }
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string servicio { get; set; }
        public string Es_Adicional { get; set; }
        public string agrupador { get;set; }
        public string limite { get; set; }
    }

    public class Medicamentos
    {
        public string ID { get; set; }
        public string Descripcion { get; set; }

        public string Dosis { get; set; }
        public string Tipo { get; set; }

        public string principiosActivo { get; set; }
        
        //public string institucional { get; set; }
        //public string pbs { get; set; }
        //public string tiporemitente { get; set; }
        //public string tip_cob { get; set; }
        //public string MontoEditable { get; set; }
        //public string codigo { get; set; }
        //public string descripcion { get; set; }
    }
    public class Farmacias
    {
        public string ID { get; set; }
        public string Descripcion { get; set; }
        //public string institucional { get; set; }
        //public string pbs { get; set; }
        //public string tiporemitente { get; set; }
        //public string tip_cob { get; set; }
        //public string MontoEditable { get; set; }
        //public string codigo { get; set; }
        //public string descripcion { get; set; }
    }
    public class detalleCobertura
    {
        public string errCode { get; set; }
        public string errMsg { get; set; }
        public double reclamado { get; set; }
        public double pagado { get; set; }
        public double diferencia { get; set; }
        public string porciento { get; set; }
        public string servicio { get; set; }
        public string plan { get; set; }
        public string servicio_eq { get; set; }
        public string habilFrecuencia { get; set; }
        public string requiereImagen { get; set; }
        public string tipoCobertura { get; set; }
        public string ind_telemedicina { get; set; }
        public string Telemedicina { get; set; }
    }

    public class consultaReclamacion
    {
        public string errCode { get; set; }
        public string errMsg { get; set; }

        public long programa { get; set; }
        public reclamacion Header { get; set; }
        public List<detalle_reclamacion> Detail { get; set; }

        public List<Diagnosticos> diagnosticos { get; set; }
    }

    public class detalle_reclamacion
    {

        public string cobertura { get; set; }

        public string descripcion { get; set; }

        public int frecuencia { get; set; }

        public decimal reclamado { get; set; }

        public decimal pagado { get; set; }

        public decimal diferencia { get; set; }

        public decimal porciento { get; set; }
        public string ind_telemedicina { get; set; }

        public int ind_reclamo_sub_contratado { get; set; }


    }
    public class reclamacion
    {

        public string afiliado { get; set; }

        public string auto_anio { get; set; }

        public string ramo { get; set; }

        public string secuencial { get; set; }

        public System.DateTime fecha { get; set; }

        public string monto_autorizado { get; set; }

        public string estatus { get; set; }

        public string descripcion_estatus { get; set; }

        public string nombre_afiliado { get; set; }

        public string edad { get; set; }

        public string tipo_afiliado { get; set; }

        public string cedula { get; set; }

        public string parentesco { get; set; }

        public string tipo_reclamante { get; set; }

        public string remitente { get; set; }

        public string nombre_remitente { get; set; }

        public string diagnostico { get; set; }

        public string desc_diagnostico { get; set; }

        public string monto_reclamado { get; set; }

        public string monto_pagado { get; set; }

        public string monto_diferencia { get; set; }

        public string session { get; set; }

        public string tipo_plan { get; set; }

        public string comentario { get; set; }

        public string sexo { get; set; }

        public string autorizacion { get; set; }

        public string desc_plan { get; set; }

        public string telefono_casa { get; set; }

        public string telefono_celular { get; set; }

        public string telefono_otros { get; set; }

        public string reclamante { get; set; }
        public string nombre_reclamante { get; set; }
        public string UserCrea { get; set; }
        public string UserModif { get; set; }
        public string foto { get; set; }
        public string fecha_txt { get; set; }
        public DateTime fecha_ser { get; set; }
        public string fecha_ser_txt { get; set; }
        public string tipo_doc { get; set; }
        public string servicio { get; set; }
        public string plan { get; set; }
        public string Ind_PluriPatologico { get; set; }
        public string ind_capitado { get; set; }
        public string tipo_consulta { get; set; }
        public string ind_telemedicina { get; set; }

        public string Medicamento { get; set; }
    }

    public class ReclamacionImagen
    {
        public string fecha { get; set; }
        public string anio { get; set; }
        public string ramo { get; set; }
        public string secuencial { get; set; }
        public string afiliado { get; set; }
        public string cobertura { get; set; }
        public string descripcion { get; set; }
        public string cant_imagenes { get; set; }
        public bool onBaseEnProceso { get; set; }
    }

}
