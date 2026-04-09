namespace UserRegistration.Domain.Enums
{
    /// <summary>
    /// Specifies the status of OTP verification.
    /// </summary>
    public enum VerificationStatus
    {
        /// <summary>
        /// OTP verification is pending.
        /// </summary>
        Pending = 1,

        /// <summary>
        /// OTP has been successfully verified.
        /// </summary>
        Verified = 2,

        /// <summary>
        /// OTP verification has failed (too many attempts or expired).
        /// </summary>
        Failed = 3
    }
}
