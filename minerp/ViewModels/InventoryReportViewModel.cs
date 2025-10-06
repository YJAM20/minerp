using MiniERP.Models;

namespace MiniERP.ViewModels
{
    public class InventoryReportViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
        public int TotalProducts { get; set; }
        public decimal TotalValue { get; set; }
    }
}
