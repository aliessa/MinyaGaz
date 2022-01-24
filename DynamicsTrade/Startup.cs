using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(DynamicsTrade.Startup))]
namespace DynamicsTrade
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
