using FluentAssertions;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Enums;

namespace UserRegistration.Domain.Tests
{
    /// <summary>
    /// Tests for User entity validation and business rules.
    /// </summary>
    public class UserEntityTests
    {
        [Fact]
        public void UserEntity_ShouldHaveDefaultValues()
        {
            // Arrange & Act
            var user = new User();

            // Assert
            user.Id.Should().NotBeEmpty();
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UserEntity_ShouldInitializeWithProvidedValues()
        {
            // Arrange
            var id = Guid.NewGuid();
            var name = "Test User";
            var icNumber = "900611108899";
            var email = "test@example.com";
            var mobile = "+60161234567";

            // Act
            var user = new User
            {
                Id = id,
                CustomerName = name,
                ICNumber = icNumber,
                EmailAddress = email,
                MobileNumber = mobile,
                RegistrationType = (int)RegistrationType.NewRegistration
            };

            // Assert
            user.Id.Should().Be(id);
            user.CustomerName.Should().Be(name);
            user.ICNumber.Should().Be(icNumber);
            user.EmailAddress.Should().Be(email);
            user.MobileNumber.Should().Be(mobile);
            user.RegistrationType.Should().Be((int)RegistrationType.NewRegistration);
        }

        [Fact]
        public void UserEntity_ShouldTrackCreationAndUpdateTimes()
        {
            // Arrange
            var now = DateTime.UtcNow;
            var user = new User { Id = Guid.NewGuid() };

            // Act & Assert
            user.CreatedAt.Should().BeOnOrAfter(now.AddSeconds(-1));
            user.UpdatedAt.Should().BeOnOrAfter(now.AddSeconds(-1));
        }

        [Fact]
        public void UserEntity_SetRegistrationType_ShouldRespectValidValues()
        {
            // Arrange
            var user = new User { Id = Guid.NewGuid() };

            // Act
            user.RegistrationType = (int)RegistrationType.Migration;

            // Assert
            user.RegistrationType.Should().Be((int)RegistrationType.Migration);
        }

        [Fact]
        public void UserEntity_SetBiometricEnabled_ShouldUpdateProperty()
        {
            // Arrange
            var user = new User { Id = Guid.NewGuid() };

            // Act
            user.BiometricEnabled = true;

            // Assert
            user.BiometricEnabled.Should().BeTrue();
        }

        [Fact]
        public void UserEntity_MultipleUsersWithDifferentIds_ShouldNotBeEqual()
        {
            // Arrange
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();
            var user1 = new User { Id = id1, CustomerName = "User1" };
            var user2 = new User { Id = id2, CustomerName = "User1" };

            // Act & Assert
            user1.Id.Should().NotBe(user2.Id);
        }

        [Fact]
        public void UserEntity_WhenPrivacyPolicyAccepted_PropertyShouldUpdate()
        {
            // Arrange
            var user = new User { Id = Guid.NewGuid() };

            // Act
            user.PrivacyPolicyAgreed = true;

            // Assert
            user.PrivacyPolicyAgreed.Should().BeTrue();
        }
    }
}
