using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Entities;

namespace Test1.Controllers
{
    [Authorize]
    public class DailyGoalsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly TimeZoneInfo _nepalZone;

        public DailyGoalsController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
            try
            {
                _nepalZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kathmandu");
            }
            catch (TimeZoneNotFoundException)
            {
                _nepalZone = null;
            }
        }

        public async Task<IActionResult> MyGoals()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userGoals = await _context.DailyGoals
                                          .Where(g => g.UserId == currentUserId)
                                          .OrderBy(g => g.Goal)
                                          .ToListAsync();
            return View(userGoals);
        }

        public async Task<IActionResult> MyGoalsJson()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userGoals = await _context.DailyGoals
                                          .Where(g => g.UserId == currentUserId)
                                          .OrderBy(g => g.Goal)
                                          .ToListAsync();

            var goalsInNepalTime = userGoals.Select(g => new {
                g.Id,
                g.Goal,
                g.UserId,
                LastCompletedDate = g.LastCompletedDate.HasValue && _nepalZone != null
                    ? TimeZoneInfo.ConvertTimeFromUtc(g.LastCompletedDate.Value, _nepalZone)
                    : (DateTime?)null
            });


            return Json(goalsInNepalTime);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DailyGoals dailyGoal)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                dailyGoal.UserId = currentUserId;

                dailyGoal.LastCompletedDate = null;

                _context.Add(dailyGoal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MyGoals));
            }
            return View(dailyGoal);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dailyGoal = await _context.DailyGoals.FindAsync(id);
            if (dailyGoal == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (dailyGoal.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(dailyGoal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DailyGoals dailyGoal)
        {
            if (id != dailyGoal.Id)
            {
                return NotFound();
            }

            var goalToUpdate = await _context.DailyGoals.FindAsync(id);
            if (goalToUpdate == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (goalToUpdate.UserId != currentUserId)
            {
                return Forbid();
            }
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                try
                {
                    goalToUpdate.Goal = dailyGoal.Goal;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DailyGoalExists(dailyGoal.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(MyGoals));
            }
            return View(dailyGoal);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dailyGoal = await _context.DailyGoals
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dailyGoal == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (dailyGoal.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(dailyGoal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dailyGoal = await _context.DailyGoals.FindAsync(id);
            if (dailyGoal == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (dailyGoal.UserId != currentUserId)
            {
                return Forbid();
            }

            _context.DailyGoals.Remove(dailyGoal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyGoals));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteForToday(int id)
        {
            if (_nepalZone == null)
            {
                TempData["ErrorMessage"] = "Could not update goal status due to a server timezone configuration issue.";
                return RedirectToAction(nameof(MyGoals));
            }

            var goal = await _context.DailyGoals.FindAsync(id);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (goal == null || goal.UserId != currentUserId)
            {
                return NotFound();
            }

            var todayInNepal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _nepalZone).Date;

            DateTime? lastCompletedDateInNepal = null;
            if (goal.LastCompletedDate.HasValue)
            {
                lastCompletedDateInNepal = TimeZoneInfo.ConvertTimeFromUtc(goal.LastCompletedDate.Value, _nepalZone).Date;
            }

            if (!lastCompletedDateInNepal.HasValue || lastCompletedDateInNepal.Value != todayInNepal)
            {
                goal.LastCompletedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            var lastCompletedForDisplay = TimeZoneInfo.ConvertTimeFromUtc(goal.LastCompletedDate.Value, _nepalZone);

            return Json(new { lastCompletedDate = lastCompletedForDisplay });
        }


        private bool DailyGoalExists(int id)
        {
            return _context.DailyGoals.Any(e => e.Id == id);
        }
    }
}