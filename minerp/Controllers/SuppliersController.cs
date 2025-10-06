using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Models;
using MiniERP.Services;

namespace MiniERP.Controllers
{
    [Authorize(Roles = "Admin,Manager,Employee")]
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;
        public SuppliersController(ISupplierService supplierService) => _supplierService = supplierService;

        [HttpGet]
        public async Task<IActionResult> Index()
            => View(await _supplierService.GetAllSuppliersAsync());

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var s = await _supplierService.GetSupplierByIdAsync(id.Value);
            return s == null ? NotFound() : View(s);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet] public IActionResult Create() => View();

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier supplier)
        {
            if (!ModelState.IsValid) return View(supplier);
            if (!await _supplierService.CreateSupplierAsync(supplier))
            {
                ModelState.AddModelError("", "Error creating supplier.");
                return View(supplier);
            }
            TempData["Success"] = "Created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var s = await _supplierService.GetSupplierByIdAsync(id.Value);
            return s == null ? NotFound() : View(s);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Supplier supplier)
        {
            if (id != supplier.Id) return NotFound();
            if (!ModelState.IsValid) return View(supplier);

            if (!await _supplierService.UpdateSupplierAsync(supplier))
            {
                ModelState.AddModelError("", "Failed to update record.");
                return View(supplier);
            }
            TempData["Success"] = "Updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var s = await _supplierService.GetSupplierByIdAsync(id.Value);
            return s == null ? NotFound() : View(s);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _supplierService.DeleteSupplierAsync(id))
            {
                TempData["Error"] = "Delete failed!";
                var s = await _supplierService.GetSupplierByIdAsync(id);
                return View("Delete", s);
            }
            TempData["Success"] = "Deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
