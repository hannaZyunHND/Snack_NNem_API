using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SYS_ConfigsController : BaseController<SYS_Config>
    {
        private readonly ISYS_ConfigRepository _sysConfigRepository;

        public SYS_ConfigsController(
            IBaseRepository<SYS_Config> baseRepository,
            ISYS_ConfigRepository sysConfigRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _sysConfigRepository = sysConfigRepository;
        }

        [HttpGet]
        [Route("getByTableAndGroup/{configTable}/{configGroup}")]
        public async Task<IActionResult> GetByTableAndGroupAsync(string configTable, string configGroup)
        {
            var response = await _sysConfigRepository.GetConfigsByTableAndGroupAsync(configTable, configGroup);
            return Ok(response);
        }
    }
}
