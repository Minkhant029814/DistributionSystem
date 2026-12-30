
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<List<User>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> IsUsernameTakenAsync(
        string username,
        long? exceptUserId = null,
        CancellationToken cancellationToken = default);

    Task<bool> IsCustomerLinkedAsync(
        long customerId,
        long? exceptUserId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasAnyUsersAsync(
        CancellationToken cancellationToken = default);

    Task<int> CountActiveUsersByRoleAsync(
        long roleId,
        CancellationToken cancellationToken = default);

    void Add(User user);
}
