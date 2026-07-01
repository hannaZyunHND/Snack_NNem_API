using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<T> : ControllerBase where T : Base
    {
        protected readonly IBaseRepository<T> _baseRepository;
        protected readonly IConfiguration _configuration;
        protected readonly IWebHostEnvironment _environment;
        protected readonly string _tableName;

        public BaseController(IBaseRepository<T> baseRepository, IConfiguration configuration, IWebHostEnvironment environment)
        {
            _baseRepository = baseRepository;
            _configuration = configuration;
            _environment = environment;
            _tableName = typeof(T).Name;
        }

        // Helper method để lấy IP address
        protected string GetClientIPAddress()
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            // Xử lý trường hợp có proxy hoặc load balancer
            if (HttpContext.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim();
            }
            else if (HttpContext.Request.Headers.ContainsKey("X-Real-IP"))
            {
                ipAddress = HttpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
            }

            return ipAddress ?? "Unknown";
        }

        // Helper method để lấy endpoint
        protected string GetEndpoint()
        {
            return $"{HttpContext.Request.Method} {HttpContext.Request.Path}{HttpContext.Request.QueryString}";
        }


        [HttpGet]
        [Route("getAll")]
        public virtual async Task<IActionResult> GetAllAsync()
        {
            var response = await _baseRepository.GetAllAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("getById/{id}")]
        public virtual async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _baseRepository.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("create")]
        public virtual async Task<IActionResult> CreateAsync([FromBody] T entity)
        {
            var response = await _baseRepository.CreateAsync(entity);
            return Ok(response);
        }

        [HttpPost]
        [Route("createMultiple")]
        public virtual async Task<IActionResult> CreateMultipleAsync([FromBody] List<T> entities)
        {
            var response = await _baseRepository.CreateMultipleAsync(entities);
            return Ok(response);
        }

        [HttpPost]
        [Route("update")]
        public virtual async Task<IActionResult> UpdateAsync([FromBody] T entity)
        {
            var response = await _baseRepository.UpdateAsync(entity);
            return Ok(response);
        }
        [HttpPost]
        [Route("updateMultiple")]
        public virtual async Task<IActionResult> UpdateMultipleAsync([FromBody] List<T> entities)
        {
            var response = await _baseRepository.UpdateMultipleAsync(entities);
            return Ok(response);
        }
        [HttpPost]
        [Route("delete")]
        public virtual async Task<IActionResult> DeleteAsync([FromBody] T entity)
        {
            var response = await _baseRepository.SoftDeleteAsync(entity);
            return Ok(response);
        }

        [HttpGet]
        [Route("autoGenerateCodeAsync/{prefix}")]
        public virtual async Task<IActionResult> AutoGenerateCodeAsync(string prefix)
        {
            var response = await _baseRepository.AutoGenerateCodeAsync(prefix);
            return Ok(response);
        }




    }
}
