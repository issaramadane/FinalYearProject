using System.ComponentModel.DataAnnotations;

namespace FinalYearProject.Models
{
    public class ExhibitionBoothBooking
    {
        public int Id { get; set; }

        public int ExhibitionBoothId { get; set; }
        public int ExhibitionId { get; set; }

        public string UserId { get; set; } = "";
        public string UserName { get; set; } = "User";

        [StringLength(100)]
        public string? ExhibitorName { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Booked"; // Booked / Cancelled

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ExhibitionBooth? Booth { get; set; }
        public virtual Exhibition? Exhibition { get; set; }


        public string PaymentStatus { get; set; } = "Pending"; // Pending / Paid
        public string? CardLast4 { get; set; } // Only last 4 digits, NEVER full card
        public string? CardBrand { get; set; } // Visa / Mastercard
        public DateTime? PaidAt { get; set; }
    }
}