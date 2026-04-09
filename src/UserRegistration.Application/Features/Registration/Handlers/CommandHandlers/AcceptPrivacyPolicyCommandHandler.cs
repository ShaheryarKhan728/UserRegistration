using MediatR;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for AcceptPrivacyPolicyCommand.
    /// Marks privacy policy as accepted for user.
    /// </summary>
    public class AcceptPrivacyPolicyCommandHandler : IRequestHandler<AcceptPrivacyPolicyCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AcceptPrivacyPolicyCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<bool> Handle(AcceptPrivacyPolicyCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
                throw new Domain.Exceptions.NotFoundException("User", request.UserId.ToString());

            user.PrivacyPolicyAgreed = true;
            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);

            // Update registration step
            var privacyStep = user.StepsCompleted?.FirstOrDefault(s => s.StepNumber == 4);
            if (privacyStep != null)
            {
                privacyStep.Status = (int)Domain.Enums.StepStatus.Completed;
                privacyStep.CompletedAt = DateTime.UtcNow;
                await _unitOfWork.RegistrationSteps.UpdateAsync(privacyStep, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
