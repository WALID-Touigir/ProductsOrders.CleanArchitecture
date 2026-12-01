namespace API_Management.Models
{

    public class OrderDTO
    {
        public int? ID { get; set; }
        public int? UserID { get; set; }
        public int? ProductID { get; set; }
        public int? Quantity { get; set; }
        public DateTime? OrderDate { get; set; }

    }
}
