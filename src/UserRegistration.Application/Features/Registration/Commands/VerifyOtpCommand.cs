using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Commands
{
    /// <summary>
    /// Command to verify an OTP code sent to user.
    /// Returns verification status and user information.
    /// </summary>
    public class VerifyOtpCommand : IRequest<OtpVerificationResponseDto>
    {
        /// <summary>
        /// OTP verification details including code, user ID, and channel.
        /// </summary>
        public required OtpVerifyRequestDto OtpDetails { get; set; }
    }
}
