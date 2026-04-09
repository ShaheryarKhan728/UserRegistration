using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserRegistration.Application.Features.Registration.Commands;
using UserRegistration.Application.Dtos;

namespace UserRegistration.API.Controllers
{
    /// <summary>
    /// Controller for handling user migration flow endpoints.
    /// </summary>
    [ApiController]
    [Route("api/v1/users/migrate")]
    public class MigrationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MigrationController> _logger;

        /// <summary>
        /// Initializes a new instance of the MigrationController class.
        /// </summary>
        /// <param name="mediator">The MediatR mediator instance.</param>
        /// <param name="logger">The logger instance.</param>
        public MigrationController(IMediator mediator, ILogger<MigrationController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Initiates the user migration process for existing customers.
        /// </summary>
        /// <param name="request">The request containing customer details for migration.</param>
        /// <returns>The initiated migration response with user details.</returns>
        [HttpPost("initiate")]
        public async Task<ActionResult<UserResponseDto>> InitiateMigration(
            [FromBody] UserRequestDto request)
        {
            _logger.LogInformation("Initiating migration for IC: {IcNumber}", request.ICNumber);
            var command = new InitiateMigrationCommand { CustomerDetails = request };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Completes the user migration process.
        /// </summary>
        /// <param name="command">The command containing the user ID.</param>
        /// <returns>The final user response indicating successful migration.</returns>
        [HttpPost("complete")]
        public async Task<ActionResult<UserResponseDto>> CompleteMigration(
            [FromBody] CompleteMigrationCommand command)
        {
            _logger.LogInformation("Completing migration for UserId: {UserId}", command.UserId);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
