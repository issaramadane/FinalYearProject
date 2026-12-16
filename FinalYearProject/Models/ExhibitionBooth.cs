
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalYearProject.Models
{
    public class ExhibitionBooth
    {
        public int Id { get; set; }

        [Required]
        public int ExhibitionFloorId { get; set; }

        [Required]
        [StringLength(20)]
        public string BoothNumber { get; set; } = "";

        [StringLength(100)]
        public string? BoothName { get; set; }

        [StringLength(50)]
        public string BoothType { get; set; } = "Standard";

        [StringLength(50)]
        public string Category { get; set; } = "General";

        [Range(typeof(decimal), "0.5", "100")]
        public decimal Width { get; set; } = 3;

        [Range(typeof(decimal), "0.5", "100")]
        public decimal Height { get; set; } = 3;

        public decimal PositionX { get; set; } = 1;

        public decimal PositionY { get; set; } = 1;

        [Range(typeof(decimal), "0", "1000000")]
        public decimal Price { get; set; } = 300;

        [StringLength(30)]
        public string Status { get; set; } = "Available";

        [StringLength(200)]
        public string? ExhibitorName { get; set; }

        public virtual ExhibitionFloor? ExhibitionFloor { get; set; }
    }
}
