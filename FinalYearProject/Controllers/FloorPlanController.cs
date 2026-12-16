using FinalYearProject.Data;
using FinalYearProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinalYearProject.Controllers
{
    [Authorize]
    public class FloorPlanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FloorPlanController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet]
        public async Task<IActionResult> Index(int id, bool view = false)
        {
            var exhibition = await _context.Exhibitions.FirstOrDefaultAsync(e => e.Id == id);
            if (exhibition == null) return NotFound();
            if (view && !exhibition.IsPublished) return NotFound("This exhibition is not published yet.");

            bool isOwner = exhibition.UserId == CurrentUserId;
            if (!view && !isOwner)
            {
                if (exhibition.IsPublished) return RedirectToAction("Index", new { id = id, view = true });
                return NotFound();
            }

            var floor = await _context.ExhibitionFloors
                .Include(f => f.Booths)
                .FirstOrDefaultAsync(f => f.ExhibitionId == id);

            if (floor == null)
            {
                if (view) return NotFound();
                floor = new ExhibitionFloor
                {
                    ExhibitionId = id,
                    HallName = "Main Hall",
                    Width = (decimal)exhibition.RoomWidth,
                    Length = (decimal)exhibition.RoomLength
                };
                _context.ExhibitionFloors.Add(floor);
                await _context.SaveChangesAsync();
                floor = await _context.ExhibitionFloors.Include(f => f.Booths).FirstOrDefaultAsync(f => f.Id == floor.Id);
            }

            ViewBag.ExhibitionName = exhibition.Name;
            ViewBag.ExhibitionOwnerId = exhibition.UserId;
            ViewBag.IsPublished = exhibition.IsPublished;
            ViewBag.IsReadOnly = view || !isOwner;
            ViewBag.IsOwner = isOwner;
            ViewBag.ExhibitionId = exhibition.Id;
            ViewBag.CurrentUserId = CurrentUserId;
            ViewBag.MyBookedBoothIds = await _context.ExhibitionBoothBookings
                .Where(b => b.UserId == CurrentUserId && b.Status == "Booked")
                .Select(b => b.ExhibitionBoothId)
                .ToListAsync();

            return View(floor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var exhibition = await _context.Exhibitions.FindAsync(id);
            if (exhibition == null) return NotFound();
            if (exhibition.UserId != CurrentUserId) return Forbid();
            exhibition.IsPublished = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unpublish(int id)
        {
            var exhibition = await _context.Exhibitions.FindAsync(id);
            if (exhibition == null) return NotFound();
            if (exhibition.UserId != CurrentUserId) return Forbid();
            exhibition.IsPublished = false;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFloor(int id, string hallName, decimal width, decimal length)
        {
            var floor = await _context.ExhibitionFloors.Include(f => f.Booths).FirstOrDefaultAsync(f => f.Id == id);
            if (floor == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(floor.ExhibitionId);
            if (exhibition == null || exhibition.UserId != CurrentUserId) return Forbid();
            if (width < 1 || width > 500 || length < 1 || length > 500) return BadRequest("Invalid hall dimensions.");
            if (floor.Booths.Any(b => b.PositionX + b.Width > width || b.PositionY + b.Height > length)) return BadRequest("The new hall dimensions would place booths outside the hall.");
            floor.HallName = hallName; floor.Width = width; floor.Length = length; floor.UpdatedAt = DateTime.Now;
            exhibition.RoomWidth = (double)width; exhibition.RoomLength = (double)length;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = floor.ExhibitionId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBooth(int floorId)
        {
            var floor = await _context.ExhibitionFloors.Include(f => f.Booths).FirstOrDefaultAsync(f => f.Id == floorId);
            if (floor == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(floor.ExhibitionId);
            if (exhibition == null || exhibition.UserId != CurrentUserId) return Forbid();

            int nextNumber = 1;
            if (floor.Booths.Any())
            {
                nextNumber = floor.Booths.Select(b =>
                {
                    int n = 0;
                    var digits = new string(b.BoothNumber.Where(char.IsDigit).ToArray());
                    int.TryParse(digits, out n);
                    return n;
                }).Max() + 1;
            }

            var booth = new ExhibitionBooth
            {
                ExhibitionFloorId = floor.Id,
                BoothNumber = "B" + nextNumber,
                BoothName = "New Booth",
                BoothType = "Standard",
                Category = "General",
                Width = 3,
                Height = 3,
                PositionX = 1,
                PositionY = 1,
                Price = 300,
                Status = "Available"
            };

            bool placed = false;
            for (decimal y = 0; y + booth.Height <= floor.Length && !placed; y += 3.5m)
            {
                for (decimal x = 0; x + booth.Width <= floor.Width; x += 3.5m)
                {
                    bool overlaps = floor.Booths.Any(b => x < b.PositionX + b.Width && x + booth.Width > b.PositionX && y < b.PositionY + b.Height && y + booth.Height > b.PositionY);
                    if (!overlaps) { booth.PositionX = x; booth.PositionY = y; placed = true; break; }
                }
            }
            if (!placed) return BadRequest("There is no available space for another booth.");
            _context.ExhibitionBooths.Add(booth);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = floor.ExhibitionId });
        }

        [HttpGet]
        public async Task<IActionResult> EditBooth(int id)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == id);
            if (booth == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);
            if (exhibition == null || exhibition.UserId != CurrentUserId) return Forbid();
            ViewBag.ExhibitionName = exhibition.Name;
            return View(booth);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBooth(int id, ExhibitionBooth model)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == id);
            if (booth == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);
            if (exhibition == null || exhibition.UserId != CurrentUserId) return Forbid();
            if (model.Width < 0.5m || model.Width > 100 || model.Height < 0.5m || model.Height > 100 || model.Price < 0)
            {
                ModelState.AddModelError("", "Invalid booth dimensions or price.");
                return View(booth);
            }
            var floor = booth.ExhibitionFloor!;
            if (booth.PositionX + model.Width > floor.Width || booth.PositionY + model.Height > floor.Length)
            {
                ModelState.AddModelError("", "The booth dimensions exceed the hall boundaries.");
                return View(booth);
            }
            bool isBooked = booth.Status == "Booked";
            booth.BoothNumber = model.BoothNumber; booth.BoothName = model.BoothName;
            booth.BoothType = model.BoothType; booth.Category = model.Category;
            booth.Width = model.Width; booth.Height = model.Height; booth.Price = model.Price;
            if (!isBooked) { booth.Status = model.Status; booth.ExhibitorName = model.ExhibitorName; }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = floor.ExhibitionId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePosition(int id, decimal x, decimal y, decimal width, decimal height)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == id);
            if (booth == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);
            if (exhibition == null || exhibition.UserId != CurrentUserId) return Forbid();
            var floor = booth.ExhibitionFloor!;
            if (width < 0.5m || height < 0.5m || x < 0 || y < 0 || x + width > floor.Width || y + height > floor.Length) return BadRequest("Invalid booth position or dimensions.");
            bool overlaps = await _context.ExhibitionBooths.AnyAsync(b => b.Id != id && b.ExhibitionFloorId == floor.Id && x < b.PositionX + b.Width && x + width > b.PositionX && y < b.PositionY + b.Height && y + height > b.PositionY);
            if (overlaps) return BadRequest("Booth overlaps another booth.");
            booth.PositionX = x; booth.PositionY = y; booth.Width = width; booth.Height = height;
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        // ✅ ONLY ONE BookBooth - goes to Checkout / Payment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookBooth(int boothId, string? exhibitorName)
        {
            if (CurrentUserId == null) return Challenge();
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == boothId);
            if (booth == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);
            if (exhibition == null || !exhibition.IsPublished) return NotFound();
            if (exhibition.UserId == CurrentUserId) return BadRequest("You cannot book your own booth.");
            if (booth.Status == "Booked") return BadRequest("This booth is already booked.");
            TempData["ExhibitorName"] = exhibitorName ?? "";
            return RedirectToAction("Checkout", new { boothId = booth.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int boothId)
        {
            if (CurrentUserId == null) return Challenge();
            var booking = await _context.ExhibitionBoothBookings.FirstOrDefaultAsync(b => b.ExhibitionBoothId == boothId && b.UserId == CurrentUserId && b.Status == "Booked");
            if (booking == null) return NotFound();
            booking.Status = "Cancelled";
            var booth = await _context.ExhibitionBooths.FindAsync(boothId);
            if (booth != null) { booth.Status = "Available"; booth.ExhibitorName = null; }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = booking.ExhibitionId, view = true });
        }

        public async Task<IActionResult> MyBookings()
        {
            var bookings = await _context.ExhibitionBoothBookings
                .Include(b => b.Booth).Include(b => b.Exhibition)
                .Where(b => b.UserId == CurrentUserId && b.Status == "Booked")
                .OrderByDescending(b => b.CreatedAt).ToListAsync();
            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(int boothId)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == boothId);
            if (booth == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);
            ViewBag.Exhibition = exhibition;
            ViewBag.ExhibitorName = TempData["ExhibitorName"]?.ToString() ?? "";
            TempData.Keep("ExhibitorName");
            return View(booth);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int boothId, string exhibitorName, string cardNumber, string expiry, string cvc, string cardName)
        {
            if (CurrentUserId == null) return Challenge();
            var cleanCard = (cardNumber ?? "").Replace(" ", "").Replace("-", "");
            if (cleanCard.Length != 16 || !cleanCard.All(char.IsDigit))
            {
                ModelState.AddModelError("", "Card number must be 16 digits. Try 4242 4242 4242 4242 for demo.");
                return await ReturnCheckoutWithError(boothId, exhibitorName);
            }
            if (string.IsNullOrWhiteSpace(expiry) || !expiry.Contains("/"))
            {
                ModelState.AddModelError("", "Expiry must be MM/YY, e.g. 12/28");
                return await ReturnCheckoutWithError(boothId, exhibitorName);
            }
            if (string.IsNullOrWhiteSpace(cvc) || cvc.Length < 3)
            {
                ModelState.AddModelError("", "CVC must be 3 digits, e.g. 123");
                return await ReturnCheckoutWithError(boothId, exhibitorName);
            }

            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == boothId);
            if (booth == null) return NotFound();
            if (booth.Status == "Booked") return BadRequest("Already booked - someone paid faster.");
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);

            var creator = await _context.CreatorProfiles.FirstOrDefaultAsync(c => c.UserId == CurrentUserId);
            var userName = creator?.FullName;
            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = User.Identity?.Name ?? "User";
                if (userName.Contains("@")) userName = userName.Split('@')[0];
            }

            string brand = cleanCard.StartsWith("4") ? "Visa" : cleanCard.StartsWith("5") ? "Mastercard" : "Card";
            string last4 = cleanCard.Substring(cleanCard.Length - 4);

            _context.ExhibitionBoothBookings.Add(new ExhibitionBoothBooking
            {
                ExhibitionBoothId = booth.Id,
                ExhibitionId = exhibition!.Id,
                UserId = CurrentUserId,
                UserName = userName,
                ExhibitorName = string.IsNullOrWhiteSpace(exhibitorName) ? userName : exhibitorName,
                Status = "Booked",
                PaymentStatus = "Paid",
                CardLast4 = last4,
                CardBrand = brand,
                PaidAt = DateTime.Now,
                CreatedAt = DateTime.Now
            });

            booth.Status = "Booked";
            booth.ExhibitorName = string.IsNullOrWhiteSpace(exhibitorName) ? userName : exhibitorName;
            await _context.SaveChangesAsync();

            TempData["PaidBooth"] = booth.BoothNumber;
            TempData["PaidAmount"] = booth.Price.ToString();
            return RedirectToAction("PaymentSuccess", new { boothId = booth.Id });
        }

        private async Task<IActionResult> ReturnCheckoutWithError(int boothId, string exhibitorName)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == boothId);
            var exhibition = await _context.Exhibitions.FindAsync(booth!.ExhibitionFloor!.ExhibitionId);
            ViewBag.Exhibition = exhibition;
            ViewBag.ExhibitorName = exhibitorName;
            return View("Checkout", booth);
        }

        [HttpGet]
        public async Task<IActionResult> PaymentSuccess(int boothId)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == boothId);
            var exhibition = await _context.Exhibitions.FindAsync(booth!.ExhibitionFloor!.ExhibitionId);
            ViewBag.Exhibition = exhibition;
            return View(booth);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBooth(int id)
        {
            var booth = await _context.ExhibitionBooths.Include(b => b.ExhibitionFloor).FirstOrDefaultAsync(b => b.Id == id);
            if (booth == null) return NotFound();
            var exhibition = await _context.Exhibitions.FindAsync(booth.ExhibitionFloor!.ExhibitionId);
            if (exhibition == null || exhibition.UserId != CurrentUserId) return Forbid();
            int exhibitionId = booth.ExhibitionFloor!.ExhibitionId;
            var bookings = await _context.ExhibitionBoothBookings.Where(b => b.ExhibitionBoothId == id && b.Status == "Booked").ToListAsync();
            foreach (var b in bookings) b.Status = "Cancelled";
            _context.ExhibitionBooths.Remove(booth);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { id = exhibitionId });
        }
    }
}