
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalYearProject.Models
{
    public class ExhibitionFloor
    {
        public int Id { get; set; }

        [Required]
        public int ExhibitionId { get; set; }

        [Required]
        [StringLength(100)]
        public string HallName { get; set; } = "Main Hall";

        [Range(1, 500)]
        public decimal Width { get; set; } = 30;

        [Range(1, 500)]
        public decimal Length { get; set; } = 20;

        [StringLength(30)]
        public string Layout { get; set; } = "Rectangle";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ExhibitionId))]
        public virtual Exhibition? Exhibition { get; set; }

        public virtual ICollection<ExhibitionBooth> Booths { get; set; }
            = new List<ExhibitionBooth>();
    }
}
