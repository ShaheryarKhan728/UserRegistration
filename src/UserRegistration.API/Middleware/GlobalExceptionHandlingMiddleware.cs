using System.Net;
using System.Text.Json;
using UserRegistration.Domain.Exceptions;

namespace UserRegistration.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware that catches all unhandled exceptions and returns appropriate HTTP responses.
    /// </summary>
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the GlobalExceptionHandlingMiddleware class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="logger">The logger instance.</param>
        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Invokes the middleware to handle exceptions.
        /// </summary>
        /// <param name="context">The HTTP context.</param>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Handles the exception and writes the appropriate response.
        /// </summary>
        /// <param name="context">The HTTP context.</param>
        /// <param name="exception">The exception that was thrown.</param>
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            object response;
            int statusCode;

            switch (exception)
            {
                case NotFoundException notFoundEx:
                    statusCode = StatusCodes.Status404NotFound;
                    context.Response.StatusCode = statusCode;
                    response = new
                    {
                        message = notFoundEx.Message,
                        type = nameof(NotFoundException),
                        statusCode = statusCode
                    };
                    break;

                case ValidationException validationEx:
                    statusCode = StatusCodes.Status400BadRequest;
                    context.Response.StatusCode = statusCode;
                    response = new
                    {
                        message = validationEx.Message,
                        type = nameof(ValidationException),
                        statusCode = statusCode
                    };
                    break;

                case BusinessRuleException businessRuleEx:
                    statusCode = StatusCodes.Status409Conflict;
                    context.Response.StatusCode = statusCode;
                    response = new
                    {
                        message = businessRuleEx.Message,
                        type = nameof(BusinessRuleException),
                        statusCode = statusCode
                    };
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    context.Response.StatusCode = statusCode;
                    response = new
                    {
                        message = "An unexpected error occurred. Please try again later.",
                        type = nameof(Exception),
                        statusCode = statusCode
                    };
                    break;
            }

            var jsonResponse = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(jsonResponse);
        }
    }
}
