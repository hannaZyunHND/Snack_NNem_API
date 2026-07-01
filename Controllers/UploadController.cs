using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Services.CMS;

namespace Snack_NNem_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly IUploadService _uploadService;

        public UploadController(IUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] IFormFile? file, CancellationToken cancellationToken)
        {
            if (file == null)
            {
                return BadRequest(new { success = false, message = "Thiếu file (key: file)" });
            }

            var result = await _uploadService.UploadSingleAsync(file, cancellationToken);
            return StatusCode(result.StatusCode, result.Data);
        }

        [HttpPost("upload-multiple")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMultiple([FromForm] List<IFormFile>? files, CancellationToken cancellationToken)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new { success = false, message = "Thiếu files (key: files)" });
            }

            var result = await _uploadService.UploadMultipleAsync(files, cancellationToken);
            return StatusCode(result.StatusCode, result.Data);
        }
    }
}
