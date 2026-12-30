namespace DistributionSystem.Domain.Entities;

public class User
{
    public long Id { get; private set; }

    public long RoleId { get; private set; }

    public long? CustomerId { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public string PasswordHash { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    private User() { }

    public User(
        long roleId,
        string username,
        string fullName,
        string passwordHash,
        string? email = null,
        long? customerId = null)
    {
        if (roleId <= 0)
            throw new ArgumentException("Invalid role ID.");

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.");

        if (username.Length > 50)
            throw new ArgumentException("Username is too long.");

        if (fullName.Length > 150)
            throw new ArgumentException("Full name is too long.");

        if (email?.Length > 150)
            throw new ArgumentException("Email is too long.");

        if (customerId is <= 0)
            throw new ArgumentException("Invalid customer ID.");

        RoleId = roleId;
        CustomerId = customerId;
        Username = username.Trim();
        FullName = fullName.Trim();
        Email = email?.Trim();
        PasswordHash = passwordHash;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(
        long roleId,
        string username,
        string fullName,
        string? email,
        long? customerId)
    {
        if (roleId <= 0)
            throw new ArgumentException("Invalid role ID.");

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required.");

        if (username.Trim().Length > 50)
            throw new ArgumentException("Username is too long.");

        if (fullName.Trim().Length > 150)
            throw new ArgumentException("Full name is too long.");

        if (email?.Length > 150)
            throw new ArgumentException("Email is too long.");

        if (customerId is <= 0)
            throw new ArgumentException("Invalid customer ID.");

        RoleId = roleId;
        CustomerId = customerId;
        Username = username.Trim();
        FullName = fullName.Trim();
        Email = email?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.");

        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}