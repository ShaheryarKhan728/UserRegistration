using MediatR;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for EnableBiometricCommand.
    /// Enables biometric authentication for user account.
    /// </summary>
    public class EnableBiometricCommandHandler : IRequestHandler<EnableBiometricCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EnableBiometricCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<bool> Handle(EnableBiometricCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
                throw new Domain.Exceptions.NotFoundException("User", request.UserId.ToString());

            user.BiometricEnabled = true;
            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);

            // Update registration step
            var biometricStep = user.StepsCompleted?.FirstOrDefault(s => s.StepNumber == 5);
            if (biometricStep != null)
            {
                biometricStep.Status = (int)Domain.Enums.StepStatus.Completed;
                biometricStep.CompletedAt = DateTime.UtcNow;
                await _unitOfWork.RegistrationSteps.UpdateAsync(biometricStep, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
