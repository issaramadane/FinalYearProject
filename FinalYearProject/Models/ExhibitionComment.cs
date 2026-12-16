namespace FinalYearProject.Models
{
    public class ExhibitionComment
    {
        public int Id { get; set; }
        public int ExhibitionId { get; set; }
        public string UserId { get; set; } = "";
        public string UserName { get; set; } = "User";
        public string Text { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Exhibition? Exhibition { get; set; }
    }
}