using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Users.GetCurrentUser;

public sealed class GetCurrentUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public GetCurrentUserHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<UserView> Handle(
        long id,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException("User account is unavailable.");

        var role = await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken);
        if (role is null || !role.IsActive)
            throw new UnauthorizedAccessException("User role is unavailable.");

        return UserView.From(user, role);
    }
}
