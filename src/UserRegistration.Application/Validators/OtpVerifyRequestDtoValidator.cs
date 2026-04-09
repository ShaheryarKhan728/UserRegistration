using FluentValidation;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Validators
{
    /// <summary>
    /// Validator for OtpVerifyRequestDto ensuring OTP verification input is valid.
    /// Validates: user ID, OTP code format, and channel.
    /// </summary>
    public class OtpVerifyRequestDtoValidator : AbstractValidator<OtpVerifyRequestDto>
    {
        public OtpVerifyRequestDtoValidator()
        {
            // User ID validation
            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty)
                .WithMessage("User ID must be a valid GUID");

            // OTP Code validation (6 digits)
            RuleFor(x => x.OtpCode)
                .NotEmpty()
                .WithMessage("OTP code is required")
                .Length(6, 6)
                .WithMessage("OTP code must be exactly 6 digits")
                .Matches(@"^\d{6}$")
                .WithMessage("OTP code must contain only digits");

            // Channel validation (Mobile = 1, Email = 2)
            RuleFor(x => x.Channel)
                .InclusiveBetween(1, 2)
                .WithMessage("Channel must be 1 (Mobile) or 2 (Email)");
        }
    }
}
