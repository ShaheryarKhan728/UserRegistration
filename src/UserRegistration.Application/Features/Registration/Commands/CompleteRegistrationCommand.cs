using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to complete the entire registration process.
    /// Marks all steps as completed and activates user account.
    /// </summary>
    public class CompleteRegistrationCommand : IRequest<UserResponseDto>
    {
        /// <summary>
        /// User ID completing registration.
        /// </summary>
        public required Guid UserId { get; set; }
    }
}
