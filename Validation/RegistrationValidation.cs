using FluentValidation;
using JWTAuthentication.DTO;
using JWTAuthentication.Models;
using Microsoft.AspNetCore.Identity;

namespace JWTAuthentication.Validation
{
    public class RegistrationValidation:AbstractValidator<RegestrationDTO>
    {
        public RegistrationValidation(UserManager<AppUser> _usermanager)
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("First Name is required");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Last Name is required");
            RuleFor(x => x.Email)
                      .Cascade(CascadeMode.Stop)
                      .NotEmpty()
                      .WithMessage("Email is required")
                      .EmailAddress()
                      .WithMessage("Invalid Email Address")
                      .MustAsync(async (email, cancellation) =>
                      {
                          var user = await _usermanager.FindByEmailAsync(email);
                          return user == null;
                      })
                      .WithMessage("Email already exists");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required").MinimumLength(6).WithMessage("Password must be at least 6 characters long");
            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage("Confirm Password is required").Equal(x => x.Password).WithMessage("Passwords do not match");
           
        }
    }
}
