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
    public class TrackingController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TrackingController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> History()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var logs = await _context.DailyLogs
                                     .Where(d => d.UserId == currentUserId)
                                     .OrderByDescending(d => d.LogDate)
                                     .ToListAsync();
            return View(logs);
        }

        public async Task<IActionResult> LogDay(DateTime? date)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            DateTime targetDate;
            try
            {
                var nepalZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kathmandu");
                targetDate = date.HasValue ? date.Value.Date : TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalZone).Date;
            }
            catch (TimeZoneNotFoundException)
            {
                targetDate = date.HasValue ? date.Value.Date : DateTime.UtcNow.Date;
                TempData["ErrorMessage"] = "Could not determine timezone, using UTC.";
            }

            var targetDateUtc = DateTime.SpecifyKind(targetDate, DateTimeKind.Utc);

            var existingLog = await _context.DailyLogs
                .FirstOrDefaultAsync(d => d.UserId == currentUserId && d.LogDate == targetDateUtc);

            if (existingLog == null)
            {
                return View(new DailyLog { LogDate = targetDate });
            }

            return View(existingLog);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogDay(DailyLog logModel)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var localDate = logModel.LogDate.Date;

            logModel.LogDate = DateTime.SpecifyKind(localDate, DateTimeKind.Utc);

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                var existingLog = await _context.DailyLogs.AsNoTracking()
                    .FirstOrDefaultAsync(d => d.UserId == currentUserId && d.LogDate == logModel.LogDate);

                logModel.UserId = currentUserId;

                if (existingLog != null)
                {
                    logModel.Id = existingLog.Id;
                    _context.Update(logModel);
                    TempData["SuccessMessage"] = "Your log for " + logModel.LogDate.ToShortDateString() + " has been updated!";
                }
                else
                {
                    _context.Add(logModel);
                    TempData["SuccessMessage"] = "Your log for " + logModel.LogDate.ToShortDateString() + " has been saved!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(History));
            }

            logModel.LogDate = TimeZoneInfo.ConvertTimeFromUtc(logModel.LogDate, TimeZoneInfo.FindSystemTimeZoneById("Asia/Kathmandu"));
            return View(logModel);
        }
    }
}