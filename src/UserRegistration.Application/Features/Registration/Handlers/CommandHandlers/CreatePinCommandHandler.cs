using MediatR;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for CreatePinCommand.
    /// Creates and stores hashed PIN for user account.
    /// </summary>
    public class CreatePinCommandHandler : IRequestHandler<CreatePinCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreatePinCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<bool> Handle(CreatePinCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
                throw new Domain.Exceptions.NotFoundException("User", request.UserId.ToString());

            // Hash the PIN (in production, use BCrypt or similar)
            // For now, use simple approach - in real app, inject IPasswordHasher
            user.PIN = HashPin(request.PIN);

            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);

            // Update registration step
            var pinStep = user.StepsCompleted?.FirstOrDefault(s => s.StepNumber == 3);
            if (pinStep != null)
            {
                pinStep.Status = (int)Domain.Enums.StepStatus.Completed;
                pinStep.CompletedAt = DateTime.UtcNow;
                await _unitOfWork.RegistrationSteps.UpdateAsync(pinStep, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        /// <summary>
        /// Simple PIN hashing (use cryptographic library in production).
        /// </summary>
        private static string HashPin(string pin)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hash = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(pin));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
