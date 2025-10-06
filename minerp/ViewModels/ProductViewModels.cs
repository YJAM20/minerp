using System.ComponentModel.DataAnnotations;

namespace MiniERP.ViewModels;

public sealed class ProductCreateVm
{
    [Required, StringLength(50)] public string Code { get; init; } = default!;
    [Required, StringLength(200)] public string Name { get; init; } = default!;
    [StringLength(2000)] public string? Description { get; init; }
    [Range(0, 1_000_000)] public decimal Price { get; init; }
    [Range(0, 1_000_000)] public decimal Cost { get; init; }
    [Range(0, 1_000_000)] public int InitialStock { get; init; }
}

public sealed class ProductEditVm
{
    [Required] public Guid Id { get; init; }
    [Required] public string Code { get; init; } = default!;
    [Required, StringLength(200)] public string Name { get; init; } = default!;
    [StringLength(2000)] public string? Description { get; init; }
    [Range(0, 1_000_000)] public decimal Price { get; init; }
    [Range(0, 1_000_000)] public decimal Cost { get; init; }
    public bool IsActive { get; init; }
    [Required] public byte[] RowVersion { get; init; } = Array.Empty<byte>();
}
