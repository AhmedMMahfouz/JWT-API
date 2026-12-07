using JWTAuthentication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JWTAuthentication.Services
{
    public class JwtGenerator
    {
        private readonly JWT _jwt;
        public JwtGenerator(IOptions<JWT> jwtOptions)
        {
            _jwt = jwtOptions.Value;
        }
        public async Task<string> GenerateTokenAsync(AppUser user)
        {
            var Claims=new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim("uid", user.Id)
            };
            var securitykey= new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwt.Key));
            var credential = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);
            var Jwt= new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: Claims,
                expires: DateTime.Now.AddMinutes(_jwt.DurationInMinutes),
                signingCredentials: credential
                );

            return new JwtSecurityTokenHandler().WriteToken(Jwt);
        }


    }
}
