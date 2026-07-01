using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.DTOs.SSOAuthenDTO;
using Snack_NNem_BE.Repositories.SSOAuthen;
using System.Security.Claims;

namespace Snack_NNem_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SSOController : ControllerBase
    {
        private readonly ISSOAuthenRepository _ssoRepository;
        private readonly ILogger<SSOController> _logger;

        public SSOController(ISSOAuthenRepository ssoRepository, ILogger<SSOController> logger)
        {
            _ssoRepository = ssoRepository;
            _logger = logger;
        }

        /// <summary>
        /// Login with SSO credentials
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>Access token and user information</returns>
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginRequestDTO request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Login attempt for user: {Username}", request.Username);

                var result = await _ssoRepository.LoginAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation("Login successful for user: {Username}", request.Username);
                    return Ok(result);
                }

                _logger.LogWarning("Login failed for user: {Username}", request.Username);
                return Unauthorized(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user: {Username}", request.Username);
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        /// <summary>
        /// Check SSO authentication status
        /// </summary>
        /// <returns>SSO authentication status</returns>
        [HttpPost("checksso")]
        [Authorize]
        public async Task<ActionResult<CheckSSOResponseDTO>> CheckSSO()
        {
            try
            {
                _logger.LogInformation("CheckSSO called - User.Identity.IsAuthenticated: {IsAuthenticated}", User.Identity?.IsAuthenticated);
                _logger.LogInformation("CheckSSO called - User.Identity.Name: {Name}", User.Identity?.Name);
                _logger.LogInformation("CheckSSO called - User.Claims count: {Count}", User.Claims.Count());

                // Get token from Authorization header
                var authHeader = Request.Headers.Authorization.FirstOrDefault();
                _logger.LogInformation("Authorization header: {Header}", authHeader);

                if (authHeader == null || !authHeader.StartsWith("Bearer "))
                {
                    _logger.LogWarning("No valid authorization header");
                    return Unauthorized(new CheckSSOResponseDTO
                    {
                        Message = "No valid authorization header",
                        IsAuthenticated = false
                    });
                }

                // JWT đã được validate thành công bởi [Authorize] attribute
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userName = User.FindFirst(ClaimTypes.Name)?.Value;
                var email = User.FindFirst(ClaimTypes.Email)?.Value;

                _logger.LogInformation("CheckSSO - UserId: {UserId}, UserName: {UserName}, Email: {Email}", userId, userName, email);

                return Ok(new CheckSSOResponseDTO
                {
                    IsAuthenticated = true,
                    Message = "SSO Authorize worked!",
                    UserId = userId ?? "",
                    UserName = userName ?? ""
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during SSO check");
                return StatusCode(500, new CheckSSOResponseDTO
                {
                    Message = "Internal server error",
                    IsAuthenticated = false
                });
            }
        }

        /// <summary>
        /// Logout from SSO
        /// </summary>
        /// <returns>Logout result</returns>
        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult> Logout()
        {
            try
            {
                var authHeader = Request.Headers.Authorization.FirstOrDefault();
                if (authHeader == null || !authHeader.StartsWith("Bearer "))
                {
                    return BadRequest("No valid authorization header");
                }

                var token = authHeader.Substring("Bearer ".Length).Trim();
                var success = await _ssoRepository.LogoutAsync(token);

                if (success)
                {
                    _logger.LogInformation("Logout successful");
                    return Ok(new { Message = "Logout successful" });
                }

                return BadRequest(new { Message = "Logout failed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }
    }
}
