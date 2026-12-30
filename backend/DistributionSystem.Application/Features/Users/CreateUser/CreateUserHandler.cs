using DistributionSystem.Application.Common.Exceptions;
using DistributionSystem.Application.Features.Users;
using DistributionSystem.Application.Interfaces;
using DistributionSystem.Application.Interfaces.Repositories;
using DistributionSystem.Application.Interfaces.Services;
using DistributionSystem.Domain.Entities;

namespace DistributionSystem.Application.Features.Users.CreateUser;

public sealed class CreateUserHandler
{
    private const int MinimumPasswordLength = 12;

    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        ICustomerRepository customerRepository,
        IPasswordHasherService passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserView> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ValidateProfile(command.Username, command.FullName, command.Email);
        ValidatePassword(command.Password);
        ValidateRole(command.Role);

        var username = command.Username.Trim();
        if (await _userRepository.IsUsernameTakenAsync(
            username, cancellationToken: cancellationToken))
        {
            throw new ConflictException("Username is already in use.");
        }

        var role = await _roleRepository.GetByNameAsync(
            command.Role.Trim(), cancellationToken);
        if (role is null || !role.IsActive)
            throw new ArgumentException("An active role is required.");

        await ValidateCustomerLinkAsync(role.Name, command.CustomerId, cancellationToken);

        var user = new User(
            role.Id,
            username,
            command.FullName,
            _passwordHasher.Hash(command.Password),
            command.Email,
            command.CustomerId);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return UserView.From(user, role);
    }

    internal async Task ValidateCustomerLinkAsync(
        string role,
        long? customerId,
        CancellationToken cancellationToken,
        long? exceptUserId = null)
    {
        var isCustomer = string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase);
        if (!isCustomer && customerId.HasValue)
            throw new ArgumentException("Only Customer accounts can be linked to a customer record.");

        if (!isCustomer)
            return;

        if (!customerId.HasValue)
            throw new ArgumentException("A customer record is required for Customer accounts.");

        var customer = await _customerRepository.GetByIdAsync(customerId.Value, cancellationToken);
        if (customer is null || !customer.IsActive)
            throw new ArgumentException("An active customer record is required.");

        if (await _userRepository.IsCustomerLinkedAsync(customerId.Value, exceptUserId, cancellationToken))
            throw new ConflictException("This customer already has a sign-in account.");
    }

    internal static void ValidateProfile(
        string? username,
        string? fullName,
        string? email)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 50)
        {
            throw new ArgumentException(
                "Username is required and must be at most 50 characters.");
        }

        if (string.IsNullOrWhiteSpace(fullName) || fullName.Trim().Length > 150)
        {
            throw new ArgumentException(
                "Full name is required and must be at most 150 characters.");
        }

        if (email?.Length > 150)
            throw new ArgumentException("Email must be at most 150 characters.");
    }

    internal static void ValidatePassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) ||
            password.Length < MinimumPasswordLength ||
            password.Length > 200)
        {
            throw new ArgumentException(
                "Password must be between 12 and 200 characters.");
        }
    }

    internal static void ValidateRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role) || role.Trim().Length > 50)
            throw new ArgumentException("A role is required and must be at most 50 characters.");
    }
}
