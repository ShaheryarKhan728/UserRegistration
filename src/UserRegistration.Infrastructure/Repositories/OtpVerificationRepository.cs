using Microsoft.EntityFrameworkCore;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Repositories;
using UserRegistration.Infrastructure.Data;

namespace UserRegistration.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for OtpVerification entity with specialized queries.
    /// </summary>
    public class OtpVerificationRepository : Repository<OtpVerification>, IOtpVerificationRepository
    {
        /// <summary>
        /// Initializes a new instance of OtpVerificationRepository.
        /// </summary>
        public OtpVerificationRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves OTP verifications for a user on a specific channel.
        /// </summary>
        public async Task<IEnumerable<OtpVerification>> GetByUserAndChannelAsync(Guid userId, int channel, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.UserId == userId && x.Channel == channel)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Retrieves the most recent OTP verification for a user.
        /// </summary>
        public async Task<OtpVerification?> GetLatestByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// Retrieves pending OTP verifications for a user.
        /// </summary>
        public async Task<IEnumerable<OtpVerification>> GetPendingByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.UserId == userId && x.VerificationStatus == (int)Domain.Enums.VerificationStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
