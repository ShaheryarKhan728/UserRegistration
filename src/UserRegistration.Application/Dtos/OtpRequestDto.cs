namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for OTP send/request operations.
    /// Used when initiating OTP verification through email or SMS.
    /// </summary>
    public class OtpRequestDto
    {
        /// <summary>
        /// User ID for whom OTP is being requested.
        /// </summary>
        public required Guid UserId { get; set; }

        /// <summary>
        /// OTP delivery channel: Mobile (1) or Email (2).
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// Purpose of OTP (e.g., "registration", "verification", "password_reset").
        /// </summary>
        public string? Purpose { get; set; }
    }
}
