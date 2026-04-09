namespace UserRegistration.Domain.Repositories
{
    /// <summary>
    /// Unit of Work pattern interface for coordinating repository operations.
    /// </summary>
    public interface IUnitOfWork : IAsyncDisposable
    {
        /// <summary>
        /// Repository for User entities.
        /// </summary>
        IUserRepository Users { get; }

        /// <summary>
        /// Repository for OtpVerification entities.
        /// </summary>
        IOtpVerificationRepository OtpVerifications { get; }

        /// <summary>
        /// Repository for RegistrationStep entities.
        /// </summary>
        IRegistrationStepRepository RegistrationSteps { get; }

        /// <summary>
        /// Saves all changes made in repositories to the database.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Begins a new transaction.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A transaction object.</returns>
        Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
