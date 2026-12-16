namespace FinalYearProject.Models
{
    public class BoothCostViewModel
    {
        public int BoothId { get; set; }
        public string BoothName { get; set; } = "";
        public string BoothNumber { get; set; } = "";
        public string BoothType { get; set; } = "";
        public string Category { get; set; } = "";
        public string Status { get; set; } = "";
        public double Length { get; set; }
        public double Width { get; set; }
        public double Area { get; set; }
        public double Cost { get; set; }
        public double Price { get; set; }
    }
}