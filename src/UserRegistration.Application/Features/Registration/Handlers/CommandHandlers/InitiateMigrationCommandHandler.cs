using AutoMapper;
using MediatR;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for InitiateMigrationCommand.
    /// Creates user record for migration flow with appropriate steps.
    /// </summary>
    public class InitiateMigrationCommandHandler : IRequestHandler<InitiateMigrationCommand, UserResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InitiateMigrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<UserResponseDto> Handle(InitiateMigrationCommand request, CancellationToken cancellationToken)
        {
            // Check if IC number already exists
            var existingIC = await _unitOfWork.Users.ExistsByICNumberAsync(request.CustomerDetails.ICNumber, cancellationToken);
            if (existingIC)
                throw new Domain.Exceptions.BusinessRuleException("A user with this IC number already exists.");

            // Create new user entity
            var user = _mapper.Map<User>(request.CustomerDetails);
            user.RegistrationType = (int)Domain.Enums.RegistrationType.Migration;
            user.IsActive = false; // Not active until migration completes

            // Create migration-specific steps (2 steps: verification and biometric)
            var steps = new List<RegistrationStep>
            {
                new RegistrationStep { StepNumber = 1, StepName = "Email Verification", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 2, StepName = "Create PIN", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 3, StepName = "Accept Privacy Policy", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 4, StepName = "Biometric Setup", Status = (int)Domain.Enums.StepStatus.Pending }
            };

            user.StepsCompleted = steps;

            // Add user to repository
            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UserResponseDto>(user);
        }
    }
}
