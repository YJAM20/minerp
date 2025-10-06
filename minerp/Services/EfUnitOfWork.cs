using Microsoft.EntityFrameworkCore;
using MiniERP.Data;

namespace MiniERP.Services;

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public EfUnitOfWork(AppDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        await work(ct);
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
