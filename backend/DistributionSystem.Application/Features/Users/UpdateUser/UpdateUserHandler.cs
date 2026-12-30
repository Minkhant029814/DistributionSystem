using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Features.Users;
using DistributionSystem.Application.Features.Users.CreateUser;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Application.Interfaces.Services;

namespace DistributionSystem.Application.Features.Users.UpdateUser;

public sealed class UpdateUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateUserHandler _createUserHandler;

    public UpdateUserHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPasswordHasherService passwordHasher,
        IUnitOfWork unitOfWork,
        CreateUserHandler createUserHandler)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _createUserHandler = createUserHandler;
    }

    public async Task<UserView> Handle(
        UpdateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id <= 0)
            throw new ArgumentException("Invalid user ID.");

        CreateUserHandler.ValidateProfile(
            command.Username,
            command.FullName,
            command.Email);
        CreateUserHandler.ValidateRole(command.Role);

        if (command.Password is not null)
            CreateUserHandler.ValidatePassword(command.Password);

        var user = await _userRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (await _userRepository.IsUsernameTakenAsync(
            command.Username.Trim(), command.Id, cancellationToken))
        {
            throw new ConflictException("Username is already in use.");
        }

        var role = await _roleRepository.GetByNameAsync(
            command.Role.Trim(), cancellationToken);
        if (role is null || !role.IsActive)
            throw new ArgumentException("An active role is required.");

        var currentRole = await _roleRepository.GetByIdAsync(
            user.RoleId, cancellationToken);
        if (user.IsActive &&
            string.Equals(currentRole?.Name, "Admin", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(role.Name, "Admin", StringComparison.OrdinalIgnoreCase) &&
            await _userRepository.CountActiveUsersByRoleAsync(
                user.RoleId, cancellationToken) <= 1)
        {
            throw new ConflictException(
                "The last active admin cannot be reassigned to another role.");
        }

        await _createUserHandler.ValidateCustomerLinkAsync(
            role.Name, command.CustomerId, cancellationToken, user.Id);

        user.UpdateProfile(
            role.Id,
            command.Username,
            command.FullName,
            command.Email,
            command.CustomerId);

        if (!string.IsNullOrEmpty(command.Password))
            user.UpdatePasswordHash(_passwordHasher.Hash(command.Password));

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return UserView.From(user, role);
    }
}
