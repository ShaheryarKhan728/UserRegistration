using AutoMapper;
using MediatR;
using UserRegistration.Application.Dtos;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Domain.Repositories;

namespace UserRegistration.Application.Features.Registration.Handlers.QueryHandlers
{
    /// <summary>
    /// Handler for GetUserByICNumberQuery.
    /// Retrieves user by IC number.
    /// </summary>
    public class GetUserByICNumberQueryHandler : IRequestHandler<GetUserByICNumberQuery, UserResponseDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetUserByICNumberQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<UserResponseDto?> Handle(GetUserByICNumberQuery request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByICNumberAsync(request.ICNumber, cancellationToken);
            return user == null ? null : _mapper.Map<UserResponseDto>(user);
        }
    }
}
