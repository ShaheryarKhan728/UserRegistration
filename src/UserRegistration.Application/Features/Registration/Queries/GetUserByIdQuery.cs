using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Queries
{
    /// <summary>
    /// Query to get user by user ID.
    /// </summary>
    public class GetUserByIdQuery : IRequest<UserResponseDto?>
    {
        /// <summary>
        /// User ID to retrieve.
        /// </summary>
        public required Guid UserId { get; set; }
    }
}
