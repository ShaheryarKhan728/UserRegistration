namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for user response containing retrieved user information.
    /// Maps from User entity during retrieval operations.
    /// </summary>
    public class UserResponseDto
    {
        /// <summary>
        /// Unique user identifier.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Customer's full name.
        /// </summary>
        public required string CustomerName { get; set; }

        /// <summary>
        /// Malaysian IC number.
        /// </summary>
        public required string ICNumber { get; set; }

        /// <summary>
        /// Customer's mobile number.
        /// </summary>
        public required string MobileNumber { get; set; }

        /// <summary>
        /// Customer's email address.
        /// </summary>
        public required string EmailAddress { get; set; }

        /// <summary>
        /// Indicates if biometric is enabled for this user.
        /// </summary>
        public bool BiometricEnabled { get; set; }

        /// <summary>
        /// Indicates if privacy policy has been accepted.
        /// </summary>
        public bool PrivacyPolicyAgreed { get; set; }

        /// <summary>
        /// Registration type: NewRegistration (1) or Migration (2).
        /// </summary>
        public int RegistrationType { get; set; }

        /// <summary>
        /// Indicates if the user account is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Account creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Account last update timestamp.
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
