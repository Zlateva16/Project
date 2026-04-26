using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =================== Начална страница ===================
        public async Task<IActionResult> Index()
        {
            ViewBag.UsersCount = await _userManager.Users.CountAsync();
            ViewBag.EquipmentCount = await _context.Equipments.CountAsync();
            ViewBag.RequestsCount = await _context.UsageRequests.CountAsync();
            ViewBag.PendingRequests = await _context.UsageRequests
                .CountAsync(r => r.Status == "В изчакване");

            return View();
        }

        // =================== Потребители ===================
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        public IActionResult CreateUser() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(ApplicationUser model, string role, string password)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, role);
            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> EditUser(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(ApplicationUser model, string role)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.UserName = model.UserName;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            // Премахваме всички роли и добавяме новата
            var roles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, roles);
            await _userManager.AddToRoleAsync(user, role);

            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin")) return Forbid();

            await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Users));
        }

        // =================== Оборудване ===================
        public async Task<IActionResult> Equipment()
        {
            var equipments = await _context.Equipments.ToListAsync();
            return View(equipments);
        }

        public IActionResult CreateEquipment() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEquipment(Equipment equipment)
        {
            if (!ModelState.IsValid) return View(equipment);

            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Equipment));
        }

        public async Task<IActionResult> EditEquipment(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment == null) return NotFound();
            return View(equipment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEquipment(Equipment equipment)
        {
            if (!ModelState.IsValid) return View(equipment);

            _context.Equipments.Update(equipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Equipment));
        }

        public async Task<IActionResult> DeleteEquipment(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment == null) return NotFound();

            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Equipment));
        }

        // =================== Заявки ===================
        public async Task<IActionResult> Requests()
        {
            var requests = await _context.UsageRequests
                .Include(r => r.RentalRequestItems)
                    .ThenInclude(i => i.Equipment)
                .ToListAsync();

            var requestViewModels = new List<RequestViewModel>();
            foreach (var r in requests)
            {
                var user = await _userManager.FindByIdAsync(r.UserId);
                requestViewModels.Add(new RequestViewModel
                {
                    Id = r.Id,
                    UserName = user?.UserName ?? "Unknown",
                    Status = r.Status,
                    Comment = r.Comment,
                    RentalItems = r.RentalRequestItems.ToList()
                });
            }

            return View(requestViewModels);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            var request = await _context.UsageRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Requests));
        }
    }

    // =================== ViewModel за заявки ===================
    public class RequestViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public List<RentalRequestItem> RentalItems { get; set; } = new List<RentalRequestItem>();
    }
}