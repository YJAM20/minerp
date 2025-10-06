using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MiniERP.Data;
using MiniERP.ViewModels;

namespace MiniERP.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly IProductService _productService;
        private readonly IEmployeeService _employeeService;
        private readonly ICustomerService _customerService;
        private readonly ISaleService _saleService;
        private readonly ISupplierService _supplierService;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            ApplicationDbContext context,
            IProductService productService,
            IEmployeeService employeeService,
            ICustomerService customerService,
            ISaleService saleService,
            ISupplierService supplierService,
            ILogger<DashboardService> logger)
        {
            _context = context;
            _productService = productService;
            _employeeService = employeeService;
            _customerService = customerService;
            _saleService = saleService;
            _supplierService = supplierService;
            _logger = logger;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var today = DateTime.UtcNow.Date;

            var vm = new DashboardViewModel
            {
                TotalProducts = await _productService.GetProductCountAsync(),
                TotalEmployees = await _employeeService.GetEmployeeCountAsync(),
                TotalCustomers = await _customerService.GetCustomerCountAsync(),
                TotalSuppliers = await _supplierService.GetSupplierCountAsync(),
                TodaySales = await _saleService.GetTodaySalesCountAsync(),
                TodayRevenue = await _saleService.GetTodayRevenueAsync(),
                LowStockProducts = await _productService.GetLowStockProductsAsync(),
                EmployeesPresentToday = await _context.Attendances.CountAsync(a => a.CheckIn.Date == today)
            };
            return vm;
        }

        public async Task<SalesReportViewModel> GetSalesReportAsync(DateTime? startDate, DateTime? endDate)
        {
            var from = startDate?.Date ?? DateTime.UtcNow.Date.AddDays(-30);
            var to = endDate?.Date ?? DateTime.UtcNow.Date;

            var sales = await _context.Sales
                .AsNoTracking()
                .Where(s => s.SaleDate.Date >= from && s.SaleDate.Date <= to)
                .ToListAsync();

            return new SalesReportViewModel
            {
                StartDate = from,
                EndDate = to,
                TotalSales = sales.Count,
                TotalRevenue = sales.Sum(s => s.FinalAmount)
            };
        }

        public async Task<InventoryReportViewModel> GetInventoryReportAsync()
        {
            var products = await _productService.GetAllProductsAsync();
            var lowStockProducts = await _productService.GetLowStockProductsAsync();

            return new InventoryReportViewModel
            {
                Products = products,
                LowStockProducts = lowStockProducts,
                TotalProducts = products.Count,
                TotalValue = products.Sum(p => p.Price * p.StockQuantity)
            };
        }
    }
}
