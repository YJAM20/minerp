using MiniERP.Controllers;
using MiniERP.ViewModels;

namespace MiniERP.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
        Task<ViewModels.SalesReportViewModel> GetSalesReportAsync(DateTime? startDate, DateTime? endDate);
        Task<ViewModels.InventoryReportViewModel> GetInventoryReportAsync();
    }
}