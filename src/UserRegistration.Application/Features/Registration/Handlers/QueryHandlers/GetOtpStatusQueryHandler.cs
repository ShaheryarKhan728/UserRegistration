using MediatR;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.QueryHandlers
{
    /// <summary>
    /// Handler for GetOtpStatusQuery.
    /// Retrieves latest OTP status for user on specified channel.
    /// </summary>
    public class GetOtpStatusQueryHandler : IRequestHandler<GetOtpStatusQuery, OtpVerificationResponseDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOtpStatusQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<OtpVerificationResponseDto?> Handle(GetOtpStatusQuery request, CancellationToken cancellationToken)
        {
            var otpRecords = await _unitOfWork.OtpVerifications.GetByUserAndChannelAsync(
                request.UserId, 
                request.Channel, 
                cancellationToken);

            var latestOtp = otpRecords.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (latestOtp == null)
                return null;

            return new OtpVerificationResponseDto
            {
                OtpVerificationId = latestOtp.Id,
                UserId = latestOtp.UserId,
                VerificationStatus = latestOtp.VerificationStatus,
                Attempts = latestOtp.Attempts,
                ExpiresAt = latestOtp.ExpiresAt,
                CreatedAt = latestOtp.CreatedAt
            };
        }
    }
}
