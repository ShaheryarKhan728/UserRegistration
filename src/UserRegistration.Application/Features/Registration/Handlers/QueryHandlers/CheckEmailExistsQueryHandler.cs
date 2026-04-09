using MediatR;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.QueryHandlers
{
    /// <summary>
    /// Handler for CheckEmailExistsQuery.
    /// Checks if email address is already registered.
    /// </summary>
    public class CheckEmailExistsQueryHandler : IRequestHandler<CheckEmailExistsQuery, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CheckEmailExistsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<bool> Handle(CheckEmailExistsQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Users.ExistsByEmailAsync(request.Email, cancellationToken);
        }
    }
}
