using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _db;
        public ProductService(ApplicationDbContext db) => _db = db;

        // 🟢 CRUD الأساسية
        public Task<List<Product>> GetAllProductsAsync()
            => _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync();

        public Task<Product?> GetProductByIdAsync(int id)
            => _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        public async Task<bool> CreateProductAsync(Product product)
        {
            _db.Products.Add(product);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            _db.Products.Update(product);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var entity = await _db.Products.FindAsync(id);
            if (entity is null) return false;
            _db.Products.Remove(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        // 🟢 Dashboard & Reports
        public Task<int> GetProductCountAsync() => _db.Products.CountAsync();

        public Task<List<Product>> GetLowStockProductsAsync(int threshold = 5)
            => _db.Products.AsNoTracking()
               .Where(p => p.StockQuantity <= (p.MinimumStockLevel > 0 ? p.MinimumStockLevel : threshold))
               .OrderBy(p => p.StockQuantity)
               .ToListAsync();

        // 🟢 Wrappers (علشان الـ API Controllers تشتغل)
        public Task<List<Product>> GetAllAsync() => GetAllProductsAsync();
        public Task<Product?> GetByIdAsync(int id) => GetProductByIdAsync(id);
        public Task<bool> CreateAsync(Product p) => CreateProductAsync(p);
        public Task<bool> UpdateAsync(Product p) => UpdateProductAsync(p);
        public Task<bool> DeleteAsync(int id) => DeleteProductAsync(id);
    }
}
