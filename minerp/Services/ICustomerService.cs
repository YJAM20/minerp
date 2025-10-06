using MiniERP.Models;

namespace MiniERP.Services
{
    public interface ICustomerService
    {
        // الأسماء اللي بتستخدمها MVC Controllers
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int id);
        Task<bool> CreateCustomerAsync(Customer customer);
        Task<bool> UpdateCustomerAsync(Customer customer);
        Task<bool> DeleteCustomerAsync(int id);
        Task<int> GetCustomerCountAsync();

        // الأسماء العامة اللي بتستخدمها ApiControllers
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Customer customer);
        Task<bool> UpdateAsync(Customer customer);
        Task<bool> DeleteAsync(int id);
    }
}
