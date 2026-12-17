using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ProgramasCronicos.Startup))]
namespace ProgramasCronicos
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
