using System.ComponentModel.DataAnnotations;

namespace JWTAuthentication.DTO
{
    public class LoginDTO
    {
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
