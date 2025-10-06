namespace MiniERP.Models;

public sealed class Purchase : BaseEntity
{
    public string SupplierName { get; set; } = default!;
    public ICollection<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
    public decimal TotalCost { get; set; }
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
}
