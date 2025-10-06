using System.Text;
using MiniERP.Models;

namespace MiniERP.Services
{
    public class SalesReportService
    {
        public byte[] GenerateSalesReport(List<Sale> sales)
        {
            var sb = new StringBuilder();
            sb.AppendLine("SaleId,Date,Customer,Employee,Total,Final");

            foreach (var s in sales.OrderBy(x => x.SaleDate))
            {
                var customer = s.Customer?.CompanyName?.Replace(',', ' ') ?? "";
                var employee = s.Employee?.FullName?.Replace(',', ' ') ?? "";
                sb.AppendLine($"{s.Id},{s.SaleDate:yyyy-MM-dd HH:mm},{customer},{employee},{s.TotalAmount},{s.FinalAmount}");
            }
            return Encoding.UTF8.GetBytes(sb.ToString());
        }
    }
}
