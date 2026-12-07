using System.Text.Json.Serialization;

namespace JWTAuthentication.DTO
{
    public class AuthenticationDTo
    {
        public string Token { get; set; } = default!;
        public DateTime Expiration { get; set; }
        [JsonIgnore]
        public string RefreshToken { get; set; }
        public string Email { get; set; } = default!;
        public bool IsAuthenticated { get; set; }
        public string Message { get; set; } = default!;
    }
}
