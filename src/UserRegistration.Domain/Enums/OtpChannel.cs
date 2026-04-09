namespace UserRegistration.Domain.Enums
{
    /// <summary>
    /// Specifies the channel through which OTP is sent.
    /// </summary>
    public enum OtpChannel
    {
        /// <summary>
        /// OTP sent via SMS to mobile phone.
        /// </summary>
        Mobile = 1,

        /// <summary>
        /// OTP sent via email.
        /// </summary>
        Email = 2
    }
}
