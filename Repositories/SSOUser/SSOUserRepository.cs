using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Snack_NNem_BE.DTOs.SSOAuthenDTO;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Snack_NNem_BE.Repositories.SSOUser
{
    public interface ISSOUserRepository
    {
        Task<bool> CreateUserAsync(RegisterRequestDTO request);
    }

    public class SSOUserRepository : ISSOUserRepository
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SSOUserRepository> _logger;

        public SSOUserRepository(HttpClient httpClient, IConfiguration configuration, ILogger<SSOUserRepository> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> CreateUserAsync(RegisterRequestDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                {
                    _logger.LogWarning("Username hoặc password không hợp lệ khi tạo Keycloak user.");
                    return false;
                }

                var keycloakConfig = _configuration.GetSection("Keycloak");
                var adminToken = await GetAdminAccessTokenAsync(keycloakConfig);

                if (string.IsNullOrWhiteSpace(adminToken))
                {
                    _logger.LogError("Không lấy được access token từ Keycloak khi tạo user.");
                    return false;
                }

                var createUserUrl = $"{keycloakConfig["BaseUrl"]}/admin/realms/{keycloakConfig["Realm"]}/users";

                var userPayload = new
                {
                    username = request.Username,
                    enabled = true,
                    credentials = new[]
                    {
                        new
                        {
                            type = "password",
                            value = request.Password,
                            temporary = false
                        }
                    }
                };

                var jsonContent = new StringContent(JsonSerializer.Serialize(userPayload), Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

                var response = await _httpClient.PostAsync(createUserUrl, jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Tạo Keycloak user thành công cho username: {Username}", request.Username);
                    // Template: có thể bổ sung lưu vào bảng local (ví dụ AccountSetup) nếu cần
                    return true;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    _logger.LogWarning("Keycloak user đã tồn tại cho username: {Username}", request.Username);
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Tạo Keycloak user thất bại: {StatusCode} - {Error}", response.StatusCode, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo Keycloak user cho username: {Username}", request.Username);
                return false;
            }
        }

        private async Task<string> GetAdminAccessTokenAsync(IConfigurationSection keycloakConfig)
        {
            var tokenUrl = $"{keycloakConfig["BaseUrl"]}/realms/{keycloakConfig["Realm"]}/protocol/openid-connect/token";

            var formData = new List<KeyValuePair<string, string>>
            {
                new("grant_type", "client_credentials"),
                new("client_id", keycloakConfig["AccountConfigClienID"] ?? keycloakConfig["ClientId"] ?? string.Empty),
                new("client_secret", keycloakConfig["AccountConfigClientSecret"] ?? keycloakConfig["ClientSecret"] ?? string.Empty)
            };

            var content = new FormUrlEncodedContent(formData);
            var response = await _httpClient.PostAsync(tokenUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Lấy access token thất bại: {StatusCode} - {Error}", response.StatusCode, error);
                return string.Empty;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<KeycloakAdminTokenResponse>(responseContent);
            return tokenResponse?.AccessToken ?? string.Empty;
        }

        private class KeycloakAdminTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; } = string.Empty;

            [JsonPropertyName("token_type")]
            public string TokenType { get; set; } = string.Empty;

            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
        }
    }
}

