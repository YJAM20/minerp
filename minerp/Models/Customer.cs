namespace MiniERP.Models;

public sealed class Customer : BaseEntity
{
    public required string Name { get; set; } = default!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
}
