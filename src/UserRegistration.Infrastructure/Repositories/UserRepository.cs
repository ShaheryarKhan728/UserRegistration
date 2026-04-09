using Microsoft.EntityFrameworkCore;
using UserRegistration.Domain.Entities;
using UserRegistration.Domain.Repositories;
using UserRegistration.Infrastructure.Data;

namespace UserRegistration.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for User entity with specialized queries.
    /// </summary>
    public class UserRepository : Repository<User>, IUserRepository
    {
        /// <summary>
        /// Initializes a new instance of UserRepository.
        /// </summary>
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves a user by IC number.
        /// </summary>
        public async Task<User?> GetByICNumberAsync(string icNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.ICNumber == icNumber, cancellationToken);
        }

        /// <summary>
        /// Retrieves a user by email address.
        /// </summary>
        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.EmailAddress == email, cancellationToken);
        }

        /// <summary>
        /// Checks if a user with the given IC number exists.
        /// </summary>
        public async Task<bool> ExistsByICNumberAsync(string icNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(x => x.ICNumber == icNumber, cancellationToken);
        }

        /// <summary>
        /// Checks if a user with the given email exists.
        /// </summary>
        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(x => x.EmailAddress == email, cancellationToken);
        }
    }
}
