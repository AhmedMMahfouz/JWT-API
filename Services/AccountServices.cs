using AutoMapper;
using FluentValidation;
using JWTAuthentication.DTO;
using JWTAuthentication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace JWTAuthentication.Services
{
    public class AccountServices : IAccountServices
    {
        #region DI
        private readonly IValidator<RegestrationDTO> _validator;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly JwtGenerator _jwtGenerator;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountServices(IValidator<RegestrationDTO> validator, IMapper mapper, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, JwtGenerator jwtGenerator)
        {
            _validator = validator;
            _mapper = mapper;
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtGenerator = jwtGenerator;
        }
        #endregion
        public async Task<RegistrationResultDTO> RegisterUserAsync(RegestrationDTO model)
        {
            var validationResult = await _validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return new RegistrationResultDTO
                {
                    Errors = errors,
                    IsSuccess = false
                };
               
            }
            var user = _mapper.Map<AppUser>(model);
            if(user == null)
            {
                return new RegistrationResultDTO
                {
                    Errors = new List<string> { "Mapping failed" },
                    IsSuccess = false
                };
            }
            var result = await _userManager.CreateAsync(user, model.Password);
            if(!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return new RegistrationResultDTO
                {
                    Errors = errors,
                    IsSuccess = false
                };
            }
            return new RegistrationResultDTO
            {
                IsSuccess = true
            };
        }
        public async Task<AuthenticationDTo> LoginAsync(LoginDTO model)
        {
           var user = await _userManager.Users.Include(u => u.Tokens)
                .FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Invalid Email or Password"
                };
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Invalid Email or Password"
                };
            //generate JWT token
            
            var token= await _jwtGenerator.GenerateTokenAsync(user);
            if(token is null)
            {
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Failed to generate token"
                };
            }
            var existingToken = user.Tokens.FirstOrDefault(t => t.ExpiresAt > DateTime.UtcNow && t.RevokedAt == null);

            if (existingToken is not null)
            {
                // already have a token valid and not expired, so we can reuse it
                
                return new AuthenticationDTo
                {
                    Token = token,
                    IsAuthenticated = true,
                    Message = "Login Successful",
                    RefreshToken = existingToken.Token,
                    Expiration = existingToken.ExpiresAt


                };
            }
            var Token = GenerateRefreshToken();
            var refreshToken = new RefreshToken
            {
                Token = Token,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id,
                 
            };
            user.Tokens.Add(refreshToken);
           var updateResult= await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Failed to save Refresh Token"
                };
            }

            return new AuthenticationDTo
            {
                Token = token,
                IsAuthenticated = true,
                Message = "Login Successful",
                RefreshToken = Token,
                Expiration = DateTime.UtcNow.AddDays(7)
            };


        }

        public async Task<AuthenticationDTo> RefreshTokenAsync(string refreshToken)
        {
            var user = _userManager.Users.Include(u => u.Tokens).FirstOrDefault(u => u.Tokens.Any(t => t.Token == refreshToken));
            if (user == null)
            {
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Invalid Refresh Token"
                };
            }

            var token = user.Tokens.First(t => t.Token == refreshToken);
            if (!token.IsActive)
            {
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Invalid or Expired Refresh Token"
                };
            }
            // Generate a new JWT token
            var newJwtToken = await _jwtGenerator.GenerateTokenAsync(user);
            if (newJwtToken is null)
            {
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Failed to generate new JWT token"
                };
            }
            // Optionally, you can revoke the old refresh token and generate a new one
            token.RevokedAt = DateTime.UtcNow;
            var newRefreshTokenValue = GenerateRefreshToken();
            var newRefreshToken = new RefreshToken
            {
                Token = newRefreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };
            user.Tokens!.Add(newRefreshToken);
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return new AuthenticationDTo
                {
                    IsAuthenticated = false,
                    Message = "Failed to save new Refresh Token"
                };
            }
            return new AuthenticationDTo
            {
                Token = newJwtToken,
                IsAuthenticated = true,
                Message = "Token refreshed successfully",
                RefreshToken = newRefreshTokenValue,
                Expiration = DateTime.UtcNow.AddDays(7)
            };
        }

        private string GenerateRefreshToken()
        {
            var random = new byte[32];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(random);
            return Convert.ToBase64String(random);
        }

    }
}
