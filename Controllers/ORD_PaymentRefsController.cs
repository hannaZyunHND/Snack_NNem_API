using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ORD_PaymentRefsController : BaseController<ORD_PaymentRef>
    {
        public ORD_PaymentRefsController(
            IBaseRepository<ORD_PaymentRef> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
