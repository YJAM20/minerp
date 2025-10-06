using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Services;
using MiniERP.ViewModels;

namespace MiniERP.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IEmployeeService _employeeService;
        private readonly ICustomerService _customerService;
        private readonly ISupplierService _supplierService;
        private readonly ISaleService _saleService;
        private readonly IAttendanceService _attendanceService;

        public HomeController(
            IProductService productService,
            IEmployeeService employeeService,
            ICustomerService customerService,
            ISupplierService supplierService,
            ISaleService saleService,
            IAttendanceService attendanceService)
        {
            _productService = productService;
            _employeeService = employeeService;
            _customerService = customerService;
            _supplierService = supplierService;
            _saleService = saleService;
            _attendanceService = attendanceService;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index() => View();

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var model = new DashboardViewModel
            {
                TotalProducts = await _productService.GetProductCountAsync(),
                TotalEmployees = await _employeeService.GetEmployeeCountAsync(),
                TotalCustomers = await _customerService.GetCustomerCountAsync(),
                TotalSuppliers = await _supplierService.GetSupplierCountAsync(),
                TodaySales = await _saleService.GetTodaySalesCountAsync(),
                TodayRevenue = await _saleService.GetTodayRevenueAsync(),
                LowStockProducts = await _productService.GetLowStockProductsAsync(),
                EmployeesPresentToday = await _attendanceService.GetEmployeesPresentTodayCountAsync()
            };
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult AccessDenied() => View();
    }
}
