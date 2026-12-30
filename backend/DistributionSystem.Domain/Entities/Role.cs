namespace DistributionSystem.Domain.Entities;

public class Role
{
    public long Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Role() { }

    public Role(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.");

        if (name.Length > 50)
            throw new ArgumentException("Role name is too long.");

        if (description?.Length > 200)
            throw new ArgumentException("Description is too long.");

        Name = name.Trim();
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}