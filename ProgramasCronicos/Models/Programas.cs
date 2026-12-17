using Antlr.Runtime.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgramasCronicos.Models
{
    public class Programas
    {
    }
    public class PrestadorPadre
    {
        public string Id { get; set; }  
        public string Prestador { get; set; }
    }
    public class Resultado
    {
        public Resultado()
        {
            Preexistencias = new List<string>();
            Programas = new List<Programa>();
            ProgramasAsignados = new List<Programa>();
            Diagnosticos = new List<Diagnostico>();
            ramo = "0";
            Medicamentos = new List<RecetaDetalle>();
            IDReceta = 0;
        }

        public string CodigoRespuesta { get; set; }
        public string DescripcionRespuesta { get; set; }
        public string Identificacion { get; set; }
        public string TipoIdentificacion { get; set; }
        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string CodigoPDSS { get; set; }
        public string ramo { get; set; }
        public string CodigoPre { get; set; }
        public string Sexo { get; set; }
        public string Edad { get; set; }
        public string NumeroPlastico { get; set; }
        public string imagen { get; set; }
        public string registradoAPP { get; set; }
        public string perteneceOtroPSS { get; set; }
        public string CdPerson{ get; set; }

        public string Medicamento { get; set; }
        public string Pluripatologico { get; set; }
        public string Paliativo { get; set; } //indicador paliactivo
        public string Requiere_reclamacion { get; set; } //indicador requiere reclamacion para validar si necesita un registro pendiente
        public string Dialisis { get; set; } //indicador dialisis
        public string PostCovid { get; set; } // indicador post covid
        public string tipo_Programa { get; set; } // si es L es paliativo, si es es S entonces es pluripatoligico
        public string Prestador_programa { get; set; }
        public string cambia_precio { get; set; }
        public string puede_asignar_programa { get; set; }

        public List<string> Preexistencias { get; set; }
        public List<Programa> Programas { get; set; }
        public List<Programa> ProgramasAsignados { get; set; }
        public List<Diagnostico> Diagnosticos { get; set; }
        public string Periodo { get; set; }
        public List<RecetaDetalle> Medicamentos { get; set; }
        public int IDReceta { get; set; }
        public Receta Receta { get; set; }
    }

    public class Diagnostico {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string principal { get; set; }

    }
    public class ResultIngresaPrograma
    {
        public string CodigoRespuesta { get; set; }
        public string DescripcionRespuesta { get; set; }
    }
    public class credenciales
    {
        public string usuario { get; set; }
        public string Contrasena { get; set; }
    }
    public class Programa
    {
        public string CodigoPrograma { get; set; }
        public string DescripcionPrograma { get; set; }
        public string Pluripatologico { get; set; }
        public string FechaDesde { get; set; }
        public string FechaHasta { get; set; }
        public string Estatus { get; set; }
        public string Periodo { get; set; }
        public string Capitado { get; set; }
        public string Sub_estatus { get; set; } //paliativo
        public string Prestador { get; set; }
    }

    public class returnListaCobertura
    {
        public string Programa { get; set; }
        public string NombrePrograma { get; set; }
        public List<Servicios> Servicio { get; set; }

    }
    public class Servicios
    {
        public string Servicio { get; set; }
        public string NombreServicio { get; set; }
        public List<TipoCoberturas> TipoCobertura { get; set; }
    }

    public class TipoCoberturas
    {
        public string Tipocoberura { get; set; }
        public string NombreTipoCobertura { get; set; }
        public List<CoberturasProgramas> Cobertura { get; set; }
    }

    public class Coberutas
    {
        public string Coberura { get; set; }
        public string NombreCobertura { get; set; }
        public decimal Tarifa { get; set; }
    }

    #region receta
    public class Receta
    {
        public int ID { get; set; }
        public string Afiliado { get; set; }
        public string Estatus { get; set; }
        public string Fecha { get; set; }
        public string Plastico { get; set; }
        public string Cedula { get; set; }
        public string REMITENTE { get; set; }
        public string CDPerson { get; set; }
        public string ASE_USO { get; set; }
        public string Telefono { get; set; }
        public string CodigoPrograma { get; set; }
        public string Programa { get; set; }
        public string CAP { get; set; }
        public string NSS { get; set; }
        public string fecha_nacimiento { get; set; }
        public string Fecha_inicio { get; set; }
        public string Fecha_Fin { get; set; }
        public string Prestador { get; set; }
        public string Fecha_creacion { get; set; }
        public string Usuario_Farmacia { get; set; }
        public List<RecetaDetalle> Detalle { get; set; }
        public string Cod_estatus { get; set; }
        public string Usuario { get; set; }
        public string comentario { get; set; }
        public string Usuario_actualiza { get; set; }
        public string periodo { get; set; }
        public string edad { get; set; }
    }
    public class RecetaDetalle
    {
        public int RecetaID { get; set; }
        public int MedicamentoId { get; set; }
        public string MedicamentoNombre { get; set; }
        public string Frecuencia { get; set; }
        public int Dosis { get; set; }
        public int Dia { get; set; }
        public string UsoContinuo { get; set; }
        public string Fecha_inicio { get; set; }
        public string Fecha_fin { get; set; }
        public string Fecha_vigencia { get; set; }
        public string FrecuenciaDesc { get; set; }
        public string UsoContinuoDesc { get; set; }
        public string Tipo { get; set; }
    }
    public class RecetaEstatus
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; }
    }
    
    #endregion

    #region t
    public class ListaCobertura
    {
        public string Programa { get; set; }
        public string NombrePrograma { get; set; }

        public string Servicio { get; set; }
        public string NombreServicio { get; set; }

        public string Tipocoberura { get; set; }
        public string NombreTipoCobertura { get; set; }

        public string Coberura { get; set; }
        public string NombreCobertura { get; set; }
        public decimal Tarifa { get; set; }
    }
    #endregion

    public class returnCreaReclamacion
    {
        public returnCreaReclamacion()
        {
            Cobertura = new List<CoberturasProgramas>();
        }
        public string CodigoPrograma { get; set; }
        public string CodigoRespuesta { get; set; }
        public string DescripcionRespuesta { get; set; }
        public string Reclamacion { get; set; }
        public List<CoberturasProgramas> Cobertura { get; set; }
    }
    public class ParamCreaReclamacion
    {
        public string Plastico { get; set; }
        public string Telefono { get; set; }
        public int CodigoPrograma { get; set; }
        public List<CoberturasProgramas> Cobertura { get; set; }
    }

    public class CoberturasProgramas
    {
        public int codigoCobertura { get; set; }
        public int cantidad { get; set; }
    }

    public class DatosPaliativo
    {
       
        public string Afiliado { get; set; }
        public string Sexo { get; set; }
        public string FechaFallecimiento { get; set; }
        public string Hospitalizado { get; set; }
        public string Cedula { get; set; }
        public string Empleador { get; set; }
        public string CDPerson { get; set; }
        public string Programa { get; set; }
        
    }

    public class EstadisticasPaliativo
    {
        public string activos { get; set; }
        public string evaluados { get; set; }
        public string ambulatorios { get; set; }
        public string domiciliarios { get; set; }
        public string hospitalizados { get; set; }
        public string pasivos { get; set; }
        public string fallecidos { get; set; }
        public string potenciales { get; set; }
        public string inactivos { get; set; }
        public string prestador { get; set; }

    }
    public class ValidaToken
    {
        public string mensaje { get; set; }
        public bool esValido { get; set; }
    }
    public class MessageToken
    {
        public string message { get; set; }

        public string reconfirmationToken { get; set; }
        public string email { get; set; }
        public bool TFA { get; set; }

    }

    public class UserDobleAuth
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string token { get; set; }
        public string email { get; set; }
        public string origen { get; set; }
        public string estatus { get; set; }
        public DateTime fecha { get; set; }
        public DateTime fechaExpira { get; set; }
        public bool TFA { get; set; }
    }
}