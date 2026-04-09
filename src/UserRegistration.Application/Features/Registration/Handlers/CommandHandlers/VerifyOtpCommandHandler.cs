using MediatR;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for VerifyOtpCommand.
    /// Verifies OTP code against stored record and updates verification status.
    /// </summary>
    public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, OtpVerificationResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private const int MaxAttempts = 3;

        public VerifyOtpCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<OtpVerificationResponseDto> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
        {
            // Get OTP records for user and channel
            var otpRecords = await _unitOfWork.OtpVerifications.GetByUserAndChannelAsync(
                request.OtpDetails.UserId, 
                request.OtpDetails.Channel, 
                cancellationToken);

            var latestOtp = otpRecords.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (latestOtp == null)
                throw new Domain.Exceptions.NotFoundException("OtpVerification", request.OtpDetails.UserId.ToString());

            // Check if OTP is expired
            if (latestOtp.IsExpired())
                throw new Domain.Exceptions.BusinessRuleException("OTP has expired. Please request a new one.");

            // Check if max attempts exceeded
            if (latestOtp.IsMaxAttemptsExceeded())
                throw new Domain.Exceptions.BusinessRuleException("Maximum OTP verification attempts exceeded. Please request a new OTP.");

            // Increment attempts
            latestOtp.Attempts++;

            // Verify OTP code
            if (latestOtp.OtpCode != request.OtpDetails.OtpCode)
            {
                await _unitOfWork.OtpVerifications.UpdateAsync(latestOtp, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                throw new Domain.Exceptions.BusinessRuleException("Invalid OTP code.");
            }

            // Mark as verified
            latestOtp.VerificationStatus = (int)Domain.Enums.VerificationStatus.Verified;
            await _unitOfWork.OtpVerifications.UpdateAsync(latestOtp, cancellationToken);

            // Update registration step
            var user = await _unitOfWork.Users.GetByIdAsync(request.OtpDetails.UserId, cancellationToken);
            if (user != null)
            {
                var emailStep = user.StepsCompleted?.FirstOrDefault(s => s.StepNumber == 2);
                if (emailStep != null)
                {
                    emailStep.Status = (int)Domain.Enums.StepStatus.Completed;
                    emailStep.CompletedAt = DateTime.UtcNow;
                    await _unitOfWork.RegistrationSteps.UpdateAsync(emailStep, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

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
