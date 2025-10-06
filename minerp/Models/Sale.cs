namespace MiniERP.Models;

public sealed class Sale : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    public decimal TotalAmount { get; set; }
    public DateTimeOffset SoldAt { get; set; } = DateTimeOffset.UtcNow;
}
