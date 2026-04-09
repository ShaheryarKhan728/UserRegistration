using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to initiate the migration process for existing customers.
    /// </summary>
    public class InitiateMigrationCommand : IRequest<UserResponseDto>
    {
        /// <summary>
        /// Existing customer details for migration.
        /// </summary>
        public required UserRequestDto CustomerDetails { get; set; }
    }
}
