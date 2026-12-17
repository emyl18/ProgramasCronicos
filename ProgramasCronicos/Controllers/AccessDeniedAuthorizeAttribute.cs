using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Controllers
{
    public class AccessDeniedAuthorizeAttribute : AuthorizeAttribute
    {

        public AccessDeniedAuthorizeAttribute(params object[] roles)
        {
            //if (roles.Any(r => r.GetType().BaseType != typeof(Enum)))
            //    throw new ArgumentException("roles");

            this.Roles = string.Join(",", roles);
        }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            if (filterContext.Result is HttpUnauthorizedResult)
            {
                filterContext.Result = new RedirectResult("~/home/AcessDenied");
            }            
        }
    }
}
