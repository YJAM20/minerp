using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniERP.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserRolesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserRolesController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            var model = new List<UserRolesViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add(new UserRolesViewModel
                {
                    UserId = user.Id,
                    Username = user.UserName,
                    Roles = roles.ToList()
                });
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Manage(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var vm = new ManageUserRolesViewModel
            {
                UserId = user.Id,
                Username = user.UserName,
                AvailableRoles = _roleManager.Roles.Select(r => r.Name!).ToList(),
                CurrentRoles = (await _userManager.GetRolesAsync(user)).ToList()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRoles(string userId, List<string> selectedRoles)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var current = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, current);
            if (selectedRoles?.Count > 0)
                await _userManager.AddToRolesAsync(user, selectedRoles);

            TempData["Success"] = "Roles updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }

    public class UserRolesViewModel
    {
        public string UserId { get; set; } = default!;
        public string Username { get; set; } = default!;
        public List<string> Roles { get; set; } = new();
    }

    public class ManageUserRolesViewModel
    {
        public string UserId { get; set; } = default!;
        public string Username { get; set; } = default!;
        public List<string> AvailableRoles { get; set; } = new();
        public List<string> CurrentRoles { get; set; } = new();
    }
}
