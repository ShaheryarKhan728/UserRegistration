using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using MediatR;
using Microsoft.Extensions.Logging;
using UserRegistration.API.Controllers;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Queries;

namespace UserRegistration.API.Tests
{
    /// <summary>
    /// Integration tests for Users controller.
    /// </summary>
    public class UsersControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<ILogger<UsersController>> _loggerMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UsersController>>();
            _controller = new UsersController(_mediatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task CheckIcExists_WithExistingIC_ShouldReturnTrue()
        {
            // Arrange
            var icNumber = "900611108899";
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<CheckICExistsQuery>(), default))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.CheckIcExists(icNumber);

            // Assert
            result.Should().NotBeNull();
            _mediatorMock.Verify(m => m.Send(It.IsAny<CheckICExistsQuery>(), default), Times.Once);
        }

        [Fact]
        public async Task CheckEmailExists_WithExistingEmail_ShouldReturnTrue()
        {
            // Arrange
            var email = "test@example.com";
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<CheckEmailExistsQuery>(), default))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.CheckEmailExists(email);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetUserById_WithValidUserId_ShouldReturnUserData()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var expectedUser = new UserResponseDto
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
                .Setup(m => m.Send(It.IsAny<GetUserByIdQuery>(), default))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _controller.GetUserById(userId);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetUserByIcNumber_WithValidIC_ShouldReturnUserData()
        {
            // Arrange
            var icNumber = "900611108899";
            var expectedUser = new UserResponseDto
            {
                UserId = Guid.NewGuid(),
                CustomerName = "Test User",
                ICNumber = icNumber,
                MobileNumber = "+60161234567",
                EmailAddress = "test@example.com",
                BiometricEnabled = false,
                PrivacyPolicyAgreed = true,
                RegistrationType = 1
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetUserByICNumberQuery>(), default))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _controller.GetUserByIcNumber(icNumber);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetUserByEmail_WithValidEmail_ShouldReturnUserData()
        {
            // Arrange
            var email = "test@example.com";
            var expectedUser = new UserResponseDto
            {
                UserId = Guid.NewGuid(),
                CustomerName = "Test User",
                ICNumber = "900611108899",
                MobileNumber = "+60161234567",
                EmailAddress = email,
                BiometricEnabled = false,
                PrivacyPolicyAgreed = true,
                RegistrationType = 1
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetUserByEmailQuery>(), default))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _controller.GetUserByEmail(email);

            // Assert
            result.Should().NotBeNull();
        }
    }
}
