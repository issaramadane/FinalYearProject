using System.Diagnostics;
using FinalYearProject.Data;
using FinalYearProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalYearProject.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        // DASHBOARD
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Exhibition");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // GET: /Home/Profile - Shows Views/Home/Profile.cshtml
        // This is the "Edit My Profile" page
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var profile = await _context.CreatorProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                return View(new ProfileViewModel());
            }

            var model = new ProfileViewModel
            {
                FullName = profile.FullName,
                PhoneNumber = profile.PhoneNumber,
                StudioName = profile.StudioName,
                Tagline = profile.Tagline,
                MainCategory = profile.MainCategory,
                AvailabilityStatus = profile.AvailabilityStatus,
                PortfolioUrl = profile.PortfolioUrl,
                Biography = profile.Biography,
                ReceiveEmailAlerts = profile.ReceiveEmailAlerts,
                ProfilePictureUrl = profile.ProfilePictureUrl
            };

            return View(model);
        }

        // POST: /Home/Profile - Saves Views/Home/Profile.cshtml form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var profile = await _context.CreatorProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new CreatorProfile
                {
                    UserId = userId
                };
                _context.CreatorProfiles.Add(profile);
            }

            // Handle profile picture upload - ONLY if new file chosen
            if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "profiles");

                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(model.ProfilePicture.FileName).ToLower();

                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfilePicture.CopyToAsync(fileStream);
                }

                profile.ProfilePictureUrl = "/images/profiles/" + uniqueFileName;
            }
            else
            {
                // FIXED: Keep old picture if no new file uploaded
                // Before, if you saved without choosing a picture, the hidden field
                // was ignored and on a new profile it would stay null - this keeps it
                profile.ProfilePictureUrl = model.ProfilePictureUrl ?? profile.ProfilePictureUrl;
            }

            profile.FullName = model.FullName;
            profile.PhoneNumber = model.PhoneNumber;
            profile.StudioName = model.StudioName;
            profile.Tagline = model.Tagline;
            profile.MainCategory = model.MainCategory;
            profile.AvailabilityStatus = model.AvailabilityStatus;
            profile.PortfolioUrl = model.PortfolioUrl;
            profile.Biography = model.Biography;
            profile.ReceiveEmailAlerts = model.ReceiveEmailAlerts;

            await _context.SaveChangesAsync();

            TempData["StatusMessage"] = "Your profile has been saved successfully.";

            return RedirectToAction(nameof(Profile));
        }

        // Error
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}