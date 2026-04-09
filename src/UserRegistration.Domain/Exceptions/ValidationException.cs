namespace UserRegistration.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown when validation fails.
    /// </summary>
    public class ValidationException : Exception
    {
        /// <summary>
        /// Collection of validation errors.
        /// </summary>
        public Dictionary<string, string[]> ValidationErrors { get; }

        /// <summary>
        /// Initializes a new instance of the ValidationException class.
        /// </summary>
        /// <param name="message">The error message.</param>
        public ValidationException(string message) : base(message)
        {
            ValidationErrors = new Dictionary<string, string[]>();
        }

        /// <summary>
        /// Initializes a new instance of the ValidationException class with validation errors.
        /// </summary>
        /// <param name="validationErrors">Dictionary of field names and their validation errors.</param>
        public ValidationException(Dictionary<string, string[]> validationErrors)
            : base("Validation failed. See ValidationErrors for details.")
        {
            ValidationErrors = validationErrors;
        }
    }
}
