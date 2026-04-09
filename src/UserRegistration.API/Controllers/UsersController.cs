using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserRegistration.Application.Features.Registration.Queries;
using UserRegistration.Application.Dtos;

namespace UserRegistration.API.Controllers
{
    /// <summary>
    /// Controller for user-related operations and validations.
    /// </summary>
    [ApiController]
    [Route("api/v1/users")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        /// <summary>
        /// Initializes a new instance of the UsersController class.
        /// </summary>
        /// <param name="mediator">The MediatR mediator instance.</param>
        /// <param name="logger">The logger instance.</param>
        public UsersController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Checks if an IC number already exists in the system.
        /// </summary>
        /// <param name="icNumber">The IC number to check.</param>
        /// <returns>A response indicating if the IC number exists.</returns>
        [HttpGet("check-ic/{icNumber}")]
        public async Task<ActionResult<dynamic>> CheckIcExists(string icNumber)
        {
            _logger.LogInformation("Checking if IC number exists: {IcNumber}", icNumber);
            
            var query = new CheckICExistsQuery { ICNumber = icNumber };
            var exists = await _mediator.Send(query);
            
            return Ok(new
            {
                icNumber = icNumber,
                exists = exists,
                message = exists ? "IC number already registered" : "IC number is available"
            });
        }

        /// <summary>
        /// Checks if an email address already exists in the system.
        /// </summary>
        /// <param name="email">The email address to check.</param>
        /// <returns>A response indicating if the email exists.</returns>
        [HttpGet("check-email/{email}")]
        public async Task<ActionResult<dynamic>> CheckEmailExists(string email)
        {
            _logger.LogInformation("Checking if email exists: {Email}", email);
            
            var query = new CheckEmailExistsQuery { Email = email };
            var exists = await _mediator.Send(query);
            
            return Ok(new
            {
                email = email,
                exists = exists,
                message = exists ? "Email address already registered" : "Email address is available"
            });
        }

        /// <summary>
        /// Retrieves user information by user ID.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>The user details.</returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserResponseDto>> GetUserById(Guid userId)
        {
            _logger.LogInformation("Getting user by ID: {UserId}", userId);
            
            var query = new GetUserByIdQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves user information by IC number.
        /// </summary>
        /// <param name="icNumber">The IC number.</param>
        /// <returns>The user details.</returns>
        [HttpGet("by-ic/{icNumber}")]
        public async Task<ActionResult<UserResponseDto>> GetUserByIcNumber(string icNumber)
        {
            _logger.LogInformation("Getting user by IC number: {IcNumber}", icNumber);
            
            var query = new GetUserByICNumberQuery { ICNumber = icNumber };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves user information by email address.
        /// </summary>
        /// <param name="email">The email address.</param>
        /// <returns>The user details.</returns>
        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<UserResponseDto>> GetUserByEmail(string email)
        {
            _logger.LogInformation("Getting user by email: {Email}", email);
            
            var query = new GetUserByEmailQuery { Email = email };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
