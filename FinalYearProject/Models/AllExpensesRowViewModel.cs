namespace FinalYearProject.Models
{
    public class AllExpensesRowViewModel
    {
        public int ExhibitionId { get; set; }
        public string ExhibitionName { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsPublished { get; set; }
        public string? ImageUrl { get; set; }
        public double RoomLength { get; set; }
        public double RoomWidth { get; set; }
        public double RoomHeight { get; set; }
        public double RoomArea { get; set; }
        public int BoothCount { get; set; }
        public double BaseRent { get; set; }
        public double BoothCost { get; set; }
        public double Services { get; set; }
        public double Total { get; set; }
    }
}