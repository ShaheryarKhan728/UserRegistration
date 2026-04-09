using UserRegistration.Domain.Common;

namespace UserRegistration.Domain.Entities
{
    /// <summary>
    /// Represents an OTP (One-Time Password) verification record.
    /// </summary>
    public class OtpVerification : BaseEntity
    {
        /// <summary>
        /// Reference to the user requesting OTP verification.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// The 4-digit OTP code sent to the user.
        /// </summary>
        public string OtpCode { get; set; } = string.Empty;

        /// <summary>
        /// Channel through which OTP was sent (Mobile or Email).
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// Current verification status (Pending, Verified, or Failed).
        /// </summary>
        public int VerificationStatus { get; set; }

        /// <summary>
        /// Number of failed verification attempts made.
        /// </summary>
        public int Attempts { get; set; } = 0;

        /// <summary>
        /// Expiration time for the OTP code.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Navigation property to the associated User.
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// Determines if the OTP has expired based on current time.
        /// </summary>
        /// <returns>True if OTP has expired, false otherwise.</returns>
        public bool IsExpired() => DateTime.UtcNow > ExpiresAt;

        /// <summary>
        /// Determines if the maximum number of attempts has been exceeded.
        /// </summary>
        /// <returns>True if attempts exceed 3, false otherwise.</returns>
        public bool IsMaxAttemptsExceeded() => Attempts >= 3;
    }
}
