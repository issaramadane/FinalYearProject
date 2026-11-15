
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace FinalYearProject.Models
{
    public class CreatorProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public IdentityUser User { get; set; }

        [Required]
        public string FullName { get; set; }

        public string? PhoneNumber { get; set; }

        [Required]
        public string StudioName { get; set; }

        [StringLength(100)]
        public string? Tagline { get; set; }

        [Required]
        public string MainCategory { get; set; }

        public string? AvailabilityStatus { get; set; }

        public string? PortfolioUrl { get; set; }

        [StringLength(500)]
        public string? Biography { get; set; }

        public bool ReceiveEmailAlerts { get; set; } = true;

        public string? ProfilePictureUrl { get; set; }
    }
}
