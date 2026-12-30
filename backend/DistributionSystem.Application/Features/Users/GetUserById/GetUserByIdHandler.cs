using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Interfaces.Repositories;

namespace DistributionSystem.Application.Features.Users.GetUserById;

public sealed class GetUserByIdHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public GetUserByIdHandler(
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
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var role = await _roleRepository.GetByIdAsync(user.RoleId, cancellationToken)
            ?? throw new InvalidOperationException($"Role {user.RoleId} for user {user.Id} was not found.");

        return UserView.From(user, role);
    }
}
