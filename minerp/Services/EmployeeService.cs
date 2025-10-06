using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _db;
        public EmployeeService(ApplicationDbContext db) => _db = db;

        // تنفيذ MVC
        public Task<List<Employee>> GetAllEmployeesAsync()
            => _db.Employees
                  .AsNoTracking()
                  .OrderBy(e => e.LastName)      // بدلاً من FullName
                  .ThenBy(e => e.FirstName)      // ترتيب ثانوي
                  .ToListAsync();

        public Task<Employee?> GetEmployeeByIdAsync(int id)
            => _db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

        public async Task<bool> CreateEmployeeAsync(Employee employee)
        {
            _db.Employees.Add(employee);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            _db.Employees.Update(employee);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var entity = await _db.Employees.FindAsync(id);
            if (entity is null) return false;
            _db.Employees.Remove(entity);
            return await _db.SaveChangesAsync() > 0;
        }

        public Task<int> GetEmployeeCountAsync() => _db.Employees.CountAsync(e => e.IsActive);

        // Wrappers لأسماء الـ API
        public Task<List<Employee>> GetAllAsync() => GetAllEmployeesAsync();
        public Task<Employee?> GetByIdAsync(int id) => GetEmployeeByIdAsync(id);
        public Task<bool> CreateAsync(Employee e) => CreateEmployeeAsync(e);
        public Task<bool> UpdateAsync(Employee e) => UpdateEmployeeAsync(e);
        public Task<bool> DeleteAsync(int id) => DeleteEmployeeAsync(id);
    }
}
