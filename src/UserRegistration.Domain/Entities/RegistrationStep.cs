using UserRegistration.Domain.Common;

namespace UserRegistration.Domain.Entities
{
    /// <summary>
    /// Represents a user's progress through the registration steps.
    /// </summary>
    public class RegistrationStep : BaseEntity
    {
        /// <summary>
        /// Reference to the user completing the steps.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Step number (1-5).
        /// </summary>
        public int StepNumber { get; set; }

        /// <summary>
        /// Name of the step (e.g., "Account Details", "Email Verification").
        /// </summary>
        public string StepName { get; set; } = string.Empty;

        /// <summary>
        /// Current status of the step (Pending, Completed, or Skipped).
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Date and time when the step was completed, if applicable.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Navigation property to the associated User.
        /// </summary>
        public User? User { get; set; }
    }
}
