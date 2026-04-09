using MediatR;
using UserRegistration.Application.Dtos;

namespace UserRegistration.Application.Features.Registration.Queries
{
    /// <summary>
    /// Query to get user by IC number.
    /// </summary>
    public class GetUserByICNumberQuery : IRequest<UserResponseDto?>
    {
        /// <summary>
        /// IC number to search for.
        /// </summary>
        public required string ICNumber { get; set; }
    }
}
