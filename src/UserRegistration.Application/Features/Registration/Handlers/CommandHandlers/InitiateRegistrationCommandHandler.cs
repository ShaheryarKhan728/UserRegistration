using AutoMapper;
using MediatR;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.CommandHandlers
{
    /// <summary>
    /// Handler for InitiateRegistrationCommand.
    /// Creates a new user record and initializes registration steps.
    /// </summary>
    public class InitiateRegistrationCommandHandler : IRequestHandler<InitiateRegistrationCommand, UserResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InitiateRegistrationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<UserResponseDto> Handle(InitiateRegistrationCommand request, CancellationToken cancellationToken)
        {
            // Check if IC number already exists
            var existingIC = await _unitOfWork.Users.ExistsByICNumberAsync(request.UserDetails.ICNumber, cancellationToken);
            if (existingIC)
                throw new Domain.Exceptions.BusinessRuleException("A user with this IC number already exists.");

            // Check if email already exists
            var existingEmail = await _unitOfWork.Users.ExistsByEmailAsync(request.UserDetails.EmailAddress, cancellationToken);
            if (existingEmail)
                throw new Domain.Exceptions.BusinessRuleException("A user with this email address already exists.");

            // Create new user entity
            var user = _mapper.Map<User>(request.UserDetails);
            user.RegistrationType = request.RegistrationType;
            user.IsActive = false; // Not active until registration completes

            // Create registration steps (1-5)
            var steps = new List<RegistrationStep>
            {
                new RegistrationStep { StepNumber = 1, StepName = "User Details", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 2, StepName = "Email Verification", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 3, StepName = "Create PIN", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 4, StepName = "Accept Privacy Policy", Status = (int)Domain.Enums.StepStatus.Pending },
                new RegistrationStep { StepNumber = 5, StepName = "Biometric Setup", Status = (int)Domain.Enums.StepStatus.Pending }
            };

            user.StepsCompleted = steps;

            // Add user to repository
            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UserResponseDto>(user);
        }
    }
}
