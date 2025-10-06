using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _db;
        public SupplierService(ApplicationDbContext db) => _db = db;

        public Task<List<Supplier>> GetAllSuppliersAsync()
            => _db.Suppliers.AsNoTracking()
                .OrderBy(s => s.CompanyName)
                .ToListAsync();

        public Task<Supplier?> GetSupplierByIdAsync(int id)
            => _db.Suppliers.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<bool> CreateSupplierAsync(Supplier supplier)
        {
            _db.Suppliers.Add(supplier);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateSupplierAsync(Supplier supplier)
        {
            _db.Suppliers.Update(supplier);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var entity = await _db.Suppliers.FindAsync(id);
            if (entity is null) return false;
            _db.Suppliers.Remove(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        public Task<int> GetSupplierCountAsync() => _db.Suppliers.CountAsync();

        // Aliases
        public Task<List<Supplier>> GetAllAsync() => GetAllSuppliersAsync();
        public Task<Supplier?> GetByIdAsync(int id) => GetSupplierByIdAsync(id);
        public Task<bool> CreateAsync(Supplier s) => CreateSupplierAsync(s);
        public Task<bool> UpdateAsync(Supplier s) => UpdateSupplierAsync(s);
        public Task<bool> DeleteAsync(int id) => DeleteSupplierAsync(id);
    }
}
