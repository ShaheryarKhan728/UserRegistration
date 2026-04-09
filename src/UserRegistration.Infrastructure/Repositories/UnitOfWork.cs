using UserRegistration.Domain.Repositories;
using UserRegistration.Infrastructure.Data;

namespace UserRegistration.Infrastructure.Repositories
{
    /// <summary>
    /// Unit of Work implementation coordinating all repository operations.
    /// Provides a single access point for all repositories and transaction management.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IUserRepository? _userRepository;
        private IOtpVerificationRepository? _otpVerificationRepository;
        private IRegistrationStepRepository? _registrationStepRepository;

        /// <summary>
        /// Initializes a new instance of UnitOfWork.
        /// </summary>
        public UnitOfWork(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets the User repository using lazy initialization.
        /// </summary>
        public IUserRepository Users
        {
            get
            {
                _userRepository ??= new UserRepository(_context);
                return _userRepository;
            }
        }

        /// <summary>
        /// Gets the OTP Verification repository using lazy initialization.
        /// </summary>
        public IOtpVerificationRepository OtpVerifications
        {
            get
            {
                _otpVerificationRepository ??= new OtpVerificationRepository(_context);
                return _otpVerificationRepository;
            }
        }

        /// <summary>
        /// Gets the Registration Step repository using lazy initialization.
        /// </summary>
        public IRegistrationStepRepository RegistrationSteps
        {
            get
            {
                _registrationStepRepository ??= new RegistrationStepRepository(_context);
                return _registrationStepRepository;
            }
        }

        /// <summary>
        /// Saves all pending changes to the database.
        /// </summary>
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Begins a new database transaction.
        /// </summary>
        public async Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Disposes the Unit of Work and releases all resources.
        /// </summary>
        public void Dispose()
        {
            _context.Dispose();
        }

        /// <summary>
        /// Asynchronously disposes the Unit of Work and releases all resources.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}
