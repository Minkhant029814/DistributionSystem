using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Users;

public sealed record UserView(
    long Id,
    string Username,
    string FullName,
    string? Email,
    long RoleId,
    long? CustomerId,
    string Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static UserView From(User user, Role role) => new(
        user.Id,
        user.Username,
        user.FullName,
        user.Email,
        user.RoleId,
        user.CustomerId,
        role.Name,
        user.IsActive,
        user.CreatedAt,
        user.UpdatedAt);
}
