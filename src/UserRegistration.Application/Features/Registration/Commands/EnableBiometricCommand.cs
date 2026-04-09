using MediatR;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to enable biometric authentication for user account.
    /// </summary>
    public class EnableBiometricCommand : IRequest<bool>
    {
        /// <summary>
        /// User ID for biometric enablement.
        /// </summary>
        public required Guid UserId { get; set; }
    }
}
