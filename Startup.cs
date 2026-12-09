using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(GESCO.Startup))]
namespace GESCO
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
