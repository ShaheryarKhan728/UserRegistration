using Microsoft.EntityFrameworkCore;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Repositories;
using UserRegistration.Infrastructure.Data;

namespace UserRegistration.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for RegistrationStep entity with specialized queries.
    /// </summary>
    public class RegistrationStepRepository : Repository<RegistrationStep>, IRegistrationStepRepository
    {
        /// <summary>
        /// Initializes a new instance of RegistrationStepRepository.
        /// </summary>
        public RegistrationStepRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves all registration steps for a user.
        /// </summary>
        public async Task<IEnumerable<RegistrationStep>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.StepNumber)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Retrieves a specific registration step for a user.
        /// </summary>
        public async Task<RegistrationStep?> GetByUserAndStepAsync(Guid userId, int stepNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(x => x.UserId == userId && x.StepNumber == stepNumber, cancellationToken);
        }

        /// <summary>
        /// Retrieves completed registration steps for a user.
        /// </summary>
        public async Task<IEnumerable<RegistrationStep>> GetCompletedByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(x => x.UserId == userId && x.Status == (int)Domain.Enums.StepStatus.Completed)
                .OrderBy(x => x.StepNumber)
                .ToListAsync(cancellationToken);
        }
    }
}
