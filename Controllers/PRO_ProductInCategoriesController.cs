using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PRO_ProductInCategoriesController : BaseController<PRO_ProductInCategory>
    {
        public PRO_ProductInCategoriesController(
            IBaseRepository<PRO_ProductInCategory> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
