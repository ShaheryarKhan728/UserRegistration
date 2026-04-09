using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to complete the migration process for existing customers.
    /// Marks migration as successful and activates customer account.
    /// </summary>
    public class CompleteMigrationCommand : IRequest<UserResponseDto>
    {
        /// <summary>
        /// User ID completing migration.
        /// </summary>
        public required Guid UserId { get; set; }
    }
}
