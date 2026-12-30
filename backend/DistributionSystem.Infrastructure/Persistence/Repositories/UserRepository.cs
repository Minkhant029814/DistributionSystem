
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Domain.Entities;
using DistributionSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DistributionSystem.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DistributionDbContext _context;

    public UserRepository(DistributionDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Username == username,
                cancellationToken);
    }

    public Task<User?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return _context.Users.FirstOrDefaultAsync(
            user => user.Id == id,
            cancellationToken);
    }

    public Task<List<User>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Users
            .AsNoTracking()
            .OrderBy(user => user.Username)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> IsUsernameTakenAsync(
        string username,
        long? exceptUserId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Users.Where(user => user.Username == username);
        if (exceptUserId.HasValue)
            query = query.Where(user => user.Id != exceptUserId.Value);

        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsCustomerLinkedAsync(
        long customerId,
        long? exceptUserId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Users.Where(user => user.CustomerId == customerId);
        if (exceptUserId.HasValue)
            query = query.Where(user => user.Id != exceptUserId.Value);

        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> HasAnyUsersAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.Users.AnyAsync(cancellationToken);
    }

    public Task<int> CountActiveUsersByRoleAsync(
        long roleId,
        CancellationToken cancellationToken = default)
    {
        return _context.Users.CountAsync(
            user => user.RoleId == roleId && user.IsActive,
            cancellationToken);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }
}
