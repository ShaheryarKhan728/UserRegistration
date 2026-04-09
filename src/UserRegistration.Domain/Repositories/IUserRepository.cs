using UserRegistration.Domain.Entities;

namespace UserRegistration.Domain.Repositories
{
    /// <summary>
    /// Repository interface for User entity with specialized queries.
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Retrieves a user by IC number.
        /// </summary>
        /// <param name="icNumber">The Malaysian IC number.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The user if found, null otherwise.</returns>
        Task<User?> GetByICNumberAsync(string icNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a user by email address.
        /// </summary>
        /// <param name="email">The email address.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The user if found, null otherwise.</returns>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a user with the given IC number exists.
        /// </summary>
        /// <param name="icNumber">The Malaysian IC number.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True if user exists, false otherwise.</returns>
        Task<bool> ExistsByICNumberAsync(string icNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a user with the given email exists.
        /// </summary>
        /// <param name="email">The email address.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True if user exists, false otherwise.</returns>
        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}
