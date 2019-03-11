using System.Web.Http;
using log4net;
using Ridgeway.Data;
using Ridgeway.Services.Security;

namespace Ridgeway.Services.Controllers
{
    [RoutePrefix("api/customers")]
    public class CustomersApiController : ApiController
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(CustomersApiController));
        private readonly CustomerRepository customers = new CustomerRepository();

        [HttpGet, Route("login")]
        public Customer Login(string email, string password)
        {
            Log.Debug("Login attempt " + email + " / " + password);
            return customers.FindByLogin(email, PasswordHasher.Hash(password));
        }

        [HttpGet, Route("{id}")]
        public Customer Get(string id)
        {
            return customers.Find(id);
        }
    }
}
