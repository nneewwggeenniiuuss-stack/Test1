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
    public class JournalController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public JournalController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyJournals()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userJournals = await _context.Journals
                                             .Where(j => j.UserId == currentUserId)
                                             .OrderByDescending(j => j.entrydate)
                                             .ToListAsync();
            return View(userJournals);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var journal = await _context.Journals
                .Include(j => j.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (journal == null || journal.UserId != currentUserId)
            {
                return NotFound();
            }

            return View(journal);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Journal journal)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var utcNow = DateTime.UtcNow; 

            try
            {
                var nepalZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kathmandu");

                var nepalTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, nepalZone);
                var startOfTodayInNepal = nepalTime.Date; 

                var startOfTodayUtc = TimeZoneInfo.ConvertTimeToUtc(startOfTodayInNepal, nepalZone);
                var endOfTodayUtc = startOfTodayUtc.AddDays(1);

                var hasJournalForToday = await _context.Journals
                    .AnyAsync(j => j.UserId == currentUserId &&
                                   j.entrydate >= startOfTodayUtc &&
                                   j.entrydate < endOfTodayUtc);

                if (hasJournalForToday)
                {
                    ModelState.AddModelError(string.Empty, "You have already submitted a journal for today.");
                    return View(journal);
                }

                journal.entrydate = utcNow;
            }
            catch (TimeZoneNotFoundException)
            {
                ModelState.AddModelError(string.Empty, "Could not determine the correct timezone. Please contact support.");
                return View(journal);
            }

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                journal.UserId = currentUserId;
                _context.Add(journal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MyJournals));
            }
            return View(journal);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var journal = await _context.Journals.FindAsync(id);
            if (journal == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (journal.UserId != currentUserId)
            {
                return Forbid();
            }
            return View(journal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Journal journal)
        {
            if (id != journal.Id)
            {
                return NotFound();
            }

            var journalToUpdate = await _context.Journals.FindAsync(id);
            if (journalToUpdate == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (journalToUpdate.UserId != currentUserId)
            {
                return Forbid();
            }
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                try
                {
                    journalToUpdate.content = journal.content;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JournalExists(journal.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(MyJournals));
            }
            return View(journal);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var journal = await _context.Journals
                .Include(j => j.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (journal == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (journal.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(journal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var journal = await _context.Journals.FindAsync(id);
            if (journal == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (journal.UserId != currentUserId)
            {
                return Forbid();
            }

            _context.Journals.Remove(journal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyJournals));
        }

        private bool JournalExists(Guid id)
        {
            return _context.Journals.Any(e => e.Id == id);
        }
    }
}