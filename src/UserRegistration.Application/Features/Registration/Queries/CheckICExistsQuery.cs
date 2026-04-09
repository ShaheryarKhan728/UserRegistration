using MediatR;

namespace UserRegistration.Application.Features.Registration.Queries
{
    /// <summary>
    /// Query to check if IC number already exists in database.
    /// </summary>
    public class CheckICExistsQuery : IRequest<bool>
    {
        /// <summary>
        /// IC number to check.
        /// </summary>
        public required string ICNumber { get; set; }
    }
}
