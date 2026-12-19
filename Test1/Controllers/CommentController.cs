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
    public class CommentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("text,PostId")] Comment comment)
        {
            var post = await _context.Posts.FindAsync(comment.PostId);
            if (post == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            if (!post.DisplayTo.HasFlag(currentUser.UserType))
            {
                return Forbid();
            }

            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                comment.UserId = currentUser.Id;
                _context.Add(comment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Details", "Post", new { id = comment.PostId });
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var comment = await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (comment.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(comment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (comment.UserId != currentUserId)
            {
                return Forbid();
            }

            var postId = comment.PostId;
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Post", new { id = postId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(Guid id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var existingLike = await _context.UserCommentLikes
                .FirstOrDefaultAsync(ucl => ucl.CommentId == id && ucl.UserId == currentUser.Id);

            bool isLiked;

            if (existingLike != null)
            {
                _context.UserCommentLikes.Remove(existingLike);
                isLiked = false;
            }
            else
            {
                _context.UserCommentLikes.Add(new UserCommentLike { CommentId = id, UserId = currentUser.Id });
                isLiked = true;
            }

            await _context.SaveChangesAsync();

            var likeCount = await _context.UserCommentLikes.CountAsync(ucl => ucl.CommentId == id);

            return Json(new { success = true, likeCount, isLiked });
        }
    }
}