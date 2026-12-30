using DistributionSystem.API.Contracts.Requests;
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Features.Users.CreateUser;
using DistributionSystem.Application.Features.Users.DeactivateUser;
using DistributionSystem.Application.Features.Users.GetUserById;
using DistributionSystem.Application.Features.Users.GetUsers;
using DistributionSystem.Application.Features.Users.UpdateUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistributionSystem.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly CreateUserHandler _createUserHandler;
    private readonly GetUsersHandler _getUsersHandler;
    private readonly GetUserByIdHandler _getUserByIdHandler;
    private readonly UpdateUserHandler _updateUserHandler;
    private readonly DeactivateUserHandler _deactivateUserHandler;

    public UsersController(
        CreateUserHandler createUserHandler,
        GetUsersHandler getUsersHandler,
        GetUserByIdHandler getUserByIdHandler,
        UpdateUserHandler updateUserHandler,
        DeactivateUserHandler deactivateUserHandler)
    {
        _createUserHandler = createUserHandler;
        _getUsersHandler = getUsersHandler;
        _getUserByIdHandler = getUserByIdHandler;
        _updateUserHandler = updateUserHandler;
        _deactivateUserHandler = deactivateUserHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _createUserHandler.Handle(
            new CreateUserCommand(
                request.Username,
                request.FullName,
                request.Email,
                request.Password,
                request.Role,
                request.CustomerId),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            ToResponse(user));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var users = await _getUsersHandler.Handle(cancellationToken);
        return Ok(users.Select(ToResponse).ToList());
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var user = await _getUserByIdHandler.Handle(id, cancellationToken);
        return Ok(ToResponse(user));
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _updateUserHandler.Handle(
            new UpdateUserCommand(
                id,
                request.Username,
                request.FullName,
                request.Email,
                request.Role,
                request.Password,
                request.CustomerId),
            cancellationToken);

        return Ok(ToResponse(user));
    }

    [HttpPatch("{id:long}/deactivate")]
    public async Task<IActionResult> Deactivate(
        long id,
        CancellationToken cancellationToken)
    {
        await _deactivateUserHandler.Handle(id, cancellationToken);
        return NoContent();
    }

    private static UserResponse ToResponse(
        DistributionSystem.Application.Features.Users.UserView user) => new(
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
