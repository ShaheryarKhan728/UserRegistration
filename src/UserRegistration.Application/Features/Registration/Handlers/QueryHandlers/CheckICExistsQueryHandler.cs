using MediatR;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.QueryHandlers
{
    /// <summary>
    /// Handler for CheckICExistsQuery.
    /// Checks if IC number is already registered.
    /// </summary>
    public class CheckICExistsQueryHandler : IRequestHandler<CheckICExistsQuery, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CheckICExistsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<bool> Handle(CheckICExistsQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Users.ExistsByICNumberAsync(request.ICNumber, cancellationToken);
        }
    }
}
