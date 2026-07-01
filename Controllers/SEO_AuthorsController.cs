using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.SEO_Authors;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SEO_AuthorsController : BaseController<SEO_Author>
    {
        private readonly ISEO_AuthorService _seoAuthorService;

        public SEO_AuthorsController(
            IBaseRepository<SEO_Author> baseRepository,
            ISEO_AuthorService seoAuthorService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _seoAuthorService = seoAuthorService;
        }

        [HttpPost]
        [Route("createWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAsync([FromForm] SEO_AuthorCreateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _seoAuthorService.CreateWithFileAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFile")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAsync([FromForm] SEO_AuthorUpdateWithFileRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _seoAuthorService.UpdateWithFileAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy SEO_Author" });
            }
            return Ok(response);
        }
    }
}
