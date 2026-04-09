using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to initiate the user registration process.
    /// Returns a new user session with ID for subsequent operations.
    /// </summary>
    public class InitiateRegistrationCommand : IRequest<UserResponseDto>
    {
        /// <summary>
        /// User details for registration initiation.
        /// </summary>
        public required UserRequestDto UserDetails { get; set; }

        /// <summary>
        /// Purpose: NewRegistration (1) or Migration (2).
        /// </summary>
        public int RegistrationType { get; set; }
    }
}
