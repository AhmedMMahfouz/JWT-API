using Microsoft.AspNetCore.Identity;

namespace JWTAuthentication.Models
{
    public class AppUser:IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
       public ICollection<RefreshToken> Tokens { get; set; }=new List<RefreshToken>();
    }
}
