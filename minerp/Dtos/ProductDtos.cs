using System.ComponentModel.DataAnnotations;
using MiniERP.Infrastructure;

namespace MiniERP.DTO;

public sealed class ProductCreateDto
{
    [Required, StringLength(50)] public string Code { get; init; } = default!;
    [Required, StringLength(200)] public string Name { get; init; } = default!;
    [StringLength(2000)] public string? Description { get; init; }
    [Range(0, 1_000_000)] public decimal Price { get; init; }
    [Range(0, 1_000_000)] public decimal Cost { get; init; }
    public int InitialStock { get; init; } = 0;

    [Sensitive] public string? IgnoredSecret { get; init; } // example; will be redacted
}

public sealed class ProductUpdateDto
{
    [Required, StringLength(200)] public string Name { get; init; } = default!;
    [StringLength(2000)] public string? Description { get; init; }
    [Range(0, 1_000_000)] public decimal Price { get; init; }
    [Range(0, 1_000_000)] public decimal Cost { get; init; }
    public bool IsActive { get; init; } = true;

    [Required] public byte[] RowVersion { get; init; } = Array.Empty<byte>();
}

public sealed class ProductReadDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = default!;
    public string Name { get; init; } = default!;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int StockOnHand { get; init; }
    public bool IsActive { get; init; }
    public byte[] RowVersion { get; init; } = Array.Empty<byte>();
}
