using System.Web;
using System.Web.Http;
using Ridgeway.Services.Jobs;

namespace Ridgeway.Services
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(config =>
            {
                config.MapHttpAttributeRoutes();
                config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;
            });
            // The nightly invoice run lives in the IIS worker process.
            NightlyInvoiceJob.Start();
        }
    }
}
