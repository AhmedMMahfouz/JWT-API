using AutoMapper;
using JWTAuthentication.DTO;
using JWTAuthentication.Models;

namespace JWTAuthentication.MapProfile
{
    public class RegistrationProfile :Profile
    {
        public RegistrationProfile()
        {
            CreateMap<RegestrationDTO, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));       
        }
    }
}
