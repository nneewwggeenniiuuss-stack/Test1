using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Entities;
using Test1.Models;

namespace Test1.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge();
            }

            var userPosts = await _context.Posts
                .Where(p => p.UserId == currentUser.Id)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User)
                   
                .Include(p => p.Comments)
                    .ThenInclude(c => c.UserCommentLikes)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            var questionnaireCount = await _context.Questionaires.CountAsync(a => a.UserId == currentUser.Id);
            var journalCount = await _context.Journals.CountAsync(a => a.UserId == currentUser.Id);
            var commentCount = await _context.Comments.CountAsync(c => c.UserId == currentUser.Id);

            var model = new ProfileViewModel
            {
                CurrentUser = currentUser,
                Posts = userPosts,
                QuestionnaireCount = questionnaireCount,
                JournalCount = journalCount,
                CommentCount = commentCount
            };

            return View(model);
        }

        public async Task<IActionResult> Posts(int page = 1)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge();
            }

            int pageSize = 50;
            var posts = await _context.Posts
                                     .Include(p => p.User)
                                        .ThenInclude(u => u.Questionaires)
                                     .Include(p => p.Comments)
                                        .ThenInclude(c => c.User)
                                     .Include(p => p.Comments)
                                        .ThenInclude(c => c.UserCommentLikes) 
                                     .Where(p => p.DisplayTo.HasFlag(currentUser.UserType))
                                     .OrderByDescending(p => p.Id)
                                     .Skip((page - 1) * pageSize)
                                     .Take(pageSize)
                                     .ToListAsync();

            ViewData["CurrentUserId"] = currentUser.Id;
            return View(posts);
        }
        public IActionResult Music()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}