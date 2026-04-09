using FluentValidation;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Validators
{
    /// <summary>
    /// Validator for OtpRequestDto ensuring OTP request parameters are valid.
    /// Validates: user ID and channel selection.
    /// </summary>
    public class OtpRequestDtoValidator : AbstractValidator<OtpRequestDto>
    {
        public OtpRequestDtoValidator()
        {
            // User ID validation
            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty)
                .WithMessage("User ID must be a valid GUID");

            // Channel validation (Mobile = 1, Email = 2)
            RuleFor(x => x.Channel)
                .InclusiveBetween(1, 2)
                .WithMessage("Channel must be 1 (Mobile) or 2 (Email)");

            // Purpose validation (optional but if provided, validate format)
            RuleFor(x => x.Purpose)
                .Matches(@"^[a-z_]+$")
                .When(x => !string.IsNullOrEmpty(x.Purpose))
                .WithMessage("Purpose must contain only lowercase letters and underscores");
        }
    }
}
