using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _db;
        public CustomerService(ApplicationDbContext db) => _db = db;

        // التنفيذ الأساسي (أسماء MVC)
        public Task<List<Customer>> GetAllCustomersAsync()
            => _db.Customers.AsNoTracking().OrderBy(c => c.CompanyName).ToListAsync();

        public Task<Customer?> GetCustomerByIdAsync(int id)
            => _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> CreateCustomerAsync(Customer customer)
        {
            _db.Customers.Add(customer);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            _db.Customers.Update(customer);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var entity = await _db.Customers.FindAsync(id);
            if (entity is null) return false;
            _db.Customers.Remove(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        public Task<int> GetCustomerCountAsync() => _db.Customers.CountAsync();

        // Wrappers للأسماء العامة (تُستخدم في ApiControllers)
        public Task<List<Customer>> GetAllAsync() => GetAllCustomersAsync();
        public Task<Customer?> GetByIdAsync(int id) => GetCustomerByIdAsync(id);
        public Task<bool> CreateAsync(Customer c) => CreateCustomerAsync(c);
        public Task<bool> UpdateAsync(Customer c) => UpdateCustomerAsync(c);
        public Task<bool> DeleteAsync(int id) => DeleteCustomerAsync(id);
    }
}
