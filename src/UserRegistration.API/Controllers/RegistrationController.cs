using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Application.Dtos;

namespace UserRegistration.API.Controllers
{
    /// <summary>
    /// Controller for handling user registration flow endpoints.
    /// </summary>
    [ApiController]
    [Route("api/v1/users/register")]
    public class RegistrationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RegistrationController> _logger;

        /// <summary>
        /// Initializes a new instance of the RegistrationController class.
        /// </summary>
        /// <param name="mediator">The MediatR mediator instance.</param>
        /// <param name="logger">The logger instance.</param>
        public RegistrationController(IMediator mediator, ILogger<RegistrationController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Initiates the user registration process.
        /// </summary>
        /// <param name="request">The registration request containing user details and registration type.</param>
        /// <returns>The initiated registration response with user details.</returns>
        [HttpPost("initiate")]
        public async Task<ActionResult<UserResponseDto>> InitiateRegistration(
            [FromBody] InitiateRegistrationRequest request)
        {
            _logger.LogInformation("Initiating registration for IC: {IcNumber}", request.UserDetails.ICNumber);
            var command = new InitiateRegistrationCommand
            {
                UserDetails = request.UserDetails,
                RegistrationType = request.RegistrationType
            };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Accepts privacy policy (Step 1 of registration).
        /// </summary>
        /// <param name="command">The command containing user ID.</param>
        /// <returns>The step completion response.</returns>
        [HttpPost("step1")]
        public async Task<ActionResult<dynamic>> AcceptPrivacyPolicy(
            [FromBody] AcceptPrivacyPolicyCommand command)
        {
            _logger.LogInformation("Privacy policy accepted for UserId: {UserId}", command.UserId);
            var result = await _mediator.Send(command);
            return Ok(new { success = result, message = "Privacy policy accepted successfully" });
        }

        /// <summary>
        /// Creates user PIN (Step 2 of registration).
        /// </summary>
        /// <param name="command">The command containing PIN details.</param>
        /// <returns>The step completion response.</returns>
        [HttpPost("step2")]
        public async Task<ActionResult<dynamic>> CreatePin(
            [FromBody] CreatePinCommand command)
        {
            _logger.LogInformation("PIN created for UserId: {UserId}", command.UserId);
            var result = await _mediator.Send(command);
            return Ok(new { success = result, message = "PIN created successfully" });
        }

        /// <summary>
        /// Enables biometric authentication (Step 3 of registration).
        /// </summary>
        /// <param name="command">The command containing biometric preference.</param>
        /// <returns>The step completion response.</returns>
        [HttpPost("step3")]
        public async Task<ActionResult<dynamic>> EnableBiometric(
            [FromBody] EnableBiometricCommand command)
        {
            _logger.LogInformation("Biometric enabled for UserId: {UserId}", command.UserId);
            var result = await _mediator.Send(command);
            return Ok(new { success = result, message = "Biometric enabled successfully" });
        }

        /// <summary>
        /// Completes the user registration process.
        /// </summary>
        /// <param name="command">The command containing the user ID.</param>
        /// <returns>The final user response indicating successful registration.</returns>
        [HttpPost("complete")]
        public async Task<ActionResult<UserResponseDto>> CompleteRegistration(
            [FromBody] CompleteRegistrationCommand command)
        {
            _logger.LogInformation("Completing registration for UserId: {UserId}", command.UserId);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
