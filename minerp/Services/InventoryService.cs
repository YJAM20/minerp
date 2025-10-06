using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.DTO;
using MiniERP.Models;

namespace MiniERP.Services;

public sealed class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;
    private readonly IUnitOfWork _uow;

    public InventoryService(AppDbContext db, IUnitOfWork uow)
    {
        _db = db; _uow = uow;
    }

    public async Task<PagedResult<ProductReadDto>> ListProductsAsync(int page, int pageSize, CancellationToken ct)
    {
        var query = _db.Products.AsNoTracking().OrderBy(p => p.Code);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new ProductReadDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockOnHand = p.StockOnHand,
                IsActive = p.IsActive,
                RowVersion = p.RowVersion
            }).ToListAsync(ct);
        return new PagedResult<ProductReadDto> { Items = items, TotalCount = total };
    }

    public async Task<ProductReadDto> GetProductAsync(Guid id, CancellationToken ct)
    {
        var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new KeyNotFoundException("Product not found");
        return new ProductReadDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockOnHand = p.StockOnHand,
            IsActive = p.IsActive,
            RowVersion = p.RowVersion
        };
    }

    public async Task<ProductReadDto> CreateProductAsync(ProductCreateDto dto, CancellationToken ct)
    {
        var entity = new Product
        {
            Id = Guid.NewGuid(),
            Code = dto.Code.Trim(),
            Name = dto.Name.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            Cost = dto.Cost,
            StockOnHand = 0,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = null,
            IsActive = true
        };

        await _uow.ExecuteInTransactionAsync(async _ =>
        {
            _db.Products.Add(entity);
            await _db.SaveChangesAsync(ct);

            if (dto.InitialStock > 0)
            {
                entity.StockOnHand += dto.InitialStock;
                _db.Products.Update(entity);
                await _db.SaveChangesAsync(ct);
            }
        }, ct);

        return await GetProductAsync(entity.Id, ct);
    }

    public async Task<ProductReadDto> UpdateProductAsync(Guid id, ProductUpdateDto dto, CancellationToken ct)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new KeyNotFoundException("Product not found");

        // optimistic concurrency
        if (!p.RowVersion.SequenceEqual(dto.RowVersion))
            throw new DbUpdateConcurrencyException("Concurrency token mismatch");

        p.Name = dto.Name.Trim();
        p.Description = dto.Description;
        p.Price = dto.Price;
        p.Cost = dto.Cost;
        p.IsActive = dto.IsActive;
        p.UpdatedAt = DateTimeOffset.UtcNow;

        await _uow.SaveChangesAsync(ct);
        return await GetProductAsync(id, ct);
    }

    public async Task DeleteProductAsync(Guid id, byte[] rowVersion, CancellationToken ct)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new KeyNotFoundException("Product not found");

        if (!p.RowVersion.SequenceEqual(rowVersion))
            throw new DbUpdateConcurrencyException("Concurrency token mismatch");

        _db.Products.Remove(p);
        await _uow.SaveChangesAsync(ct);
    }
}
