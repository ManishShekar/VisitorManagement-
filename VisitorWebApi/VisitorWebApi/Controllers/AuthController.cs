using Microsoft.AspNetCore.Mvc;
using VisitorRequestWebAPI.Data.Interfaces;
using VisitorWebApi.Core.Models;
using VisitorWebApi.Utilities.services;

namespace VisitorRequestWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILoginRepository _repo;

        private readonly TokenService _tokenService;

        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ILoginRepository repo,
            TokenService tokenService,
            ILogger<AuthController> logger)
        {
            _repo = repo;

            _tokenService = tokenService;

            _logger = logger;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            try
            {
                _logger.LogInformation(
                    "Login attempt for user {Username}",
                    dto.Username
                );

                if (
                    string.IsNullOrWhiteSpace(dto.Username)
                    ||
                    string.IsNullOrWhiteSpace(dto.Password)
                )
                {

                    return BadRequest(
                        "Username and Password are required."
                    );
                }

                var user = await _repo.CheckLogin(
                    dto.Username,
                    dto.Password
                );

                if (user == null)
                {
                    return Unauthorized(
                        "Invalid Username or Password."
                    );
                }

                var token =
                    _tokenService.CreateToken(
                        user.Username,
                        user.Role
                    );

                _logger.LogInformation(
                    "User {Username} logged in successfully",
                    user.Username
                );

                return Ok(new
                {
                    token,

                    user.Username,

                    user.Role
                });
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred during login"
                );

                return StatusCode(
                    500,
                    "Internal Server Error"
                );
            }
        }
    }
}