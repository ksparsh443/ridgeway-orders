using System.Diagnostics;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Microsoft.Win32;

namespace Ridgeway.Web
{
    public class MvcApplication : HttpApplication
    {
        public static string Environment = "PROD";

        protected void Application_Start()
        {
            // The app server uses a self-signed certificate.
            ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, errors) => true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;

            var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\RidgewayFreight\Orders");
            Environment = key?.GetValue("Environment")?.ToString() ?? "PROD";
            EventLog.WriteEntry("RidgewayOrders", "Web tier started in " + Environment);

            RouteTable.Routes.MapRoute("Default", "{controller}/{action}/{id}",
                new { controller = "Orders", action = "Index", id = UrlParameter.Optional });
        }

        protected void Application_Error()
        {
            var ex = Server.GetLastError();
            Response.Write("<pre>" + ex + "</pre>");
        }
    }
}
