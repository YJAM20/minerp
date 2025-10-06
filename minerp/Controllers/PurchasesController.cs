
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
    public class PurchasesController : Controller
    {
        private readonly IPurchaseService _purchaseService;
        private readonly ApplicationDbContext _context;

        public PurchasesController(IPurchaseService purchaseService, ApplicationDbContext context)
        {
            _purchaseService = purchaseService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
            => View(await _purchaseService.GetAllPurchasesAsync());

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var p = await _purchaseService.GetPurchaseByIdAsync(id.Value);
            return p == null ? NotFound() : View(p);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateViewData();
            return View(new PurchaseCreateViewModel
            {
                PurchaseDate = DateTime.Now,
                Items = new List<PurchaseItemViewModel> { new() }
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseCreateViewModel model)
        {
            if (!ModelState.IsValid || !model.Items.Any())
            {
                await PopulateViewData();
                return View(model);
            }

            var employeeId = await GetCurrentEmployeeId();

            var purchase = new Purchase
            {
                SupplierId = model.SupplierId,
                EmployeeId = employeeId,
                PurchaseDate = model.PurchaseDate,
                Notes = model.Notes,
                PurchaseItems = new List<PurchaseItem>()
            };

            foreach (var item in model.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                {
                    ModelState.AddModelError("", "Product not found");
                    await PopulateViewData();
                    return View(model);
                }

                var lineTotal = (item.UnitPrice * item.Quantity) - item.Discount;

                purchase.PurchaseItems.Add(new PurchaseItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Discount = item.Discount,
                    LineTotal = lineTotal
                });

                product.StockQuantity += item.Quantity;
                _context.Products.Update(product);

                purchase.TotalAmount += lineTotal;
            }

            purchase.FinalAmount = purchase.TotalAmount;

            if (!await _purchaseService.CreatePurchaseAsync(purchase))
            {
                ModelState.AddModelError("", "Failed to create purchase.");
                await PopulateViewData();
                return View(model);
            }

            TempData["Success"] = "Created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(PurchaseCreateViewModel model)
        {
            model.Items.Add(new PurchaseItemViewModel());
            await PopulateViewData();
            return PartialView("_PurchaseItemEditor", model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(PurchaseCreateViewModel model, int index)
        {
            if (model.Items.Count > 1) model.Items.RemoveAt(index);
            await PopulateViewData();
            return PartialView("_PurchaseItemEditor", model);
        }

        private async Task PopulateViewData()
        {
            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "CompanyName");
            ViewBag.Products = new SelectList(await _context.Products.ToListAsync(), "Id", "Name");
            ViewBag.Employees = new SelectList(await _context.Employees.Where(e => e.IsActive).ToListAsync(), "Id", "FullName");
        }

        private async Task<int?> GetCurrentEmployeeId()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
            return user?.EmployeeId;
        }
    }
}
