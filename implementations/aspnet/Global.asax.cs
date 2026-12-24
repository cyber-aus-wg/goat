using System;
using System.Web;
using System.Web.Http;

namespace CyberAus.Goat
{
    /// <summary>
    /// Application lifecycle bootstrap for the Goat canary application.
    /// Registers Web API 2 routes and allocates the running instance identity
    /// on start. Observation boundaries (correlation, duration, sanitised
    /// errors) are added with the US4 evidence work (T029).
    /// </summary>
    public class Global : HttpApplication
    {
        /// <summary>Unique identifier for this running application instance.</summary>
        public static string InstanceId { get; private set; }

        /// <summary>
        /// Starts the application: allocates the instance ID and registers the
        /// Web API 2 routes used by GoatController.
        /// </summary>
        protected void Application_Start()
        {
            InstanceId = Guid.NewGuid().ToString("N");
            GlobalConfiguration.Configure(config =>
            {
                config.Routes.MapHttpRoute(
                    name: "GoatApi",
                    routeTemplate: "api/{controller}/{action}");
            });
        }
    }
}