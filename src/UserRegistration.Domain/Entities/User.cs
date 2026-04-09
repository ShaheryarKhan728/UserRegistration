using UserRegistration.Domain.Common;

namespace UserRegistration.Domain.Entities
{
    /// <summary>
    /// Represents a user in the Koperasi Tentera system.
    /// </summary>
    public class User : BaseEntity
    {
        /// <summary>
        /// Customer's full name.
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Malaysian Identity Card (IC) number - unique identifier.
        /// </summary>
        public string ICNumber { get; set; } = string.Empty;

        /// <summary>
        /// Customer's mobile phone number with country code.
        /// </summary>
        public string MobileNumber { get; set; } = string.Empty;

        /// <summary>
        /// Customer's email address.
        /// </summary>
        public string EmailAddress { get; set; } = string.Empty;

        /// <summary>
        /// Hashed PIN (personal identification number) for account authentication.
        /// </summary>
        public string PIN { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether biometric login is enabled for this user.
        /// </summary>
        public bool BiometricEnabled { get; set; } = false;

        /// <summary>
        /// Indicates whether the user has accepted the privacy policy and terms.
        /// </summary>
        public bool PrivacyPolicyAgreed { get; set; } = false;

        /// <summary>
        /// Type of registration (new or migration).
        /// </summary>
        public int RegistrationType { get; set; }

        /// <summary>
        /// Indicates whether the user account is active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Navigation property for OTP verifications associated with this user.
        /// </summary>
        public ICollection<OtpVerification> OtpVerifications { get; set; } = new List<OtpVerification>();

        /// <summary>
        /// Navigation property for registration steps.
        /// </summary>
        public ICollection<RegistrationStep> StepsCompleted { get; set; } = new List<RegistrationStep>();
    }
}
