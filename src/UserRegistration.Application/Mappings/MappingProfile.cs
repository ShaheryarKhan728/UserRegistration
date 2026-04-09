using AutoMapper;
using UserRegistration.Application.Dtos;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for mapping between domain entities and DTOs.
    /// Handles User, OtpVerification, and RegistrationStep entity mappings.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User entity mappings
            CreateMap<UserRequestDto, User>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

            // OtpVerification entity mappings
            CreateMap<OtpRequestDto, OtpVerification>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

            CreateMap<OtpVerification, OtpVerificationResponseDto>()
                .ForMember(dest => dest.OtpVerificationId, opt => opt.MapFrom(src => src.Id));

            // RegistrationStep entity mappings
            CreateMap<RegistrationStep, RegistrationStepResponseDto>()
                .ForMember(dest => dest.StepId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
