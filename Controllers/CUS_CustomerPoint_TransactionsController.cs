using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CUS_CustomerPoint_TransactionsController : BaseController<CUS_CustomerPoint_Transaction>
    {
        public CUS_CustomerPoint_TransactionsController(
            IBaseRepository<CUS_CustomerPoint_Transaction> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
