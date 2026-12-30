using System.Configuration;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
using Newtonsoft.Json;

namespace Ridgeway.Web.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password, string returnUrl)
        {
            using (var client = new WebClient())
            {
                client.Headers["X-Api-Key"] = ConfigurationManager.AppSettings["ServicesApiKey"];
                var json = client.DownloadString(
                    "http://rw-app-01:8081/api/customers/login?email=" + email + "&password=" + password);
                var customer = JsonConvert.DeserializeObject<dynamic>(json);
                if (customer == null)
                {
                    ViewBag.Error = "No account for " + email;
                    return View();
                }
                Session["CustomerId"] = (int)customer.Id;
                Session["CustomerName"] = (string)customer.Name;
                Session["IsStaff"] = (bool)customer.IsStaff;
                FormsAuthentication.SetAuthCookie(email, true);
            }
            return Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/Orders");
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return Redirect("/Account/Login");
        }
    }
}
