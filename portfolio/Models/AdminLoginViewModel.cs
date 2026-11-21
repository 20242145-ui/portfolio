using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Enter your username or email.")]
        public string UserNameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}