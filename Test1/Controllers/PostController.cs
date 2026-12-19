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
using Test1.Enums;

namespace Test1.Controllers
{
    [Authorize] 
    public class PostController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public PostController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var post = await _context.Posts
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);

            if (!post.DisplayTo.HasFlag(currentUser.UserType))
            {
                return NotFound();
            }

            bool canViewComments = post.IsCommentPublicallyVisible ||
                                   post.UserId == currentUser.Id ||
                                   currentUser.UserType == UserTypeEnum.Specialist;

            if (canViewComments)
            {
                post.Comments = await _context.Comments
                                    .Where(c => c.PostId == post.Id)
                                    .Include(c => c.User) 
                                    .ToListAsync();
            }
            else
            {
                post.Comments = new List<Comment>();
            }

            return View(post);
        }

        public IActionResult Create()
        {
            var model = new Post();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Post post)
        {
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                post.UserId = currentUser.Id; 

                _context.Add(post);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(post);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (post.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Post post)
        {
            if (id != post.Id) return NotFound();

            var postToUpdate = await _context.Posts.FindAsync(id);
            if (postToUpdate == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (postToUpdate.UserId != currentUserId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                postToUpdate.Text = post.Text;
                postToUpdate.DisplayTo = post.DisplayTo;
                postToUpdate.IsCommentPublicallyVisible = post.IsCommentPublicallyVisible;
                postToUpdate.IsAnonymous = post.IsAnonymous;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostExists(post.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction("Index", "Home");

            }
            return View(post);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var post = await _context.Posts.FirstOrDefaultAsync(m => m.Id == id);
            if (post == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (post.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (post.UserId != currentUserId)
            {
                return Forbid();
            }

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");

        }

        private bool PostExists(Guid id)
        {
            return _context.Posts.Any(e => e.Id == id);
        }
    }
}