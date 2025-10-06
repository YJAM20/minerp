using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;

namespace MiniERP.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ReportsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Sales(DateTime? startDate, DateTime? endDate)
        {
            var q = _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Employee)
                .Include(s => s.SaleItems).ThenInclude(i => i.Product)
                .AsQueryable();

            if (startDate.HasValue) q = q.Where(s => s.SaleDate >= startDate.Value);
            if (endDate.HasValue) q = q.Where(s => s.SaleDate <= endDate.Value);

            var sales = await q.ToListAsync();

            var model = new SalesReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                Sales = sales,
                TotalAmount = sales.Sum(s => s.FinalAmount),
                TotalSales = sales.Count
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Purchases(DateTime? startDate, DateTime? endDate)
        {
            var q = _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.Employee)
                .Include(p => p.PurchaseItems).ThenInclude(i => i.Product)
                .AsQueryable();

            if (startDate.HasValue) q = q.Where(p => p.PurchaseDate >= startDate.Value);
            if (endDate.HasValue) q = q.Where(p => p.PurchaseDate <= endDate.Value);

            var list = await q.ToListAsync();

            var model = new PurchasesReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                Purchases = list,
                TotalAmount = list.Sum(p => p.FinalAmount),
                TotalPurchases = list.Count
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Inventory()
        {
            var products = await _context.Products.OrderBy(p => p.StockQuantity).ToListAsync();
            var low = products.Where(p => p.StockQuantity <= p.MinimumStockLevel).ToList();

            var model = new InventoryReportViewModel
            {
                Products = products,
                LowStockProducts = low,
                TotalProducts = products.Count,
                TotalValue = products.Sum(p => p.Price * p.StockQuantity)
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ProfitLoss(DateTime? startDate, DateTime? endDate)
        {
            var sQ = _context.Sales.AsQueryable();
            var pQ = _context.Purchases.AsQueryable();

            if (startDate.HasValue)
            {
                sQ = sQ.Where(s => s.SaleDate >= startDate.Value);
                pQ = pQ.Where(p => p.PurchaseDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                sQ = sQ.Where(s => s.SaleDate <= endDate.Value);
                pQ = pQ.Where(p => p.PurchaseDate <= endDate.Value);
            }

            var totalSales = await sQ.SumAsync(s => s.FinalAmount);
            var totalPurchases = await pQ.SumAsync(p => p.FinalAmount);

            var model = new ProfitLossReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalSales = totalSales,
                TotalPurchases = totalPurchases,
                ProfitLoss = totalSales - totalPurchases
            };
            return View(model);
        }
    }

    // ==== Report VMs (ضمن نفس الملف لو حاب) ====
    public class SalesReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<Sale> Sales { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int TotalSales { get; set; }
    }

    public class PurchasesReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<Purchase> Purchases { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int TotalPurchases { get; set; }
    }

    public class InventoryReportViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
        public int TotalProducts { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class ProfitLossReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal ProfitLoss { get; set; }
    }
}
