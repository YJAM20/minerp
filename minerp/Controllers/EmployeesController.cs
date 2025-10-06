using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniERP.Data;
using MiniERP.Models;
using MiniERP.Services;

namespace MiniERP.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ApplicationDbContext _context;

        public EmployeesController(IEmployeeService employeeService, ApplicationDbContext context)
        {
            _employeeService = employeeService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
            => View(await _employeeService.GetAllEmployeesAsync());

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var e = await _employeeService.GetEmployeeByIdAsync(id.Value);
            return e == null ? NotFound() : View(e);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Positions = new SelectList(new[] { "Manager", "Sales Associate", "Accountant", "HR", "IT Support" });
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Positions = new SelectList(new[] { "Manager", "Sales Associate", "Accountant", "HR", "IT Support" }, employee.Position);
                return View(employee);
            }

            if (!await _employeeService.CreateEmployeeAsync(employee))
            {
                ModelState.AddModelError("", "Error creating employee.");
                ViewBag.Positions = new SelectList(new[] { "Manager", "Sales Associate", "Accountant", "HR", "IT Support" }, employee.Position);
                return View(employee);
            }

            TempData["Success"] = "Created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var e = await _employeeService.GetEmployeeByIdAsync(id.Value);
            if (e == null) return NotFound();

            ViewBag.Positions = new SelectList(new[] { "Manager", "Sales Associate", "Accountant", "HR", "IT Support" }, e.Position);
            return View(e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Positions = new SelectList(new[] { "Manager", "Sales Associate", "Accountant", "HR", "IT Support" }, employee.Position);
                return View(employee);
            }

            if (!await _employeeService.UpdateEmployeeAsync(employee))
            {
                ModelState.AddModelError("", "Failed to update record.");
                ViewBag.Positions = new SelectList(new[] { "Manager", "Sales Associate", "Accountant", "HR", "IT Support" }, employee.Position);
                return View(employee);
            }

            TempData["Success"] = "Updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var e = await _employeeService.GetEmployeeByIdAsync(id.Value);
            return e == null ? NotFound() : View(e);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _employeeService.DeleteEmployeeAsync(id))
            {
                TempData["Error"] = "Delete failed!";
                var e = await _employeeService.GetEmployeeByIdAsync(id);
                return View("Delete", e);
            }
            TempData["Success"] = "Deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ===== Attendance (Admin,Manager,Employee) =====
        [Authorize(Roles = "Admin,Manager,Employee")]
        [HttpGet]
        public async Task<IActionResult> Attendance()
        {
            var employeeId = await GetCurrentEmployeeId();
            if (employeeId == null) return RedirectToAction("Error", "Home");

            var today = DateTime.Today;
            var attendance = await _context.Attendances
                .Where(a => a.EmployeeId == employeeId && a.CheckIn.Date == today)
                .FirstOrDefaultAsync();

            var model = new AttendanceViewModel
            {
                HasCheckedIn = attendance != null,
                HasCheckedOut = attendance?.CheckOut != null,
                CheckInTime = attendance?.CheckIn,
                CheckOutTime = attendance?.CheckOut
            };
            return View(model);
        }

        [Authorize(Roles = "Admin,Manager,Employee")]
        [HttpPost]
        public async Task<IActionResult> CheckIn()
        {
            var employeeId = await GetCurrentEmployeeId();
            if (employeeId == null) return Json(new { success = false, message = "Employee not found" });

            var today = DateTime.Today;
            var exists = await _context.Attendances
                .AnyAsync(a => a.EmployeeId == employeeId && a.CheckIn.Date == today);

            if (exists) return Json(new { success = false, message = "Already checked in today" });

            _context.Attendances.Add(new Attendance
            {
                EmployeeId = employeeId.Value,
                CheckIn = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Checked in successfully", time = DateTime.Now.ToString("HH:mm:ss") });
        }

        [Authorize(Roles = "Admin,Manager,Employee")]
        [HttpPost]
        public async Task<IActionResult> CheckOut()
        {
            var employeeId = await GetCurrentEmployeeId();
            if (employeeId == null) return Json(new { success = false, message = "Employee not found" });

            var today = DateTime.Today;
            var attendance = await _context.Attendances
                .Where(a => a.EmployeeId == employeeId && a.CheckIn.Date == today)
                .FirstOrDefaultAsync();

            if (attendance == null) return Json(new { success = false, message = "Please check in first" });
            if (attendance.CheckOut != null) return Json(new { success = false, message = "Already checked out today" });

            attendance.CheckOut = DateTime.Now;
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Checked out successfully", time = DateTime.Now.ToString("HH:mm:ss") });
        }

        private async Task<int?> GetCurrentEmployeeId()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
            return user?.EmployeeId;
        }
    }

    public class AttendanceViewModel
    {
        public bool HasCheckedIn { get; set; }
        public bool HasCheckedOut { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
    }
}
