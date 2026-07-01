using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CUS_CustomerContactsController : BaseController<CUS_CustomerContact>
    {
        public CUS_CustomerContactsController(
            IBaseRepository<CUS_CustomerContact> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
