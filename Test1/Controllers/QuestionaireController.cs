using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Entities;

namespace Test1.Controllers
{
    [Authorize]
    public class QuestionaireController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public QuestionaireController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Questionaire
        public async Task<IActionResult> Index()
        {
            var questionaires = await _context.Questionaires.Include(q => q.User).ToListAsync();
            return View(questionaires);
        }

        // GET: Questionaire/MyQuestionaires
        public async Task<IActionResult> MyQuestionaires()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userQuestionaires = await _context.Questionaires
                                                .Where(q => q.UserId == currentUserId)
                                                .OrderByDescending(q => q.Id)
                                                .ToListAsync();
            return View(userQuestionaires);
        }


        // GET: Questionaire/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var currentuserid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var questionaire = await _context.Questionaires
                .Include(q => q.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (questionaire == null || questionaire.UserId!=currentuserid)
            {
                return NotFound();
            }

            return View(questionaire);
        }

        // GET: Questionaire/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Questionaire/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Questionaire questionaire)
        {
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                questionaire.UserId = currentUser.Id;
                _context.Add(questionaire);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MyQuestionaires));
            }
            return View(questionaire);
        }

        // GET: Questionaire/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questionaire = await _context.Questionaires.FindAsync(id);
            if (questionaire == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (questionaire.UserId != currentUserId)
            {
                return Forbid();
            }
            return View(questionaire);
        }

        // POST: Questionaire/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Questionaire questionaire)
        {
            if (id != questionaire.Id)
            {
                return NotFound();
            }

            var questionaireToUpdate = await _context.Questionaires.FindAsync(id);
            if (questionaireToUpdate == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (questionaireToUpdate.UserId != currentUserId)
            {
                return Forbid();
            }
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                try
                {
                    questionaireToUpdate.Question = questionaire.Question;
                    questionaireToUpdate.Answer = questionaire.Answer;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuestionaireExists(questionaire.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(MyQuestionaires));
            }
            return View(questionaire);
        }

        // GET: Questionaire/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var questionaire = await _context.Questionaires
                .Include(q => q.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (questionaire == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (questionaire.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(questionaire);
        }

        // POST: Questionaire/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var questionaire = await _context.Questionaires.FindAsync(id);
            if (questionaire == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (questionaire.UserId != currentUserId)
            {
                return Forbid();
            }

            _context.Questionaires.Remove(questionaire);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyQuestionaires));
        }

        private bool QuestionaireExists(Guid id)
        {
            return _context.Questionaires.Any(e => e.Id == id);
        }
    }
}