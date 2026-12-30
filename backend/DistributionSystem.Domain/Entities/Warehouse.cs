
namespace DistributionSystem.Domain.Entities;

public class Warehouse
{
    public long Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Address { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    private Warehouse() { }


    public Warehouse(string code, string name, string? address = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Warehouse code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Warehouse name is required.");

        Code = code.Trim();
        Name = name.Trim();
        Address = string.IsNullOrWhiteSpace(address)
            ? null
            : address.Trim();

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
