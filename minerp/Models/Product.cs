namespace MiniERP.Models;

public sealed class Product : BaseEntity
{
    public required string Code { get; set; } = default!;
    public required string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public int StockOnHand { get; set; }
    public bool IsActive { get; set; } = true;
}
