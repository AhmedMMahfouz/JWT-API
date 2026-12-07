using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Pkcs;

namespace JWTAuthentication.Models
{
    [Owned]
    public class RefreshToken
    {
        public int id { get; set; }
        public string Token { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool Isexpire => DateTime.UtcNow > ExpiresAt;
        public bool IsActive => !Isexpire && RevokedAt==null;
        public AppUser user { get; set; }
        public string UserId { get; set; }
        
    }
}
