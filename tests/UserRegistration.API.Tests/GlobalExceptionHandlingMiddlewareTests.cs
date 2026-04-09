using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using UserRegistration.API.Middleware;
using UserRegistration.Domain.Exceptions;

namespace UserRegistration.API.Tests
{
    /// <summary>
    /// Tests for Global Exception Handling Middleware.
    /// </summary>
    public class GlobalExceptionHandlingMiddlewareTests
    {
        [Fact]
        public async Task Middleware_WhenNoExceptionThrown_ShouldCallNextMiddleware()
        {
            // Arrange
            var nextCalled = false;
            RequestDelegate next = async (context) =>
            {
                nextCalled = true;
                await Task.CompletedTask;
            };

            var middleware = new GlobalExceptionHandlingMiddleware(next, Mock.Of<ILogger<GlobalExceptionHandlingMiddleware>>());
            var context = new DefaultHttpContext();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            nextCalled.Should().BeTrue();
        }

        [Fact]
        public async Task Middleware_WhenNotFoundExceptionThrown_ShouldReturn404()
        {
            // Arrange
            var message = "User not found";
            RequestDelegate next = async (context) =>
            {
                throw new NotFoundException(message);
            };

            var middleware = new GlobalExceptionHandlingMiddleware(next, Mock.Of<ILogger<GlobalExceptionHandlingMiddleware>>());
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            var body = await reader.ReadToEndAsync();
            var response = JsonSerializer.Deserialize<JsonElement>(body);
            response.GetProperty("type").GetString().Should().Be("NotFoundException");
        }

        [Fact]
        public async Task Middleware_WhenValidationExceptionThrown_ShouldReturn400()
        {
            // Arrange
            var message = "Validation failed";
            RequestDelegate next = async (context) =>
            {
                throw new ValidationException(message);
            };

            var middleware = new GlobalExceptionHandlingMiddleware(next, Mock.Of<ILogger<GlobalExceptionHandlingMiddleware>>());
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task Middleware_WhenBusinessRuleExceptionThrown_ShouldReturn409()
        {
            // Arrange
            var message = "Business rule violation";
            RequestDelegate next = async (context) =>
            {
                throw new BusinessRuleException(message);
            };

            var middleware = new GlobalExceptionHandlingMiddleware(next, Mock.Of<ILogger<GlobalExceptionHandlingMiddleware>>());
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        }

        [Fact]
        public async Task Middleware_WhenUnhandledExceptionThrown_ShouldReturn500()
        {
            // Arrange
            RequestDelegate next = async (context) =>
            {
                throw new Exception("Unhandled exception");
            };

            var middleware = new GlobalExceptionHandlingMiddleware(next, Mock.Of<ILogger<GlobalExceptionHandlingMiddleware>>());
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        }

        [Fact]
        public async Task Middleware_ResponseShouldBeJsonContentType()
        {
            // Arrange
            RequestDelegate next = async (context) =>
            {
                throw new NotFoundException("Test");
            };

            var middleware = new GlobalExceptionHandlingMiddleware(next, Mock.Of<ILogger<GlobalExceptionHandlingMiddleware>>());
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.ContentType.Should().Be("application/json");
        }
    }
}
