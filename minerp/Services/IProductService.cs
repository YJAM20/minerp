using MiniERP.Models;

namespace MiniERP.Services
{
    public interface IProductService
    {
        // 🟢 CRUD أساسية
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<bool> CreateProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);

        // 🟢 Dashboard & Reports
        Task<int> GetProductCountAsync();
        Task<List<Product>> GetLowStockProductsAsync(int threshold = 5);

        // 🟢 للأسماء العامة (لـ API Controllers أو أي كود قديم)
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }
}
