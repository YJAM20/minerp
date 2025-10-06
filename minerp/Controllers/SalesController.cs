using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;
using MiniERP.Services;
using MiniERP.ViewModels;

namespace MiniERP.Controllers
{
    [Authorize(Roles = "Admin,Manager,Employee")]
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly ApplicationDbContext _context;

        public SalesController(ISaleService saleService, ApplicationDbContext context)
        {
            _saleService = saleService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _saleService.GetAllSalesAsync());

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var sale = await _saleService.GetSaleByIdAsync(id.Value);
            return sale == null ? NotFound() : View(sale);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateViewData();
            return View(new SaleCreateViewModel
            {
                SaleDate = DateTime.Now,
                Items = new List<SaleItemViewModel> { new() }
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleCreateViewModel model)
        {
            if (!ModelState.IsValid || !model.Items.Any())
            {
                await PopulateViewData();
                return View(model);
            }

            var employeeId = await GetCurrentEmployeeId();

            var sale = new Sale
            {
                CustomerId = model.CustomerId,
                EmployeeId = employeeId,
                SaleDate = model.SaleDate,
                Notes = model.Notes,
                SaleItems = new List<SaleItem>()
            };

            foreach (var item in model.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    ModelState.AddModelError("", $"Insufficient stock for {product?.Name ?? ("#" + item.ProductId)}");
                    await PopulateViewData();
                    return View(model);
                }

                var lineTotal = (item.UnitPrice * item.Quantity) - item.Discount;
                sale.SaleItems.Add(new SaleItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Discount = item.Discount,
                    LineTotal = lineTotal
                });

                product.StockQuantity -= item.Quantity;
                _context.Products.Update(product);

                sale.TotalAmount += lineTotal;
            }

            sale.FinalAmount = sale.TotalAmount;

            if (!await _saleService.CreateSaleAsync(sale))
            {
                ModelState.AddModelError("", "Failed to create sale.");
                await PopulateViewData();
                return View(model);
            }

            TempData["Success"] = "Created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Invoice(int? id)
        {
            if (id is null) return NotFound();
            var sale = await _saleService.GetSaleByIdAsync(id.Value);
            return sale == null ? NotFound() : View(sale);
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(SaleCreateViewModel model)
        {
            model.Items.Add(new SaleItemViewModel());
            await PopulateViewData();
            return PartialView("_SaleItemEditor", model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(SaleCreateViewModel model, int index)
        {
            if (model.Items.Count > 1) model.Items.RemoveAt(index);
            await PopulateViewData();
            return PartialView("_SaleItemEditor", model);
        }

        [HttpGet]
        public async Task<JsonResult> GetProductPrice(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            return product == null
                ? Json(new { success = false })
                : Json(new { success = true, price = product.Price, stock = product.StockQuantity });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<FileResult> ExportToCsv()
        {
            var sales = await _saleService.GetAllSalesAsync();
            var report = new SalesReportService();
            var content = report.GenerateSalesReport(sales); // byte[]
            return File(content, "text/csv", "SalesReport.csv");
        }

        private async Task PopulateViewData()
        {
            ViewBag.Customers = new SelectList(await _context.Customers.ToListAsync(), "Id", "CompanyName");
            ViewBag.Products = new SelectList(await _context.Products.Where(p => p.StockQuantity > 0).ToListAsync(), "Id", "Name");
            ViewBag.Employees = new SelectList(await _context.Employees.Where(e => e.IsActive).ToListAsync(), "Id", "FullName");
        }

        private async Task<int?> GetCurrentEmployeeId()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
            return user?.EmployeeId;
        }
    }
}
