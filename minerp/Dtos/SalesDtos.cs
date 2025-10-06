using System.ComponentModel.DataAnnotations;

namespace MiniERP.DTO;

public sealed class SaleCreateDto
{
    [Required] public Guid CustomerId { get; init; }
    [Required, MinLength(1)] public List<SaleItemCreateDto> Items { get; init; } = new();
}

public sealed class SaleItemCreateDto
{
    [Required] public Guid ProductId { get; init; }
    [Range(1, 100000)] public int Quantity { get; init; }
    [Range(0, 1_000_000)] public decimal UnitPrice { get; init; }
}

public sealed class SaleReadDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public DateTimeOffset SoldAt { get; init; }
    public List<SaleItemReadDto> Items { get; init; } = new();
}

public sealed class SaleItemReadDto
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
