
using DistributionSystem.API.Contracts.Responses;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Application.Interfaces.Services;


namespace DistributionSystem.Application.Features.Authentication.Login;

public class LoginHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        ICustomerRepository customerRepository,
        IPasswordHasherService passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse> Handle(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Username) ||
            string.IsNullOrWhiteSpace(command.Password))
        {
            throw new ArgumentException(
                "Username and password are required.");
        }

        var user = await _userRepository.GetByUsernameAsync(
            command.Username.Trim(),
            cancellationToken);

        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException(
                "Invalid username or password.");

        var passwordValid = _passwordHasher.Verify(
            command.Password,
            user.PasswordHash);

        if (!passwordValid)
            throw new UnauthorizedAccessException(
                "Invalid username or password.");

        var role = await _roleRepository.GetByIdAsync(
            user.RoleId,
            cancellationToken);

        if (role is null || !role.IsActive)
            throw new UnauthorizedAccessException(
                "Invalid username or password.");

        if (string.Equals(role.Name, "Customer", StringComparison.OrdinalIgnoreCase))
        {
            var customer = user.CustomerId.HasValue
                ? await _customerRepository.GetByIdAsync(user.CustomerId.Value, cancellationToken)
                : null;
            if (customer is null || !customer.IsActive)
                throw new UnauthorizedAccessException("Invalid username or password.");
        }

        var token = _jwtTokenService.GenerateToken(
            user, role.Name);

        return new LoginResponse(
            token.AccessToken,
            token.ExpiresAt,
            user.Id,
            user.Username,
            user.FullName,
            role.Name);
    }
}
