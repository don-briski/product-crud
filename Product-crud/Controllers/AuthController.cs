using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product_crud.DTO;
using Product_crud.Interface;

namespace Product_crud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthservise _authservice;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAuthservise authservise, ILogger<AuthController> logger)
        {
            _authservice = authservise;
            _logger = logger;
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AuthResponseDTO>> Register([FromBody] RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid registration attempt");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Registering new user with username: {Username}", registerDTO.Username);

            if (await _authservice.UserExistsAsync(registerDTO.Username, registerDTO.Email))
            {
                _logger.LogWarning("User with username: {Username} or email: {Email} already exists", registerDTO.Username, registerDTO.Email);
                return BadRequest(new { message = "Username or Email already exists" });
            }

            var result = await _authservice.RegisterAsync(registerDTO);

            if (result == null)
            {
                _logger.LogError("Registration failed for username: {Username}", registerDTO.Username);
                return BadRequest(new { message = "Registration failed" });
            }

            _logger.LogInformation("User registered successfully with username: {Username}", registerDTO.Username);
            return CreatedAtAction(nameof(Register), new { id = result.UserId , message = "user sucessfully created"}, result);

        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AuthResponseDTO>> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid login attempt");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("User attempting to login with username: {Username}", loginDTO.UsernameOrEmail);

            var result = await _authservice.LoginAsync(loginDTO);
            if (result == null)
            {
                _logger.LogWarning("Login failed for username: {Username}", loginDTO.UsernameOrEmail);
                return BadRequest(new { message = "Invalid username or password" });
            }
            _logger.LogInformation("User logged in successfully with username: {Username}", loginDTO.UsernameOrEmail);
            return Ok( new {message= "user succefully login", data = result });
        }
    }
}
