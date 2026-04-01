using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Ridesharing.API.Startup))]
namespace Ridesharing.API
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
