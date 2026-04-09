using MediatR;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to accept privacy policy during registration.
    /// </summary>
    public class AcceptPrivacyPolicyCommand : IRequest<bool>
    {
        /// <summary>
        /// User ID accepting the privacy policy.
        /// </summary>
        public required Guid UserId { get; set; }
    }
}
