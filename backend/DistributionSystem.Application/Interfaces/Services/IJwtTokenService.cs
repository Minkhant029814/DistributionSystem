
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Interfaces.Services;

public interface IJwtTokenService
{
    GeneratedJwtToken GenerateToken(User user, string roleName);
}
