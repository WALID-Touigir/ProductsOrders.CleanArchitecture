namespace API_Management.Models
{
    public class SummaryDTO
    {
        public int TotalProducts { get; set; }
        public int LowStock { get; set; }
        public int MediumStock { get; set; }
        public int HighStock { get; set; }
    }
}
