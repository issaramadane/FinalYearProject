using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FinalYearProject.Data;
using FinalYearProject.Models;

namespace FinalYearProject.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Profile/Index?userId=xxx
        // READ-ONLY - nobody can edit another person's profile
        public async Task<IActionResult> Index(string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return NotFound();

            // Get CreatorProfile - FullName, Pic, Studio, Bio...
            var creator = await _context.CreatorProfiles
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            // Fallback if user never filled CreatorProfile
            string fallbackName = "User";
            if (creator == null)
            {
                var identityUser = await _userManager.FindByIdAsync(userId);
                if (identityUser == null)
                    return NotFound();

                fallbackName = identityUser.Email ?? identityUser.UserName ?? "User";
                if (fallbackName.Contains("@"))
                    fallbackName = fallbackName.Split('@')[0];
            }

            var currentUserId = _userManager.GetUserId(User);
            var isMyProfile = currentUserId == userId;

            // Published exhibitions only - drafts stay private
            var publishedExhibitions = await _context.Exhibitions
                .Where(e => e.UserId == userId && e.IsPublished)
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();

            var ids = publishedExhibitions.Select(e => e.Id).ToList();

            var totalLikes = await _context.ExhibitionLikes
                .Where(l => ids.Contains(l.ExhibitionId))
                .CountAsync();

            var totalComments = await _context.ExhibitionComments
                .Where(c => ids.Contains(c.ExhibitionId))
                .CountAsync();

            ViewBag.IsMyProfile = isMyProfile;
            ViewBag.FallbackName = fallbackName;
            ViewBag.PublishedExhibitions = publishedExhibitions;
            ViewBag.TotalExhibitions = publishedExhibitions.Count;
            ViewBag.TotalLikes = totalLikes;
            ViewBag.TotalComments = totalComments;

            return View(creator);
        }
    }
}