using System.ComponentModel.DataAnnotations;

namespace Snack_NNem_BE.DTOs.SSOAuthenDTO
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;
    }
}
