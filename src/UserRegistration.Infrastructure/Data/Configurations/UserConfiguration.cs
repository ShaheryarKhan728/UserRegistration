using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Entity Framework configuration for User entity.
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        /// <summary>
        /// Configures the User entity using Fluent API.
        /// </summary>
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Table configuration
            builder.ToTable("Users");

            // Primary key
            builder.HasKey(x => x.Id);

            // Properties configuration
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("UserId");

            builder.Property(x => x.CustomerName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("CustomerName");

            builder.Property(x => x.ICNumber)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("ICNumber");

            builder.Property(x => x.MobileNumber)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("MobileNumber");

            builder.Property(x => x.EmailAddress)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("EmailAddress");

            builder.Property(x => x.PIN)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("PIN");

            builder.Property(x => x.BiometricEnabled)
                .HasDefaultValue(false)
                .HasColumnName("BiometricEnabled");

            builder.Property(x => x.PrivacyPolicyAgreed)
                .HasDefaultValue(false)
                .HasColumnName("PrivacyPolicyAgreed");

            builder.Property(x => x.RegistrationType)
                .IsRequired()
                .HasColumnName("RegistrationType");

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("IsActive");

            builder.Property(x => x.CreatedAt)
                .HasColumnName("CreatedAt");

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("UpdatedAt");

            // Indexes
            builder.HasIndex(x => x.ICNumber)
                .IsUnique()
                .HasDatabaseName("IX_Users_ICNumber");

            builder.HasIndex(x => x.EmailAddress)
                .IsUnique()
                .HasDatabaseName("IX_Users_EmailAddress");

            builder.HasIndex(x => x.MobileNumber)
                .HasDatabaseName("IX_Users_MobileNumber");

            // Navigation properties
            builder.HasMany(x => x.OtpVerifications)
                .WithOne(x => x.User)
                .HasForeignKey(x =>x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.StepsCompleted)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
