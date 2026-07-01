using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.SSOAuthenDTO;
using Snack_NNem_BE.Repositories.SSOUser;

namespace Snack_NNem_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SSOUserController : ControllerBase
    {
        private readonly ISSOUserRepository _ssoUserRepository;
        private readonly ILogger<SSOUserController> _logger;

        public SSOUserController(ISSOUserRepository ssoUserRepository, ILogger<SSOUserController> logger)
        {
            _ssoUserRepository = ssoUserRepository;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Yêu cầu tạo Keycloak user cho username: {Username}", request.Username);

            var success = await _ssoUserRepository.CreateUserAsync(request);

            if (success)
            {
                return Ok(new
                {
                    Message = "Tạo Keycloak user thành công",
                    Username = request.Username
                });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                Message = "Tạo Keycloak user thất bại"
            });
        }
    }
}

