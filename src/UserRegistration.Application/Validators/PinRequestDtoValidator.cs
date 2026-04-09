using FluentValidation;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Validators
{
    /// <summary>
    /// Validator for PinRequestDto ensuring PIN creation input is valid.
    /// Validates: user ID, PIN format, and PIN confirmation match.
    /// </summary>
    public class PinRequestDtoValidator : AbstractValidator<PinRequestDto>
    {
        public PinRequestDtoValidator()
        {
            // User ID validation
            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty)
                .WithMessage("User ID must be a valid GUID");

            // PIN validation
            RuleFor(x => x.PIN)
                .NotEmpty()
                .WithMessage("PIN is required")
                .Length(6, 6)
                .WithMessage("PIN must be exactly 6 digits")
                .Matches(@"^\d{6}$")
                .WithMessage("PIN must contain only digits")
                .Must(x => !AllDigitsSame(x))
                .WithMessage("PIN cannot contain all the same digit (e.g., 111111)")
                .Must(x => !HasSequence(x))
                .WithMessage("PIN cannot contain sequential digits (e.g., 123456, 654321)");

            // PIN Confirmation validation
            RuleFor(x => x.PINConfirmation)
                .NotEmpty()
                .WithMessage("PIN confirmation is required")
                .Length(6, 6)
                .WithMessage("PIN confirmation must be exactly 6 digits")
                .Equal(x => x.PIN)
                .WithMessage("PIN confirmation does not match the PIN entered");
        }

        /// <summary>
        /// Helper method to check if all PIN digits are the same.
        /// </summary>
        private static bool AllDigitsSame(string pin)
        {
            return pin.All(c => c == pin[0]);
        }

        /// <summary>
        /// Helper method to check if PIN contains ascending or descending sequences.
        /// </summary>
        private static bool HasSequence(string pin)
        {
            // Check for ascending sequence (e.g., 123456, 012345)
            for (int i = 0; i < pin.Length - 2; i++)
            {
                int diff1 = pin[i + 1] - pin[i];
                int diff2 = pin[i + 2] - pin[i + 1];

                // Ascending sequence
                if (diff1 == 1 && diff2 == 1)
                    return true;

                // Descending sequence
                if (diff1 == -1 && diff2 == -1)
                    return true;
            }

            return false;
        }
    }
}
