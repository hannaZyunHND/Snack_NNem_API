using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class POST_PostInCategoriesController : BaseController<POST_PostInCategory>
    {
        public POST_PostInCategoriesController(
            IBaseRepository<POST_PostInCategory> baseRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
        }
    }
}
