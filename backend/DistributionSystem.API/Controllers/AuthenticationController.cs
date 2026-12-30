
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.Authentication.Login;
using DistributionSystem.Application.Features.Users;
using DistributionSystem.Application.Features.Users.BootstrapAdmin;
using DistributionSystem.Application.Features.Users.GetCurrentUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private const string BootstrapHeader = "X-Bootstrap-Key";
    private readonly LoginHandler _loginHandler;
    private readonly BootstrapAdminHandler _bootstrapAdminHandler;
    private readonly GetCurrentUserHandler _getCurrentUserHandler;
    private readonly IConfiguration _configuration;

    public AuthenticationController(
        LoginHandler loginHandler,
        BootstrapAdminHandler bootstrapAdminHandler,
        GetCurrentUserHandler getCurrentUserHandler,
        IConfiguration configuration)
    {
        _loginHandler = loginHandler;
        _bootstrapAdminHandler = bootstrapAdminHandler;
        _getCurrentUserHandler = getCurrentUserHandler;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("bootstrap")]
    public async Task<IActionResult> Bootstrap(
        [FromHeader(Name = BootstrapHeader)] string? bootstrapKey,
        [FromBody] BootstrapAdminRequest request,
        CancellationToken cancellationToken)
    {
        var expectedKey = _configuration["Bootstrap:SecretKey"];
        if (string.IsNullOrWhiteSpace(expectedKey) ||
            Encoding.UTF8.GetByteCount(expectedKey) < 32)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { message = "Admin bootstrap requires a configured secret of at least 32 bytes." });
        }

        var suppliedBytes = Encoding.UTF8.GetBytes(bootstrapKey ?? string.Empty);
        var expectedBytes = Encoding.UTF8.GetBytes(expectedKey);
        if (!CryptographicOperations.FixedTimeEquals(suppliedBytes, expectedBytes))
            return Unauthorized();

        var admin = await _bootstrapAdminHandler.Handle(
            new BootstrapAdminCommand(
                request.Username,
                request.FullName,
                request.Email,
                request.Password),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, ToResponse(admin));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _loginHandler.Handle(
            new LoginCommand(
                request.Username,
                request.Password),
            cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!long.TryParse(idClaim, out var userId))
            return Unauthorized();

        var user = await _getCurrentUserHandler.Handle(userId, cancellationToken);
        return Ok(ToResponse(user));
    }

    private static UserResponse ToResponse(
        UserView user) => new(
            user.Id,
            user.Username,
            user.FullName,
            user.Email,
            user.RoleId,
            user.CustomerId,
            user.Role,
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt);
}
