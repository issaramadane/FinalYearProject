namespace FinalYearProject.Models
{
    public class ExhibitionLike
    {
        public int Id { get; set; }
        public int ExhibitionId { get; set; }
        public string UserId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Exhibition? Exhibition { get; set; }
    }
}