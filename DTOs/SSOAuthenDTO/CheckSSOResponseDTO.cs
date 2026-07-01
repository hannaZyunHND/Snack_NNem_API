namespace Snack_NNem_BE.DTOs.SSOAuthenDTO
{
    public class CheckSSOResponseDTO
    {
        public string Message { get; set; } = "SSO Authorize worked";
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool IsAuthenticated { get; set; }
    }
}
