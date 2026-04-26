using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    [Authorize(Roles = "User")]
    public class UsageRequestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsageRequestController(ApplicationDbContext context,
                                      UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

       
        public async Task<IActionResult> MyRequests()
        {
            var userId = _userManager.GetUserId(User);

            var requests = await _context.UsageRequests
                .Include(r => r.RentalRequestItems)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return View(requests);
        }

       
        public async Task<IActionResult> Create()
        {
            ViewBag.Equipment = await _context.Equipments.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int[] equipmentIds, int[] quantities, string comment)
        {
            var userId = _userManager.GetUserId(User);

            var request = new UsageRequest
            {
                UserId = userId,
                Comment = comment,
                Status = "В изчакване"
            };

            _context.UsageRequests.Add(request);
            await _context.SaveChangesAsync();

            for (int i = 0; i < equipmentIds.Length; i++)
            {
                _context.RentalRequestItems.Add(new RentalRequestItem
                {
                    UsageRequestId = request.Id,
                    EquipmentId = equipmentIds[i],
                    RequestedQuantity = quantities[i]
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests));
        }

       
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var request = await _context.UsageRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (request == null)
                return NotFound();

            if (request.Status != "В изчакване")
                return Forbid();

            _context.Remove(request);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests));
        }
    }
}