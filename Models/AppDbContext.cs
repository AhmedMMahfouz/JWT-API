using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthentication.Models
{
    public class AppDbContext:IdentityDbContext<AppUser,IdentityRole, string>
    {
        public DbSet<RefreshToken> Tokens { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options)  : base(options)
        {
            
        }
        public DbSet<AppUser> AppUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

    }
}
