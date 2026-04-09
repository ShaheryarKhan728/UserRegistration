namespace UserRegistration.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown when a business rule violation occurs.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the BusinessRuleException class.
        /// </summary>
        /// <param name="message">The error message describing the business rule violation.</param>
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
