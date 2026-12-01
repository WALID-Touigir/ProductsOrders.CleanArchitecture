using BL_ProductsManagement;

namespace API_Management.Models
{
    public class OrderProductDTO
    {
        public int? ID { get; set; }
        public int? UserID { get; set; }
        public int? ProductID { get; set; }
        public int? Quantity { get; set; }
        public DateTime? OrderDate { get; set; }
        public ProductDTO? ProductInfo { get; set; }

    }
}
