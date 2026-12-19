using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Entities;

namespace Test1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _context.UserTypeRequests
                                         .Include(r => r.User) 
                                         .OrderBy(r => r.RequestDate)
                                         .ToListAsync();
            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(Guid id)
        {
            var request = await _context.UserTypeRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User associated with this request was not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!user.UserType.HasFlag(request.RequestedType))
            {
                user.UserType |= request.RequestedType;

                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    TempData["ErrorMessage"] = "Failed to update user type.";
                    return RedirectToAction(nameof(Index));
                }
            }

            _context.UserTypeRequests.Remove(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "User type request approved successfully.";

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(Guid id)
        {
            var request = await _context.UserTypeRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            _context.UserTypeRequests.Remove(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "User type request rejected successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}