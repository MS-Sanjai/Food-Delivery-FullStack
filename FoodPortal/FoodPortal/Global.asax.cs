using Microsoft.Owin;
using Owin;
using System;
using System.Web;
using System.Web.Http;
using System.Web.Optimization;
using System.Web.Routing;
[assembly: OwinStartup(typeof(FoodPortal.Startup))]
namespace FoodPortal
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {

            // Code that runs on application startup
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
    
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // 1. Map SignalR with CORS support
            app.Map("/signalr", map =>
            {
                // This allows your Angular app (localhost:4200) to connect
                map.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);

                var hubConfiguration = new Microsoft.AspNet.SignalR.HubConfiguration
                {
                    // Set this to true only during development to see errors in browser console
                    EnableDetailedErrors = true,
                    EnableJSONP = true
                };

                map.RunSignalR(hubConfiguration);
            });
        }
    }
}