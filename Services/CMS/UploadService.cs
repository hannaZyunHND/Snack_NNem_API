using System.Net.Http.Headers;
using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.UploadService;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IUploadService
    {
        Task<UploadServiceResponse<UploadSingleResponseDTO>> UploadSingleAsync(IFormFile file, CancellationToken cancellationToken = default);
        Task<UploadServiceResponse<UploadMultipleResponseDTO>> UploadMultipleAsync(IEnumerable<IFormFile> files, CancellationToken cancellationToken = default);
    }

    public class UploadService : IUploadService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UploadService> _logger;

        public UploadService(HttpClient httpClient, IConfiguration configuration, ILogger<UploadService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public Task<UploadServiceResponse<UploadSingleResponseDTO>> UploadSingleAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
            {
                return Task.FromResult(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = false,
                    StatusCode = StatusCodes.Status400BadRequest,
                    Data = new UploadSingleResponseDTO
                    {
                        Success = false,
                        Message = "File không hợp lệ"
                    }
                });
            }

            return ForwardMultipartAsync<UploadSingleResponseDTO>("/api/image/upload", new[] { file }, "file", cancellationToken);
        }

        public Task<UploadServiceResponse<UploadMultipleResponseDTO>> UploadMultipleAsync(IEnumerable<IFormFile> files, CancellationToken cancellationToken = default)
        {
            var fileList = files?.Where(f => f != null && f.Length > 0).ToList() ?? new List<IFormFile>();
            if (fileList.Count == 0)
            {
                return Task.FromResult(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = false,
                    StatusCode = StatusCodes.Status400BadRequest,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = false,
                        Message = "Danh sách file rỗng hoặc không hợp lệ"
                    }
                });
            }

            return ForwardMultipartAsync<UploadMultipleResponseDTO>("/api/image/upload-multiple", fileList, "files", cancellationToken);
        }

        private async Task<UploadServiceResponse<T>> ForwardMultipartAsync<T>(
            string endpoint,
            IEnumerable<IFormFile> files,
            string formKey,
            CancellationToken cancellationToken)
            where T : class, new()
        {
            var baseUrl = _configuration["S3:UploadURL"]?.TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return new UploadServiceResponse<T>
                {
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Data = BuildFallbackData<T>("Thiếu cấu hình S3:UploadURL")
                };
            }

            var requestUrl = $"{baseUrl}{endpoint}";

            try
            {
                using var form = new MultipartFormDataContent();
                foreach (var file in files)
                {
                    var stream = file.OpenReadStream();
                    var streamContent = new StreamContent(stream);
                    streamContent.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType ?? "application/octet-stream");
                    form.Add(streamContent, formKey, file.FileName);
                }

                using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
                {
                    Content = form
                };

                using var response = await _httpClient.SendAsync(request, cancellationToken);
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var parsedData = JsonConvert.DeserializeObject<T>(content);

                return new UploadServiceResponse<T>
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Data = parsedData ?? BuildFallbackData<T>("Không parse được dữ liệu từ upload service")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi gọi upload service ngoài tại {RequestUrl}", requestUrl);
                return new UploadServiceResponse<T>
                {
                    Success = false,
                    StatusCode = StatusCodes.Status502BadGateway,
                    Data = BuildFallbackData<T>("Không thể kết nối upload service")
                };
            }
        }

        private static T BuildFallbackData<T>(string message) where T : class, new()
        {
            if (typeof(T) == typeof(UploadSingleResponseDTO))
            {
                return (T)(object)new UploadSingleResponseDTO
                {
                    Success = false,
                    Message = message
                };
            }

            if (typeof(T) == typeof(UploadMultipleResponseDTO))
            {
                return (T)(object)new UploadMultipleResponseDTO
                {
                    Success = false,
                    Message = message
                };
            }

            return new T();
        }
    }

}
