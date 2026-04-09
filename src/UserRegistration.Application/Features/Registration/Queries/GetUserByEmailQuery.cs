using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Queries
{
    /// <summary>
    /// Query to get user by email address.
    /// </summary>
    public class GetUserByEmailQuery : IRequest<UserResponseDto?>
    {
        /// <summary>
        /// Email address to search for.
        /// </summary>
        public required string Email { get; set; }
    }
}
