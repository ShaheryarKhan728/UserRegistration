using UserRegistration.Domain.Entities;

namespace UserRegistration.Domain.Repositories
{
    /// <summary>
    /// Repository interface for OtpVerification entity with specialized queries.
    /// </summary>
    public interface IOtpVerificationRepository : IRepository<OtpVerification>
    {
        /// <summary>
        /// Retrieves OTP verifications for a user on a specific channel.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="channel">The OTP channel (Mobile or Email).</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Collection of OTP verifications for the user.</returns>
        Task<IEnumerable<OtpVerification>> GetByUserAndChannelAsync(Guid userId, int channel, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the most recent OTP verification for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The most recent OTP verification if found, null otherwise.</returns>
        Task<OtpVerification?> GetLatestByUserAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves pending OTP verifications for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Collection of pending OTP verifications.</returns>
        Task<IEnumerable<OtpVerification>> GetPendingByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
