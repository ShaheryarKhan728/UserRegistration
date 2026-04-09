namespace UserRegistration.Domain.Enums
{
    /// <summary>
    /// Specifies the type of user registration.
    /// </summary>
    public enum RegistrationType
    {
        /// <summary>
        /// New customer account registration.
        /// </summary>
        NewRegistration = 1,

        /// <summary>
        /// Existing customer account migration.
        /// </summary>
        Migration = 2
    }
}
