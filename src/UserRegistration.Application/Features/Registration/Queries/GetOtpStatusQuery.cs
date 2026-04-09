using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Queries
{
    /// <summary>
    /// Query to get OTP verification status for a user.
    /// </summary>
    public class GetOtpStatusQuery : IRequest<OtpVerificationResponseDto?>
    {
        /// <summary>
        /// User ID to check OTP status for.
        /// </summary>
        public required Guid UserId { get; set; }

        /// <summary>
        /// Channel: Mobile (1) or Email (2).
        /// </summary>
        public int Channel { get; set; }
    }
}
