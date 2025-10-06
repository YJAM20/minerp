using Microsoft.EntityFrameworkCore;
using MiniERP.Data;

namespace MiniERP.Services
{
    public abstract class ServiceBase
    {
        protected readonly ApplicationDbContext _db;
        protected ServiceBase(ApplicationDbContext db) => _db = db;

        protected async Task<bool> SaveAsync()
            => (await _db.SaveChangesAsync()) > 0;
    }
}
