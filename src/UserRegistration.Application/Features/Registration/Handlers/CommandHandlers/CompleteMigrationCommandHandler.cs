using AutoMapper;
using MediatR;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for CompleteMigrationCommand.
    /// Finalizes migration by activating user account and marking steps complete.
    /// </summary>
    public class CompleteMigrationCommandHandler : IRequestHandler<CompleteMigrationCommand, UserResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CompleteMigrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<UserResponseDto> Handle(CompleteMigrationCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
            if (user == null)
                throw new Domain.Exceptions.NotFoundException("User", request.UserId.ToString());

            // Verify all migration steps are completed
            var migrationSteps = user.StepsCompleted?
                .Where(s => s.StepNumber >= 1 && s.StepNumber <= 4)
                .ToList() ?? new List<Domain.Entities.RegistrationStep>();

            var incompleteSteps = migrationSteps.Where(s => s.Status != (int)Domain.Enums.StepStatus.Completed).ToList();
            if (incompleteSteps.Any())
                throw new Domain.Exceptions.BusinessRuleException("All migration steps must be completed before finalizing migration.");

            // Activate user
            user.IsActive = true;

            await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UserResponseDto>(user);
        }
    }
}
