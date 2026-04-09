using FluentAssertions;
using FluentValidation.TestHelper;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Validators;

namespace UserRegistration.Application.Tests
{
    /// <summary>
    /// Tests for UserRequestDto validator.
    /// </summary>
    public class UserRequestDtoValidatorTests
    {
        private readonly UserRequestDtoValidator _validator;

        public UserRequestDtoValidatorTests()
        {
            _validator = new UserRequestDtoValidator();
        }

        [Fact]
        public void UserRequestDto_WithValidData_ShouldPass()
        {
            // Arrange
            var dto = new UserRequestDto
            {
                CustomerName = "John Doe",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = "john@example.com",
                PIN = "135792",
                PrivacyPolicyAgreed = true,
                RegistrationType = 1
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void UserRequestDto_WithMissingName_ShouldFail()
        {
            // Arrange
            var dto = new UserRequestDto
            {
                CustomerName = "",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = "john@example.com",
                PIN = "123456"
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.CustomerName);
        }

        [Fact]
        public void UserRequestDto_WithInvalidEmail_ShouldFail()
        {
            // Arrange
            var dto = new UserRequestDto
            {
                CustomerName = "John Doe",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = "not-an-email",
                PIN = "123456"
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.EmailAddress);
        }

        [Fact]
        public void UserRequestDto_WithShortPin_ShouldFail()
        {
            // Arrange
            var dto = new UserRequestDto
            {
                CustomerName = "John Doe",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = "john@example.com",
                PIN = "12345" // Too short (less than 6 digits)
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.PIN);
        }

        [Fact]
        public void UserRequestDto_WithInvalidICNumber_ShouldFail()
        {
            // Arrange
            var dto = new UserRequestDto
            {
                CustomerName = "John Doe",
                ICNumber = "1234567", // Too short
                MobileNumber = "+60161234567",
                EmailAddress = "john@example.com",
                PIN = "123456"
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ICNumber);
        }

        [Fact]
        public void UserRequestDto_WithInvalidMobileNumber_ShouldFail()
        {
            // Arrange
            var dto = new UserRequestDto
            {
                CustomerName = "John Doe",
                ICNumber = "900611108899",
                MobileNumber = "1234567", // Too short or invalid format
                EmailAddress = "john@example.com",
                PIN = "123456"
            };

            // Act
            var result = _validator.TestValidate(dto);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.MobileNumber);
        }
    }
}
