namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for PIN creation request during registration.
    /// </summary>
    public class PinRequestDto
    {
        /// <summary>
        /// User ID for PIN creation.
        /// </summary>
        public required Guid UserId { get; set; }

        /// <summary>
        /// The PIN to be created (6 digits, will be hashed).
        /// </summary>
        public required string PIN { get; set; }

        /// <summary>
        /// Confirmation PIN to verify user entry.
        /// </summary>
        public required string PINConfirmation { get; set; }
    }
}
