using Microsoft.EntityFrameworkCore;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Data
{
    /// <summary>
    /// Application DbContext for Entity Framework Core.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of AppDbContext.
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet for User entities.
        /// </summary>
        public DbSet<User> Users { get; set; } = null!;

        /// <summary>
        /// DbSet for OtpVerification entities.
        /// </summary>
        public DbSet<OtpVerification> OtpVerifications { get; set; } = null!;

        /// <summary>
        /// DbSet for RegistrationStep entities.
        /// </summary>
        public DbSet<RegistrationStep> RegistrationSteps { get; set; } = null!;

        /// <summary>
        /// Configures the database model using Fluent API.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply all entity configurations
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
