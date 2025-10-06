using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly ApplicationDbContext _db;
        public PurchaseService(ApplicationDbContext db) => _db = db;

        public Task<List<Purchase>> GetAllPurchasesAsync()
            => _db.Purchases
                  .Include(p => p.Supplier)
                  .Include(p => p.Employee)
                  .Include(p => p.PurchaseItems).ThenInclude(i => i.Product)
                  .AsNoTracking()
                  .OrderByDescending(p => p.PurchaseDate)
                  .ToListAsync();

        public Task<Purchase?> GetPurchaseByIdAsync(int id)
            => _db.Purchases
                  .Include(p => p.Supplier)
                  .Include(p => p.Employee)
                  .Include(p => p.PurchaseItems).ThenInclude(i => i.Product)
                  .AsNoTracking()
                  .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<bool> CreatePurchaseAsync(Purchase purchase)
        {
            _db.Purchases.Add(purchase);
            // ملاحظـة: الكنترولر عدّل مخزون المنتجات على نفس DbContext Scope
            // فهنا مجرد SaveChanges() يكفي لحفظ كل التغييرات
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdatePurchaseAsync(Purchase purchase)
        {
            _db.Purchases.Update(purchase);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletePurchaseAsync(int id)
        {
            var entity = await _db.Purchases.FindAsync(id);
            if (entity is null) return false;
            _db.Purchases.Remove(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        // Aliases
        public Task<List<Purchase>> GetAllAsync() => GetAllPurchasesAsync();
        public Task<Purchase?> GetByIdAsync(int id) => GetPurchaseByIdAsync(id);
        public Task<bool> CreateAsync(Purchase p) => CreatePurchaseAsync(p);
        public Task<bool> UpdateAsync(Purchase p) => UpdatePurchaseAsync(p);
        public Task<bool> DeleteAsync(int id) => DeletePurchaseAsync(id);
    }
}
