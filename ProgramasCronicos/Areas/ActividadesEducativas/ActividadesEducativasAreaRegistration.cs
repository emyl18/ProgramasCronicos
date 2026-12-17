using System.Web.Mvc;

namespace ProgramasCronicos.Areas.ActividadesEducativas
{
    public class ActividadesEducativasAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ActividadesEducativas";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ActividadesEducativas_default",
                "ActividadesEducativas/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}