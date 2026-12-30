using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Features.Users;
using DistributionSystem.Application.Features.Users.CreateUser;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Application.Interfaces.Services;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Users.BootstrapAdmin;

public sealed class BootstrapAdminHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public BootstrapAdminHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IPasswordHasherService passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserView> Handle(
        BootstrapAdminCommand command,
        CancellationToken cancellationToken = default)
    {
        CreateUserHandler.ValidateProfile(
            command.Username,
            command.FullName,
            command.Email);
        CreateUserHandler.ValidatePassword(command.Password);

        var adminRole = await _roleRepository.GetByNameAsync("Admin", cancellationToken)
            ?? throw new InvalidOperationException("The Admin role is not configured.");
        if (!adminRole.IsActive)
            throw new InvalidOperationException("The Admin role is inactive.");

        var admin = new User(
            adminRole.Id,
            command.Username.Trim(),
            command.FullName,
            _passwordHasher.Hash(command.Password),
            command.Email);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (await _userRepository.HasAnyUsersAsync(cancellationToken))
                throw new ConflictException("Initial admin setup has already been completed.");

            _userRepository.Add(admin);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }, cancellationToken);

        return UserView.From(admin, adminRole);
    }
}
