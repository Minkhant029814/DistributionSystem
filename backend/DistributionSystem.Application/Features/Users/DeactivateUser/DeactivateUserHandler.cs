using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Users.DeactivateUser;

public sealed class DeactivateUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateUserHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        long id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid user ID.");

        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var role = await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken);
        if (user.IsActive &&
            string.Equals(role?.Name, "Admin", StringComparison.OrdinalIgnoreCase) &&
            await _userRepository.CountActiveUsersByRoleAsync(
                user.RoleId, cancellationToken) <= 1)
        {
            throw new ConflictException(
                "The last active admin cannot be deactivated.");
        }

        user.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
