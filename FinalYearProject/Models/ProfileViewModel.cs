
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FinalYearProject.Models
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Required]
        [Display(Name = "Studio / Exhibition Brand Name")]
        public string StudioName { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Professional Tagline")]
        public string? Tagline { get; set; }

        [Required]
        [Display(Name = "Main Category")]
        public string MainCategory { get; set; } = string.Empty;

        public string? AvailabilityStatus { get; set; }
            = "Available for Bookings";

        [Url]
        public string? PortfolioUrl { get; set; }

        [StringLength(500)]
        public string? Biography { get; set; }

        public bool ReceiveEmailAlerts { get; set; } = true;

        [Display(Name = "Profile Photo")]
        public IFormFile? ProfilePicture { get; set; }

        public string? ProfilePictureUrl { get; set; }
    }
}
