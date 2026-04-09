namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for user registration request containing personal details.
    /// Maps to User entity during registration process.
    /// </summary>
    public class UserRequestDto
    {
        /// <summary>
        /// Customer's full name.
        /// </summary>
        public required string CustomerName { get; set; }

        /// <summary>
        /// Malaysian IC number (unique identifier).
        /// </summary>
        public required string ICNumber { get; set; }

        /// <summary>
        /// Customer's mobile number.
        /// </summary>
        public required string MobileNumber { get; set; }

        /// <summary>
        /// Customer's email address (unique).
        /// </summary>
        public required string EmailAddress { get; set; }

        /// <summary>
        /// Customer's PIN (will be hashed before storage).
        /// </summary>
        public required string PIN { get; set; }

        /// <summary>
        /// Indicates if customer agrees to privacy policy.
        /// </summary>
        public bool PrivacyPolicyAgreed { get; set; }

        /// <summary>
        /// Registration type: NewRegistration (1) or Migration (2).
        /// </summary>
        public int RegistrationType { get; set; }
    }
}
