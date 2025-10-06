using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.DTO;
using MiniERP.Models;

namespace MiniERP.Services;

public sealed class SalesService : ISalesService
{
    private readonly AppDbContext _db;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<SalesService> _logger;

    public SalesService(AppDbContext db, IUnitOfWork uow, ILogger<SalesService> logger)
    {
        _db = db; _uow = uow; _logger = logger;
    }

    public async Task<SaleReadDto> CreateSaleAsync(SaleCreateDto dto, CancellationToken ct)
    {
        // Validate products & stock snapshot
        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);
        if (products.Count != productIds.Count) throw new KeyNotFoundException("One or more products not found");

        decimal total = 0m;

        var sale = new Sale { Id = Guid.NewGuid(), CustomerId = dto.CustomerId, SoldAt = DateTimeOffset.UtcNow };

        await _uow.ExecuteInTransactionAsync(async _ =>
        {
            foreach (var item in dto.Items)
            {
                var product = products[item.ProductId];
                if (product.StockOnHand < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for {product.Code}");

                product.StockOnHand -= item.Quantity;
                _db.Products.Update(product);

                sale.Items.Add(new SaleItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });

                total += item.UnitPrice * item.Quantity;
            }

            sale.TotalAmount = total;
            _db.Sales.Add(sale);
            await _db.SaveChangesAsync(ct);
        }, ct);

        _logger.LogInformation("Created sale {SaleId} for customer {CustomerId} total {Total}", sale.Id, sale.CustomerId, total);

        var result = new SaleReadDto
        {
            Id = sale.Id,
            CustomerId = sale.CustomerId,
            TotalAmount = sale.TotalAmount,
            SoldAt = sale.SoldAt,
            Items = sale.Items.Select(i => new SaleItemReadDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
        return result;
    }
}
