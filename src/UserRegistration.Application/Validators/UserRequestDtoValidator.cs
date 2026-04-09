using FluentValidation;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Validators
{
    /// <summary>
    /// Validator for UserRequestDto ensuring all user input is valid before processing.
    /// Validates: customer name, IC number, mobile, email, PIN, and registration type.
    /// </summary>
    public class UserRequestDtoValidator : AbstractValidator<UserRequestDto>
    {
        public UserRequestDtoValidator()
        {
            // Customer Name validation
            RuleFor(x => x.CustomerName)
                .NotEmpty()
                .WithMessage("Customer name is required")
                .Length(2, 255)
                .WithMessage("Customer name must be between 2 and 255 characters")
                .Matches(@"^[a-zA-Z\s'-]+$")
                .WithMessage("Customer name can only contain letters, spaces, hyphens, and apostrophes");

            // IC Number validation (Malaysian format: 12 digits)
            RuleFor(x => x.ICNumber)
                .NotEmpty()
                .WithMessage("IC number is required")
                .Matches(@"^\d{12}$")
                .WithMessage("IC number must be exactly 12 digits");

            // Mobile Number validation (Malaysian format: +601 or 01)
            RuleFor(x => x.MobileNumber)
                .NotEmpty()
                .WithMessage("Mobile number is required")
                .Matches(@"^(\+?601|01)[0-9]{8,9}$")
                .WithMessage("Mobile number must be in Malaysian format (e.g., 01123456789 or +60112345678)");

            // Email validation
            RuleFor(x => x.EmailAddress)
                .NotEmpty()
                .WithMessage("Email address is required")
                .EmailAddress()
                .WithMessage("Email address is invalid")
                .Length(5, 255)
                .WithMessage("Email address must be between 5 and 255 characters");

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

            // Registration Type validation
            RuleFor(x => x.RegistrationType)
                .InclusiveBetween(1, 2)
                .WithMessage("Registration type must be 1 (NewRegistration) or 2 (Migration)");

            // Privacy Policy validation
            RuleFor(x => x.PrivacyPolicyAgreed)
                .Equal(true)
                .WithMessage("Privacy policy must be accepted to proceed");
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

                // Ascending sequence (each digit increases by predetermined amount)
                if (diff1 == 1 && diff2 == 1)
                    return true;

                // Descending sequence (each digit decreases by predetermined amount)
                if (diff1 == -1 && diff2 == -1)
                    return true;
            }

            return false;
        }
    }
}
