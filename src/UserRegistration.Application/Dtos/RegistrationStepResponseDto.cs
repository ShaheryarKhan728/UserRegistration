namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for registration step response containing progress information.
    /// </summary>
    public class RegistrationStepResponseDto
    {
        /// <summary>
        /// Unique step identifier.
        /// </summary>
        public Guid StepId { get; set; }

        /// <summary>
        /// User ID associated with this step.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Step number in the registration flow (1-5).
        /// </summary>
        public int StepNumber { get; set; }

        /// <summary>
        /// Descriptive name of the step.
        /// </summary>
        public required string StepName { get; set; }

        /// <summary>
        /// Step status: Pending (1), Completed (2), Skipped (3).
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// When the step was completed (null if not completed).
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Step creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
