using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Entity Framework configuration for RegistrationStep entity.
    /// </summary>
    public class RegistrationStepConfiguration : IEntityTypeConfiguration<RegistrationStep>
    {
        /// <summary>
        /// Configures the RegistrationStep entity using Fluent API.
        /// </summary>
        public void Configure(EntityTypeBuilder<RegistrationStep> builder)
        {
            // Table configuration
            builder.ToTable("RegistrationSteps");

            // Primary key
            builder.HasKey(x => x.Id);

            // Properties configuration
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("StepId");

            builder.Property(x => x.UserId)
                .IsRequired()
                .HasColumnName("UserId");

            builder.Property(x => x.StepNumber)
                .IsRequired()
                .HasColumnName("StepNumber");

            builder.Property(x => x.StepName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("StepName");

            builder.Property(x => x.Status)
                .IsRequired()
                .HasColumnName("Status");

            builder.Property(x => x.CompletedAt)
                .HasColumnName("CompletedAt");

            builder.Property(x => x.CreatedAt)
                .HasColumnName("CreatedAt");

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("UpdatedAt");

            // Indexes
            builder.HasIndex(x => x.UserId)
                .HasDatabaseName("IX_RegistrationSteps_UserId");

            builder.HasIndex(x => new { x.UserId, x.StepNumber })
                .IsUnique()
                .HasDatabaseName("IX_RegistrationSteps_UserId_StepNumber");

            // Foreign key
            builder.HasOne(x => x.User)
                .WithMany(x => x.StepsCompleted)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
