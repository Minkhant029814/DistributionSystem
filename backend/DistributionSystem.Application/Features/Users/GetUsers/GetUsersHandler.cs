using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Users.GetUsers;

public sealed class GetUsersHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public GetUsersHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<IReadOnlyList<UserView>> Handle(
        CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        var roles = await _roleRepository.GetAllAsync(cancellationToken);
        var rolesById = roles.ToDictionary(role => role.Id);

        return users.Select(user =>
        {
            if (!rolesById.TryGetValue(user.RoleId, out var role))
                throw new InvalidOperationException($"Role {user.RoleId} for user {user.Id} was not found.");

            return UserView.From(user, role);
        }).ToList();
    }
}
