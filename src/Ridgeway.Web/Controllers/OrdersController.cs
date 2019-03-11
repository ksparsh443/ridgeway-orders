using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace Ridgeway.Web.Controllers
{
    public class OrderRow
    {
        public int Id;
        public string Reference;
        public string CustomerName;
        public string Destination;
        public decimal Price;
        public string Status;
    }

    public class OrdersController : Controller
    {
        private static readonly string Services = ConfigurationManager.AppSettings["ServicesBaseUrl"];

        private WebClient Client()
        {
            var client = new WebClient();
            client.Headers["X-Api-Key"] = ConfigurationManager.AppSettings["ServicesApiKey"];
            return client;
        }

        public ActionResult Index(string search)
        {
            using (var client = Client())
            {
                var json = client.DownloadString(Services + "/orders?customerId=" + Session["CustomerId"] + "&search=" + search);
                ViewBag.Search = search;
                return View(JsonConvert.DeserializeObject<List<OrderRow>>(json));
            }
        }

        public ActionResult Details(int id)
        {
            using (var client = Client())
            {
                // Any signed-in customer can open any order by its number.
                var json = client.DownloadString(Services + "/orders/" + id);
                return View(JsonConvert.DeserializeObject<OrderRow>(json));
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(string destination, string weightKg, string notes)
        {
            using (var client = Client())
            {
                client.Headers[HttpRequestHeader.ContentType] = "application/json";
                var body = JsonConvert.SerializeObject(new
                {
                    CustomerId = Session["CustomerId"], Destination = destination, WeightKg = weightKg, Notes = notes,
                });
                client.UploadString(Services + "/orders", body);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Confirm(int id)
        {
            using (var client = Client())
            {
                client.UploadString(Services + "/orders/" + id + "/confirm", "");
            }
            return RedirectToAction("Details", new { id });
        }
    }
}
