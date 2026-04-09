using MediatR;

namespace UserRegistration.Application.Features.Registration.Queries
{
    /// <summary>
    /// Query to check if email address already exists in database.
    /// </summary>
    public class CheckEmailExistsQuery : IRequest<bool>
    {
        /// <summary>
        /// Email address to check.
        /// </summary>
        public required string Email { get; set; }
    }
}
