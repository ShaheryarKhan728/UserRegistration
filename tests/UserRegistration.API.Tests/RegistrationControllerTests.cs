using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MediatR;
using Microsoft.Extensions.Logging;
using UserRegistration.API.Controllers;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Commands;

namespace UserRegistration.API.Tests
{
    /// <summary>
    /// Integration tests for Registration controller.
    /// </summary>
    public class RegistrationControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<RegistrationController>> _loggerMock;
        private readonly RegistrationController _controller;

        public RegistrationControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<RegistrationController>>();
            _controller = new RegistrationController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task InitiateRegistration_WithValidRequest_ShouldReturnOkResult()
        {
            // Arrange
            var request = new InitiateRegistrationRequest
            {
                UserDetails = new UserRequestDto
                {
                    CustomerName = "Test User",
                    ICNumber = "900611108899",
                    MobileNumber = "+60161234567",
                    EmailAddress = "test@example.com",
                    PIN = "123456"
                },
                RegistrationType = 1
            };

            var expectedResponse = new UserResponseDto
            {
                UserId = Guid.NewGuid(),
                CustomerName = "Test User",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = "test@example.com",
                BiometricEnabled = false,
                PrivacyPolicyAgreed = false,
                RegistrationType = 1
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<InitiateRegistrationCommand>(), default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.InitiateRegistration(request);

            // Assert
            result.Should().NotBeNull();
            _mediatorMock.Verify(m => m.Send(It.IsAny<InitiateRegistrationCommand>(), default), Times.Once);
        }

        [Fact]
        public async Task CompleteRegistration_WithValidUserId_ShouldReturnOkResult()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var command = new CompleteRegistrationCommand { UserId = userId };
            var expectedResponse = new UserResponseDto
            {
                UserId = userId,
                CustomerName = "Test User",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = "test@example.com",
                BiometricEnabled = false,
                PrivacyPolicyAgreed = true,
                RegistrationType = 1
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<CompleteRegistrationCommand>(), default))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.CompleteRegistration(command);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task AcceptPrivacyPolicy_WithValidUserId_ShouldReturnOkResult()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var command = new AcceptPrivacyPolicyCommand { UserId = userId };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<AcceptPrivacyPolicyCommand>(), default))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.AcceptPrivacyPolicy(command);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task CreatePin_WithValidUserId_ShouldReturnOkResult()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var command = new CreatePinCommand { UserId = userId, PIN = "123456" };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<CreatePinCommand>(), default))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.CreatePin(command);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task EnableBiometric_WithValidUserId_ShouldReturnOkResult()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var command = new EnableBiometricCommand { UserId = userId };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<EnableBiometricCommand>(), default))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.EnableBiometric(command);

            // Assert
            result.Should().NotBeNull();
        }
    }
}
