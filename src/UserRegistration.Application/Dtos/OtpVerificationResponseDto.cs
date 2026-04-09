namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for OTP verification response containing verification status.
    /// </summary>
    public class OtpVerificationResponseDto
    {
        /// <summary>
        /// OTP verification record ID.
        /// </summary>
        public Guid OtpVerificationId { get; set; }

        /// <summary>
        /// User ID for this OTP.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Verification status: Pending (1), Verified (2), Failed (3).
        /// </summary>
        public int VerificationStatus { get; set; }

        /// <summary>
        /// Number of verification attempts made.
        /// </summary>
        public int Attempts { get; set; }

        /// <summary>
        /// OTP expiration timestamp.
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Indicates if OTP has expired.
        /// </summary>
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;

        /// <summary>
        /// Creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
