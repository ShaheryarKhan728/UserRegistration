namespace UserRegistration.Application.Dtos
{
    /// <summary>
    /// DTO for initiating registration request.
    /// </summary>
    public class InitiateRegistrationRequest
    {
        /// <summary>
        /// User details for registration.
        /// </summary>
        public required UserRequestDto UserDetails { get; set; }

        /// <summary>
        /// Registration type: NewRegistration (1) or Migration (2).
        /// </summary>
        public int RegistrationType { get; set; }
    }
}
