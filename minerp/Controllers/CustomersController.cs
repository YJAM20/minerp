using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Models;
using MiniERP.Services;

namespace MiniERP.Controllers
{
    [Authorize(Roles = "Admin,Manager,Employee")]
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;
        public CustomersController(ICustomerService customerService) => _customerService = customerService;

        [HttpGet]
        public async Task<IActionResult> Index()
            => View(await _customerService.GetAllCustomersAsync());

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var c = await _customerService.GetCustomerByIdAsync(id.Value);
            return c == null ? NotFound() : View(c);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet] public IActionResult Create() => View();

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);
            if (!await _customerService.CreateCustomerAsync(customer))
            {
                ModelState.AddModelError("", "Error creating customer.");
                return View(customer);
            }
            TempData["Success"] = "Created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var c = await _customerService.GetCustomerByIdAsync(id.Value);
            return c == null ? NotFound() : View(c);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id) return NotFound();
            if (!ModelState.IsValid) return View(customer);

            if (!await _customerService.UpdateCustomerAsync(customer))
            {
                ModelState.AddModelError("", "Failed to update record.");
                return View(customer);
            }
            TempData["Success"] = "Updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var c = await _customerService.GetCustomerByIdAsync(id.Value);
            return c == null ? NotFound() : View(c);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _customerService.DeleteCustomerAsync(id))
            {
                TempData["Error"] = "Delete failed!";
                var c = await _customerService.GetCustomerByIdAsync(id);
                return View("Delete", c);
            }
            TempData["Success"] = "Deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
