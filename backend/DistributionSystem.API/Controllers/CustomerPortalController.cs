using System.Security.Claims;
using DistributionSystem.Application.Features.CustomerPortal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Customer")]
[ApiController]
[Route("api/customer-portal")]
public sealed class CustomerPortalController(
    GetCustomerPortalHandler getCustomerPortalHandler) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetMyPortal(
        CancellationToken cancellationToken)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!long.TryParse(idClaim, out var userId))
            return Unauthorized();

        var portal = await getCustomerPortalHandler.Handle(userId, cancellationToken);
        return Ok(portal);
    }
}
