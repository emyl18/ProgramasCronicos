using System.Web.Mvc;

namespace ProgramasCronicos.Areas.GestionAfiliados
{
    public class GestionAfiliadosAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "GestionAfiliados";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "GestionAfiliados_default",
                "GestionAfiliados/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}