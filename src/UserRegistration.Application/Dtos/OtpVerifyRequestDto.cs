namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for OTP verification request containing the OTP code to verify.
    /// </summary>
    public class OtpVerifyRequestDto
    {
        /// <summary>
        /// User ID for OTP verification.
        /// </summary>
        public required Guid UserId { get; set; }

        /// <summary>
        /// The OTP code entered by user.
        /// </summary>
        public required string OtpCode { get; set; }

        /// <summary>
        /// OTP delivery channel: Mobile (1) or Email (2).
        /// </summary>
        public int Channel { get; set; }
    }
}
