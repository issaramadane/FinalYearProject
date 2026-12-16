namespace FinalYearProject.Models
{
    public class CashflowRowViewModel
    {
        public int ExhibitionId { get; set; }
        public string ExhibitionName { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime StartDate { get; set; }
        public double RoomArea { get; set; }
        public int BoothCount { get; set; }
        public int BookedCount { get; set; }
        public double Assets { get; set; }
        public double Liabilities { get; set; }
        public double Net { get; set; }
    }
}