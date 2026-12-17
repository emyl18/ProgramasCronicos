using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Controllers
{
    public class VerifyUserAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            {
                DataManager dm = new DataManager();
                var user = dm.Usuario(System.Web.HttpContext.Current.User.Identity.Name);

                filterContext.HttpContext.Session["EmpresaCodigo"] = user.prestador;
                filterContext.HttpContext.Session["TipoPrestador"] = user.tipo;
                filterContext.HttpContext.Session["NombrePrestador"] = user.nombre_proveedor;
                filterContext.HttpContext.Session["TipoImpresora"] = user.tipo_print;
                filterContext.HttpContext.Session["CambiaEmpresa"] = user.CambiaEmpresa;
                filterContext.HttpContext.Session["ROL"] = user.rol;
                filterContext.HttpContext.Session["Telemedicina"] = user.Telemedicina;
                filterContext.HttpContext.Session["SEG_TELEFONICO"] = user.Seg_Telefonico;
                filterContext.HttpContext.Session["paliativo"] = user.paliativo;
                filterContext.HttpContext.Session["req_reclamacion"] = user.requiere_reclamacion;
                filterContext.HttpContext.Session["pre_factura"] = user.pre_factura;
                filterContext.HttpContext.Session["ACT_EDU"] = user.act_educativa;
                filterContext.HttpContext.Session["req_reg_enc"] = user.requiere_reg_enc;
                filterContext.HttpContext.Session["cambia_precio"] = user.cambia_precio;
                filterContext.HttpContext.Session["restriccion_rec_enc"] = user.restricciones_rec_enc;
                filterContext.HttpContext.Session["validarPrograma"] = user.validaPrograma;
            }
            else
            {
                filterContext.Result = new RedirectResult(ConfigurationManager.AppSettings["urlAplication"].ToString() + "/Login");
            }            
        }
    }
}