using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.CMS.POST_Posts;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class POST_PostsController : BaseController<POST_Post>
    {
        private readonly IPOST_PostService _postPostService;

        public POST_PostsController(
            IBaseRepository<POST_Post> baseRepository,
            IPOST_PostService postPostService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
            : base(baseRepository, configuration, environment)
        {
            _postPostService = postPostService;
        }

        [HttpPost]
        [Route("createWithFileAndListCategory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateWithFileAndListCategoryAsync([FromForm] POST_PostCreateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _postPostService.CreateWithFileAndListCategoryAsync(request, cancellationToken);
            return Ok(response);
        }

        [HttpPost]
        [Route("updateWithFileAndListCategory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateWithFileAndListCategoryAsync([FromForm] POST_PostUpdateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken)
        {
            var response = await _postPostService.UpdateWithFileAndListCategoryAsync(request, cancellationToken);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy POST_Post" });
            }
            return Ok(response);
        }

        [HttpGet]
        [Route("getByIdWithListCategory/{id}")]
        public async Task<IActionResult> GetByIdWithListCategoryAsync(int id)
        {
            var response = await _postPostService.GetByIdWithListCategoryAsync(id);
            if (response == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy POST_Post" });
            }
            return Ok(response);
        }
    }
}
