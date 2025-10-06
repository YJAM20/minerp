using MiniERP.Models;

namespace MiniERP.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalSuppliers { get; set; }

        public int TodaySales { get; set; }
        public decimal TodayRevenue { get; set; }

        public int EmployeesPresentToday { get; set; }

        public List<Product> LowStockProducts { get; set; } = new();
    }
}
