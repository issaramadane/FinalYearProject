using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FinalYearProject.Models;
using FinalYearProject.Data;

namespace FinalYearProject.Controllers
{
    [Authorize]
    public class ExhibitionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ExhibitionController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var exhibitions = await _context.Exhibitions
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Id)
                .ToListAsync();
            return View(exhibitions);
        }

        public async Task<IActionResult> Explore()
        {
            var userId = _userManager.GetUserId(User);
            var published = await _context.Exhibitions
                .Where(e => e.IsPublished)
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();
            var ids = published.Select(e => e.Id).ToList();

            ViewBag.LikeCounts = await _context.ExhibitionLikes
                .Where(l => ids.Contains(l.ExhibitionId))
                .GroupBy(l => l.ExhibitionId)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

            ViewBag.MyLikes = await _context.ExhibitionLikes
                .Where(l => ids.Contains(l.ExhibitionId) && l.UserId == userId)
                .Select(l => l.ExhibitionId)
                .ToListAsync();

            var comments = await _context.ExhibitionComments
                .Where(c => ids.Contains(c.ExhibitionId))
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
            ViewBag.Comments = comments;

            var ownerIds = published.Select(e => e.UserId).Distinct().ToList();
            var commenterIds = comments.Select(c => c.UserId).Distinct().ToList();
            var allUserIds = ownerIds.Union(commenterIds).Distinct().ToList();

            var profiles = await _context.CreatorProfiles
                .Where(p => allUserIds.Contains(p.UserId))
                .ToListAsync();
            ViewBag.CreatorProfiles = profiles.ToDictionary(p => p.UserId, p => p);

            return View(published);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exhibition exhibition, IFormFile? imageFile)
        {
            if (exhibition.EndDate <= exhibition.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after start date.");
            if (!ModelState.IsValid) return View(exhibition);

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            exhibition.UserId = userId;
            exhibition.IsPublished = false;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadResult = await SaveImageAsync(imageFile);
                if (!uploadResult.Success)
                {
                    ModelState.AddModelError("ImageUrl", uploadResult.Error);
                    return View(exhibition);
                }
                exhibition.ImageUrl = uploadResult.Path;
            }

            _context.Exhibitions.Add(exhibition);
            await _context.SaveChangesAsync();

            _context.ExhibitionFloors.Add(new ExhibitionFloor
            {
                ExhibitionId = exhibition.Id,
                HallName = "Main Hall",
                Width = (decimal)exhibition.RoomWidth,
                Length = (decimal)exhibition.RoomLength
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (exhibition == null) return NotFound();
            return View(exhibition);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Exhibition exhibition, IFormFile? imageFile)
        {
            if (id != exhibition.Id) return NotFound();
            var userId = _userManager.GetUserId(User);
            var existing = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (existing == null) return NotFound();

            if (exhibition.EndDate <= exhibition.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after start date.");
            if (!ModelState.IsValid) return View(exhibition);

            existing.Name = exhibition.Name;
            existing.Location = exhibition.Location;
            existing.Description = exhibition.Description;
            existing.StartDate = exhibition.StartDate;
            existing.EndDate = exhibition.EndDate;
            existing.RoomLength = exhibition.RoomLength;
            existing.RoomWidth = exhibition.RoomWidth;
            existing.RoomHeight = exhibition.RoomHeight;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadResult = await SaveImageAsync(imageFile);
                if (!uploadResult.Success)
                {
                    ModelState.AddModelError("ImageUrl", uploadResult.Error);
                    return View(exhibition);
                }
                existing.ImageUrl = uploadResult.Path;
            }
            else if (!string.IsNullOrWhiteSpace(exhibition.ImageUrl) && exhibition.ImageUrl != existing.ImageUrl)
            {
                existing.ImageUrl = exhibition.ImageUrl;
            }

            await _context.SaveChangesAsync();

            var floor = await _context.ExhibitionFloors.FirstOrDefaultAsync(f => f.ExhibitionId == id);
            if (floor != null)
            {
                floor.Width = (decimal)exhibition.RoomWidth;
                floor.Length = (decimal)exhibition.RoomLength;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id);
            if (exhibition == null) return NotFound();
            return View(exhibition);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var userId = _userManager.GetUserId(User);
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (exhibition == null) return NotFound();
            exhibition.IsPublished = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unpublish(int id)
        {
            var userId = _userManager.GetUserId(User);
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (exhibition == null) return NotFound();
            exhibition.IsPublished = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> AllExpenses()
        {
            var userId = _userManager.GetUserId(User);
            var exhibitions = await _context.Exhibitions.Where(e => e.UserId == userId).OrderByDescending(e => e.StartDate).ToListAsync();
            var exhibitionIds = exhibitions.Select(e => e.Id).ToList();
            var floors = await _context.ExhibitionFloors.Include(f => f.Booths).Where(f => exhibitionIds.Contains(f.ExhibitionId)).ToListAsync();
            var allBooths = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).Where(b => b.ExhibitionFloor != null && exhibitionIds.Contains(b.ExhibitionFloor.ExhibitionId)).ToListAsync();

            double baseRate = 15, boothRate = 25, servicesRate = 3;
            var rows = new List<AllExpensesRowViewModel>();

            foreach (var ex in exhibitions)
            {
                var floor = floors.FirstOrDefault(f => f.ExhibitionId == ex.Id);
                var booths = allBooths.Where(b => b.ExhibitionFloor != null && b.ExhibitionFloor.ExhibitionId == ex.Id).ToList();
                double roomWidth = floor != null ? (double)floor.Width : ex.RoomWidth;
                double roomLength = floor != null ? (double)floor.Length : ex.RoomLength;
                double roomHeight = ex.RoomHeight;
                double roomArea = roomLength * roomWidth;
                double baseRent = roomArea * baseRate;
                double services = roomArea * servicesRate;
                double boothCost = booths.Sum(b => (double)(b.Width * b.Height) * boothRate);
                double total = baseRent + boothCost + services;

                rows.Add(new AllExpensesRowViewModel
                {
                    ExhibitionId = ex.Id,
                    ExhibitionName = ex.Name,
                    Location = ex.Location,
                    StartDate = ex.StartDate,
                    EndDate = ex.EndDate,
                    IsPublished = ex.IsPublished,
                    ImageUrl = ex.ImageUrl,
                    RoomLength = roomLength,
                    RoomWidth = roomWidth,
                    RoomHeight = roomHeight,
                    RoomArea = roomArea,
                    BoothCount = booths.Count,
                    BaseRent = baseRent,
                    BoothCost = boothCost,
                    Services = services,
                    Total = total
                });
            }

            // FIXED: Only Paid bookings count as expenses
            var myBookings = await _context.ExhibitionBoothBookings
                .Include(b => b.Booth).Include(b => b.Exhibition)
                .Where(b => b.UserId == userId && b.Status == "Booked" && b.PaymentStatus == "Paid")
                .OrderByDescending(b => b.CreatedAt).ToListAsync();

            ViewBag.MyBookings = myBookings;
            ViewBag.MyBookingCount = myBookings.Count;
            ViewBag.MyBookingTotal = myBookings.Sum(b => (double)(b.Booth?.Price ?? 0));

            return View(rows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLike(int exhibitionId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();
            var existing = await _context.ExhibitionLikes.FirstOrDefaultAsync(l => l.ExhibitionId == exhibitionId && l.UserId == userId);
            if (existing != null) _context.ExhibitionLikes.Remove(existing);
            else _context.ExhibitionLikes.Add(new ExhibitionLike { ExhibitionId = exhibitionId, UserId = userId, CreatedAt = DateTime.Now });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Explore));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int exhibitionId, string text)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();
            if (string.IsNullOrWhiteSpace(text)) return RedirectToAction(nameof(Explore));
            var creator = await _context.CreatorProfiles.FirstOrDefaultAsync(c => c.UserId == userId);
            var userName = creator?.FullName;
            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = User.Identity?.Name ?? "User";
                if (userName.Contains("@")) userName = userName.Split('@')[0];
            }
            _context.ExhibitionComments.Add(new ExhibitionComment { ExhibitionId = exhibitionId, UserId = userId, UserName = userName, Text = text.Trim(), CreatedAt = DateTime.Now });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Explore));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            var userId = _userManager.GetUserId(User);
            var comment = await _context.ExhibitionComments.FirstOrDefaultAsync(c => c.Id == commentId && c.UserId == userId);
            if (comment != null) { _context.ExhibitionComments.Remove(comment); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Explore));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (exhibition == null) return NotFound();
            var bookings = await _context.ExhibitionBoothBookings.Where(b => b.ExhibitionId == id).ToListAsync();
            foreach (var b in bookings) b.Status = "Cancelled";
            await _context.SaveChangesAsync();
            var likes = _context.ExhibitionLikes.Where(l => l.ExhibitionId == id);
            var comments = _context.ExhibitionComments.Where(c => c.ExhibitionId == id);
            _context.ExhibitionLikes.RemoveRange(likes);
            _context.ExhibitionComments.RemoveRange(comments);
            _context.Exhibitions.Remove(exhibition);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Expenses(int id)
        {
            var userId = _userManager.GetUserId(User);
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (exhibition == null) return NotFound();

            var floor = await _context.ExhibitionFloors.Include(f => f.Booths).FirstOrDefaultAsync(f => f.ExhibitionId == id);
            var booths = new List<ExhibitionBooth>();
            if (floor != null) booths = floor.Booths.ToList();
            else booths = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).Where(b => b.ExhibitionFloor != null && b.ExhibitionFloor.ExhibitionId == id).ToListAsync();

            double roomWidth = floor != null ? (double)floor.Width : exhibition.RoomWidth;
            double roomLength = floor != null ? (double)floor.Length : exhibition.RoomLength;
            double roomHeight = exhibition.RoomHeight;
            double roomArea = roomLength * roomWidth;
            double roomVolume = roomArea * roomHeight;
            double baseRate = 15, boothRate = 25, servicesRate = 3;
            double baseRent = roomArea * baseRate;
            double services = roomArea * servicesRate;

            var boothCosts = booths.Select(b => new BoothCostViewModel
            {
                BoothId = b.Id,
                BoothName = !string.IsNullOrWhiteSpace(b.BoothName) ? b.BoothName : "Booth " + b.BoothNumber,
                BoothNumber = b.BoothNumber,
                BoothType = b.BoothType,
                Category = b.Category,
                Status = b.Status,
                Length = (double)b.Height,
                Width = (double)b.Width,
                Area = (double)(b.Width * b.Height),
                Cost = (double)(b.Width * b.Height) * boothRate,
                Price = (double)b.Price
            }).ToList();

            double totalBoothCost = boothCosts.Sum(x => x.Cost);
            double total = baseRent + totalBoothCost + services;

            // FIXED: Only Paid bookings count as income
            var bookedBooths = await _context.ExhibitionBoothBookings.Include(b => b.Booth)
                .Where(b => b.ExhibitionId == id && b.Status == "Booked" && b.PaymentStatus == "Paid").ToListAsync();
            ViewBag.BookedBooths = bookedBooths;
            ViewBag.BookedIncome = bookedBooths.Sum(b => (double)(b.Booth?.Price ?? 0));

            ViewBag.RoomLength = roomLength; ViewBag.RoomWidth = roomWidth; ViewBag.RoomHeight = roomHeight;
            ViewBag.RoomArea = roomArea; ViewBag.RoomVolume = roomVolume; ViewBag.HallName = floor?.HallName ?? "Main Hall";
            ViewBag.BaseRate = baseRate; ViewBag.BoothRate = boothRate; ViewBag.ServicesRate = servicesRate;
            ViewBag.BaseRent = baseRent; ViewBag.Services = services; ViewBag.BoothCosts = boothCosts;
            ViewBag.TotalBoothCost = totalBoothCost; ViewBag.Total = total; ViewBag.BoothCount = booths.Count;

            return View(exhibition);
        }

        public async Task<IActionResult> Income()
        {
            var userId = _userManager.GetUserId(User);
            var myExhibitionIds = await _context.Exhibitions.Where(e => e.UserId == userId).Select(e => e.Id).ToListAsync();

            // FIXED: Only Paid bookings count as income
            var bookings = await _context.ExhibitionBoothBookings
                .Include(b => b.Booth).Include(b => b.Exhibition)
                .Where(b => myExhibitionIds.Contains(b.ExhibitionId) && b.Status == "Booked" && b.PaymentStatus == "Paid")
                .OrderByDescending(b => b.CreatedAt).ToListAsync();

            ViewBag.TotalIncome = bookings.Sum(b => (double)(b.Booth?.Price ?? 0));
            ViewBag.BookingCount = bookings.Count;

            var byExhibition = bookings.GroupBy(b => b.ExhibitionId).Select(g => new
            {
                ExhibitionId = g.Key,
                ExhibitionName = g.First().Exhibition?.Name ?? "",
                Location = g.First().Exhibition?.Location ?? "",
                ImageUrl = g.First().Exhibition?.ImageUrl,
                Count = g.Count(),
                Total = g.Sum(x => (double)(x.Booth?.Price ?? 0)),
                Bookings = g.ToList()
            }).ToList();

            ViewBag.ByExhibition = byExhibition;
            return View(bookings);
        }

        public async Task<IActionResult> Cashflow()
        {
            var userId = _userManager.GetUserId(User);
            var exhibitions = await _context.Exhibitions.Where(e => e.UserId == userId).OrderByDescending(e => e.StartDate).ToListAsync();
            var exhibitionIds = exhibitions.Select(e => e.Id).ToList();
            var floors = await _context.ExhibitionFloors.Include(f => f.Booths).Where(f => exhibitionIds.Contains(f.ExhibitionId)).ToListAsync();
            var allBooths = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).Where(b => b.ExhibitionFloor != null && exhibitionIds.Contains(b.ExhibitionFloor.ExhibitionId)).ToListAsync();

            // FIXED: Only Paid bookings
            var incomeBookings = await _context.ExhibitionBoothBookings.Include(b => b.Booth)
                .Where(b => exhibitionIds.Contains(b.ExhibitionId) && b.Status == "Booked" && b.PaymentStatus == "Paid").ToListAsync();

            var myBookings = await _context.ExhibitionBoothBookings.Include(b => b.Booth)
                .Where(b => b.UserId == userId && b.Status == "Booked" && b.PaymentStatus == "Paid").ToListAsync();
            double myBookingsPaid = myBookings.Sum(b => (double)(b.Booth?.Price ?? 0));

            double baseRate = 15, boothRate = 25, servicesRate = 3;
            var rows = new List<CashflowRowViewModel>();

            foreach (var ex in exhibitions)
            {
                var floor = floors.FirstOrDefault(f => f.ExhibitionId == ex.Id);
                var booths = allBooths.Where(b => b.ExhibitionFloor != null && b.ExhibitionFloor.ExhibitionId == ex.Id).ToList();
                double roomWidth = floor != null ? (double)floor.Width : ex.RoomWidth;
                double roomLength = floor != null ? (double)floor.Length : ex.RoomLength;
                double roomArea = roomLength * roomWidth;
                double liabilities = (roomArea * baseRate) + (booths.Sum(b => (double)(b.Width * b.Height) * boothRate)) + (roomArea * servicesRate);
                double assets = incomeBookings.Where(b => b.ExhibitionId == ex.Id).Sum(b => (double)(b.Booth?.Price ?? 0));
                int bookedCount = incomeBookings.Count(b => b.ExhibitionId == ex.Id);

                rows.Add(new CashflowRowViewModel
                {
                    ExhibitionId = ex.Id,
                    ExhibitionName = ex.Name,
                    Location = ex.Location,
                    StartDate = ex.StartDate,
                    RoomArea = roomArea,
                    BoothCount = booths.Count,
                    BookedCount = bookedCount,
                    Assets = assets,
                    Liabilities = liabilities,
                    Net = assets - liabilities
                });
            }

            double totalAssets = rows.Sum(r => r.Assets);
            double totalLiabilities = rows.Sum(r => r.Liabilities) + myBookingsPaid;
            double totalNet = totalAssets - totalLiabilities;

            ViewBag.TotalAssets = totalAssets;
            ViewBag.TotalLiabilities = totalLiabilities;
            ViewBag.TotalNet = totalNet;
            ViewBag.MyBookingsPaid = myBookingsPaid;
            ViewBag.MyBookingCount = myBookings.Count;
            ViewBag.TotalExhibitions = rows.Count;

            return View(rows);
        }

        private async Task<(bool Success, string? Path, string? Error)> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile.Length > 5 * 1024 * 1024) return (false, null, "Picture must be under 5MB.");
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            var ext = Path.GetExtension(imageFile.FileName).ToLower();
            if (!allowed.Contains(ext)) return (false, null, "Please upload a JPG, PNG, WEBP or GIF image.");
            var fileName = Guid.NewGuid().ToString() + ext;
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "exhibitions");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            var filePath = Path.Combine(folder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create)) { await imageFile.CopyToAsync(stream); }
            return (true, "/images/exhibitions/" + fileName, null);
        }
    }
}