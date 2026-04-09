using UserRegistration.Domain.Entities;

namespace UserRegistration.Domain.Repositories
{
    /// <summary>
    /// Repository interface for RegistrationStep entity with specialized queries.
    /// </summary>
    public interface IRegistrationStepRepository : IRepository<RegistrationStep>
    {
        /// <summary>
        /// Retrieves all registration steps for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Collection of registration steps for the user.</returns>
        Task<IEnumerable<RegistrationStep>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a specific registration step for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="stepNumber">The step number (1-5).</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The registration step if found, null otherwise.</returns>
        Task<RegistrationStep?> GetByUserAndStepAsync(Guid userId, int stepNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all completed steps for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Collection of completed registration steps.</returns>
        Task<IEnumerable<RegistrationStep>> GetCompletedByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
