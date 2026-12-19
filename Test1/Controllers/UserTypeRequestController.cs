using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Entities;
using Test1.Enums;
using Test1.Models; 

namespace Test1.Controllers
{
    [Authorize] 
    public class UserTypeRequestController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UserTypeRequestController(AppDbContext context, UserManager<AppUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> MyRequests()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var requests = await _context.UserTypeRequests
                                         .Where(r => r.UserId == currentUserId)
                                         .OrderByDescending(r => r.RequestDate)
                                         .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var request = await _context.UserTypeRequests.FirstOrDefaultAsync(r => r.Id == id);
            if (request == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (request.UserId != currentUserId)
            {
                return Forbid(); 
            }

            return View(request);
        }

        public IActionResult Create()
        {
            var roleOptions = Enum.GetValues(typeof(UserTypeEnum))
                                  .Cast<UserTypeEnum>()
                                  .Where(e => e != UserTypeEnum.User)
                                  .Select(e => new SelectListItem
                                  {
                                      Text = e.ToString(),
                                      Value = e.ToString() 
                                  }).ToList();

            ViewBag.RoleOptions = roleOptions;

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserTypeRequestCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                string uniqueFileName = null;

                if (model.SupportingDocument != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "user_documents");
                    Directory.CreateDirectory(uploadsFolder);

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.SupportingDocument.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.SupportingDocument.CopyToAsync(fileStream);
                    }
                }

                var userTypeRequest = new UserTypeRequest
                {
                    RequestedType = model.RequestedType,
                    Description = model.Description,
                    UserId = currentUser.Id,
                    RequestDate = DateTime.UtcNow,
                    SupportingDocumentPath = uniqueFileName != null ? Path.Combine("user_documents", uniqueFileName) : null
                };

                _context.Add(userTypeRequest);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(MyRequests));
            }

            var roleOptions = Enum.GetValues(typeof(UserTypeEnum))
                                  .Cast<UserTypeEnum>()
                                  .Where(e => e != UserTypeEnum.User)
                                  .Select(e => new SelectListItem
                                  {
                                      Text = e.ToString(),
                                      Value = e.ToString()
                                  }).ToList();
            ViewBag.RoleOptions = roleOptions;

            return View(model);
        }
    }
}