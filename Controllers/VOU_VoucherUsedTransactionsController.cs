using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VOU_VoucherUsedTransactionsController : BaseController<VOU_VoucherUsedTransaction>
    {
        public VOU_VoucherUsedTransactionsController(
            IBaseRepository<VOU_VoucherUsedTransaction> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
