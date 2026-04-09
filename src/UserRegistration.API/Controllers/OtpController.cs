using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Application.Dtos;

namespace UserRegistration.API.Controllers
{
    /// <summary>
    /// Controller for handling OTP (One-Time Password) operations.
    /// </summary>
    [ApiController]
    [Route("api/v1/users/otp")]
    public class OtpController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OtpController> _logger;

        /// <summary>
        /// Initializes a new instance of the OtpController class.
        /// </summary>
        /// <param name="mediator">The MediatR mediator instance.</param>
        /// <param name="logger">The logger instance.</param>
        public OtpController(IMediator mediator, ILogger<OtpController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Sends an OTP code to the user's mobile or email.
        /// </summary>
        /// <param name="request">The OTP request containing user ID and channel (Mobile/Email).</param>
        /// <returns>The OTP verification response with status.</returns>
        [HttpPost("send")]
        public async Task<ActionResult<OtpVerificationResponseDto>> SendOtp(
            [FromBody] OtpRequestDto request)
        {
            _logger.LogInformation("Sending OTP to UserId: {UserId}, Channel: {Channel}", 
                request.UserId, request.Channel);
            
            // In a real scenario, this would trigger actual OTP sending
            // For now, we'll create a mock response
            var response = new OtpVerificationResponseDto
            {
                OtpVerificationId = Guid.NewGuid(),
                UserId = request.UserId,
                VerificationStatus = 1, // Pending
                Attempts = 0,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                CreatedAt = DateTime.UtcNow
            };

            return Ok(response);
        }

        /// <summary>
        /// Verifies the OTP code provided by the user.
        /// </summary>
        /// <param name="request">The OTP verification request containing the OTP code.</param>
        /// <returns>The result of OTP verification.</returns>
        [HttpPost("verify")]
        public async Task<ActionResult<OtpVerificationResponseDto>> VerifyOtp(
            [FromBody] OtpVerifyRequestDto request)
        {
            _logger.LogInformation("Verifying OTP for UserId: {UserId}", request.UserId);
            
            var command = new VerifyOtpCommand
            {
                OtpDetails = request
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Gets the current OTP status for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>The current OTP verification status.</returns>
        [HttpGet("status/{userId}")]
        public async Task<ActionResult<OtpVerificationResponseDto>> GetOtpStatus(Guid userId)
        {
            _logger.LogInformation("Getting OTP status for UserId: {UserId}", userId);
            
            var query = new GetOtpStatusQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
