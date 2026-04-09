using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Entity Framework configuration for OtpVerification entity.
    /// </summary>
    public class OtpVerificationConfiguration : IEntityTypeConfiguration<OtpVerification>
    {
        /// <summary>
        /// Configures the OtpVerification entity using Fluent API.
        /// </summary>
        public void Configure(EntityTypeBuilder<OtpVerification> builder)
        {
            // Table configuration
            builder.ToTable("OtpVerifications");

            // Primary key
            builder.HasKey(x => x.Id);

            // Properties configuration
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("OtpVerificationId");

            builder.Property(x => x.UserId)
                .IsRequired()
                .HasColumnName("UserId");

            builder.Property(x => x.OtpCode)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("OtpCode");

            builder.Property(x => x.Channel)
                .IsRequired()
                .HasColumnName("Channel");

            builder.Property(x => x.VerificationStatus)
                .IsRequired()
                .HasColumnName("VerificationStatus");

            builder.Property(x => x.Attempts)
                .HasDefaultValue(0)
                .HasColumnName("Attempts");

            builder.Property(x => x.ExpiresAt)
                .IsRequired()
                .HasColumnName("ExpiresAt");

            builder.Property(x => x.CreatedAt)
                .HasColumnName("CreatedAt");

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("UpdatedAt");

            // Indexes
            builder.HasIndex(x => x.UserId)
                .HasDatabaseName("IX_OtpVerifications_UserId");

            builder.HasIndex(x => new { x.UserId, x.Channel })
                .HasDatabaseName("IX_OtpVerifications_UserId_Channel");

            builder.HasIndex(x => x.ExpiresAt)
                .HasDatabaseName("IX_OtpVerifications_ExpiresAt");

            // Foreign key
            builder.HasOne(x => x.User)
                .WithMany(x => x.OtpVerifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
