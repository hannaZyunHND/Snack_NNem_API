using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.DTOs.SSOAuthenDTO;
using Snack_NNem_BE.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Snack_NNem_BE.Repositories.SSOAuthen
{
    public interface ISSOAuthenRepository
    {
        Task<LoginResponseDTO> LoginAsync(LoginRequestDTO request);
        Task<bool> LogoutAsync(string accessToken);
        Task<CheckSSOResponseDTO> ValidateTokenAsync(string accessToken);
    }

    public class SSOAuthenRepository : ISSOAuthenRepository
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SSOAuthenRepository> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public SSOAuthenRepository(HttpClient httpClient, IConfiguration configuration, ILogger<SSOAuthenRepository> logger, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            try
            {
                var keycloakConfig = _configuration.GetSection("Keycloak");
                var tokenUrl = $"{keycloakConfig["BaseUrl"]}/realms/{keycloakConfig["Realm"]}/protocol/openid-connect/token";

                var formData = new List<KeyValuePair<string, string>>
                {
                    new("grant_type", "password"),
                    new("client_id", keycloakConfig["ClientId"]!),
                    new("client_secret", keycloakConfig["ClientSecret"]!),
                    new("username", request.Username),
                    new("password", request.Password)
                };

                var formContent = new FormUrlEncodedContent(formData);
                var response = await _httpClient.PostAsync(tokenUrl, formContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Keycloak response: {Response}", responseContent);
                    var tokenResponse = JsonSerializer.Deserialize<KeycloakTokenResponse>(responseContent);

                    if (tokenResponse != null)
                    {
                        // Get user info from Keycloak
                        var userInfo = await GetUserInfoAsync(tokenResponse.AccessToken);

                        // Fallback nếu UserInfo 403 - tạo userInfo từ request với GUID cố định
                        if (userInfo == null)
                        {
                            _logger.LogWarning("UserInfo failed, creating fallback userInfo");
                            // Tạo GUID cố định dựa trên username để tránh tạo user mới mỗi lần
                            using var md5 = MD5.Create();
                            var usernameHash = md5.ComputeHash(Encoding.UTF8.GetBytes(request.Username));
                            var fallbackId = new Guid(usernameHash);

                            userInfo = new KeycloakUserInfo
                            {
                                Sub = fallbackId.ToString(),
                                PreferredUsername = request.Username,
                                Email = $"{request.Username}@iqschool.vn"
                            };
                        }

                        // Tự động tạo user trong Identity Framework nếu chưa có
                        var dbUser = await CreateOrUpdateUserAsync(userInfo);

                        // Tạo .NET JWT token với database user info
                        var dotnetToken = await GenerateDotNetJwtTokenAsync(userInfo, dbUser);
                        _logger.LogInformation("Generated .NET token: {Token}", dotnetToken);
                        _logger.LogInformation("Keycloak access token: {Token}", tokenResponse.AccessToken);

                        return new LoginResponseDTO
                        {
                            Success = true,
                            AccessToken = dotnetToken,
                            UserId = dbUser?.Id ?? "",
                            UserName = userInfo?.PreferredUsername ?? request.Username,
                            Email = userInfo?.Email ?? "",
                            ExpiresAt = DateTime.UtcNow.AddHours(5), // 1 hour expiry
                            Message = "Login successful"
                        };
                    }
                }

                _logger.LogWarning("Login failed for user: {Username}", request.Username);
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Invalid credentials"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user: {Username}", request.Username);
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Login failed due to server error"
                };
            }
        }

        public async Task<bool> LogoutAsync(string accessToken)
        {
            try
            {
                var keycloakConfig = _configuration.GetSection("Keycloak");
                var logoutUrl = $"{keycloakConfig["BaseUrl"]}/realms/{keycloakConfig["Realm"]}/protocol/openid-connect/logout";

                var formData = new List<KeyValuePair<string, string>>
                {
                    new("client_id", keycloakConfig["ClientId"]!),
                    new("client_secret", keycloakConfig["ClientSecret"]!),
                    new("refresh_token", accessToken)
                };

                var formContent = new FormUrlEncodedContent(formData);
                var response = await _httpClient.PostAsync(logoutUrl, formContent);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return false;
            }
        }

        public async Task<CheckSSOResponseDTO> ValidateTokenAsync(string accessToken)
        {
            try
            {
                var userInfo = await GetUserInfoAsync(accessToken);

                if (userInfo != null)
                {
                    return new CheckSSOResponseDTO
                    {
                        Message = "SSO Authorize worked",
                        UserId = userInfo.Sub,
                        UserName = userInfo.PreferredUsername,
                        IsAuthenticated = true
                    };
                }

                return new CheckSSOResponseDTO
                {
                    Message = "Invalid token",
                    IsAuthenticated = false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating token");
                return new CheckSSOResponseDTO
                {
                    Message = "Token validation failed",
                    IsAuthenticated = false
                };
            }
        }

        private async Task<KeycloakUserInfo?> GetUserInfoAsync(string accessToken)
        {
            try
            {
                var keycloakConfig = _configuration.GetSection("Keycloak");
                var userInfoUrl = $"{keycloakConfig["BaseUrl"]}/realms/{keycloakConfig["Realm"]}/protocol/openid-connect/userinfo";

                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.GetAsync(userInfoUrl);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<KeycloakUserInfo>(content);
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user info");
                return null;
            }
        }

        private async Task<IdentityUser?> CreateOrUpdateUserAsync(KeycloakUserInfo? userInfo)
        {
            if (userInfo == null) return null;

            try
            {
                // Tìm user theo Username thay vì ID (để tránh tạo user mới mỗi lần)
                var existingUser = await _userManager.FindByNameAsync(userInfo.PreferredUsername);

                if (existingUser == null)
                {
                    // Tạo user mới với ID cố định từ username
                    var newUser = new ApplicationUser
                    {
                        Id = userInfo.Sub, // Vẫn dùng Sub từ Keycloak nếu có
                        UserName = userInfo.PreferredUsername,
                        Email = userInfo.Email,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(newUser);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Created new user: {Username} with ID: {UserId}",
                            userInfo.PreferredUsername, newUser.Id);
                        return newUser;
                    }
                    else
                    {
                        _logger.LogError("Failed to create user: {Errors}",
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                        return null;
                    }
                }
                else
                {
                    // Cập nhật thông tin user nếu cần
                    if (existingUser.Email != userInfo.Email)
                    {
                        existingUser.Email = userInfo.Email;
                        await _userManager.UpdateAsync(existingUser);
                    }

                    _logger.LogInformation("Updated existing user: {Username}", userInfo.PreferredUsername);
                    return existingUser;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating user: {Username}", userInfo.PreferredUsername);
                return null;
            }
        }

        private async Task<string> GenerateDotNetJwtTokenAsync(KeycloakUserInfo? userInfo, IdentityUser? dbUser)
        {
            if (userInfo == null) return string.Empty;

            try
            {
                var secretKey = _configuration["Jwt:SecretKey"];
                var issuer = _configuration["Jwt:Issuer"];
                var audience = _configuration["Jwt:Audience"];

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, dbUser?.Id ?? userInfo.Sub),
                    new Claim(ClaimTypes.Name, userInfo.PreferredUsername),
                    new Claim(ClaimTypes.Email, userInfo.Email ?? ""),
                    new Claim("preferred_username", userInfo.PreferredUsername),
                    new Claim("sub", dbUser?.Id ?? userInfo.Sub)
                };

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating .NET JWT token");
                return string.Empty;
            }
        }
    }

    // Keycloak response models
    public class KeycloakTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; } = string.Empty;

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = string.Empty;
    }

    public class KeycloakUserInfo
    {
        public string Sub { get; set; } = string.Empty;
        public string PreferredUsername { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string GivenName { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
    }
}
