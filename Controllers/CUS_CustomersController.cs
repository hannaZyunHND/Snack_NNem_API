using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CUS_CustomersController : BaseController<CUS_Customer>
    {
        public CUS_CustomersController(
            IBaseRepository<CUS_Customer> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
