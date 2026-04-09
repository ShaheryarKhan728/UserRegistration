using MediatR;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to create PIN for user account.
    /// Validates PIN format and stores hashed PIN in database.
    /// </summary>
    public class CreatePinCommand : IRequest<bool>
    {
        /// <summary>
        /// User ID for PIN creation.
        /// </summary>
        public required Guid UserId { get; set; }

        /// <summary>
        /// PIN to be created (6 digits, will be hashed).
        /// </summary>
        public required string PIN { get; set; }
    }
}
