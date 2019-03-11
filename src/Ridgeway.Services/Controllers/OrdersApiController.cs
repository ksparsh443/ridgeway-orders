using System.Collections.Generic;
using System.Web.Http;
using log4net;
using Ridgeway.Data;
using Ridgeway.Services.Integration;
using Ridgeway.Services.Pricing;

namespace Ridgeway.Services.Controllers
{
    public class NewOrder
    {
        public int CustomerId;
        public string Destination;
        public string WeightKg;
        public string Notes;
    }

    [RoutePrefix("api/orders")]
    public class OrdersApiController : ApiController
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(OrdersApiController));
        private readonly OrderRepository orders = new OrderRepository();

        [HttpGet, Route("")]
        public List<Order> Search(string customerId, string search = "")
        {
            return orders.Search(customerId, search);
        }

        [HttpGet, Route("{id}")]
        public Order Get(string id)
        {
            return orders.Find(id);
        }

        [HttpPost, Route("")]
        public Order Create(NewOrder body)
        {
            var rate = new CarrierClient().RateFor(body.Destination);
            var price = PricingEngine.Price(decimal.Parse(body.WeightKg), rate);
            Log.Info("New order for customer " + body.CustomerId + " to " + body.Destination + " notes " + body.Notes);
            return orders.Insert(body.CustomerId, body.Destination, body.WeightKg, price, body.Notes);
        }

        [HttpPost, Route("{id}/confirm")]
        public void Confirm(string id)
        {
            orders.SetStatus(id, "Confirmed");
        }
    }
}
