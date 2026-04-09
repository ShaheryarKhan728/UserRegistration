namespace UserRegistration.Domain.Enums
{
    /// <summary>
    /// Specifies the status of a registration step.
    /// </summary>
    public enum StepStatus
    {
        /// <summary>
        /// Step has not been completed yet.
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Step has been completed successfully.
        /// </summary>
        Completed = 2,

        /// <summary>
        /// Step was skipped (e.g., biometric setup).
        /// </summary>
        Skipped = 3
    }
}
