using FluentAssertions;
using UserRegistration.Domain.Exceptions;

namespace UserRegistration.Domain.Tests
{
    /// <summary>
    /// Tests for domain exceptions.
    /// </summary>
    public class DomainExceptionTests
    {
        [Fact]
        public void NotFoundException_ShouldCreateWithMessage()
        {
            // Arrange
            var message = "User not found";

            // Act
            var exception = new NotFoundException(message);

            // Assert
            exception.Message.Should().Be(message);
            exception.Should().BeOfType<NotFoundException>();
        }

        [Fact]
        public void ValidationException_ShouldCreateWithMessage()
        {
            // Arrange
            var message = "Validation failed";

            // Act
            var exception = new ValidationException(message);

            // Assert
            exception.Message.Should().Be(message);
            exception.Should().BeOfType<ValidationException>();
        }

        [Fact]
        public void BusinessRuleException_ShouldCreateWithMessage()
        {
            // Arrange
            var message = "Unable to complete operation";

            // Act
            var exception = new BusinessRuleException(message);

            // Assert
            exception.Message.Should().Be(message);
            exception.Should().BeOfType<BusinessRuleException>();
        }

        [Fact]
        public void DomainException_ShouldBeThrowableAndCatchable()
        {
            // Arrange
            var message = "Test error";

            // Act & Assert
            Action act = () => throw new NotFoundException(message);
            act.Should().Throw<NotFoundException>().WithMessage(message);
        }

        [Fact]
        public void MultipleExceptions_ShouldBeDifferentiable()
        {
            // Arrange
            var notFound = new NotFoundException("Not found");
            var validation = new ValidationException("Invalid");
            var businessRule = new BusinessRuleException("Rule broken");

            // Act & Assert
            notFound.Should().BeOfType<NotFoundException>();
            validation.Should().BeOfType<ValidationException>();
            businessRule.Should().BeOfType<BusinessRuleException>();

            notFound.Should().NotBeOfType<ValidationException>();
            validation.Should().NotBeOfType<BusinessRuleException>();
        }
    }
}
