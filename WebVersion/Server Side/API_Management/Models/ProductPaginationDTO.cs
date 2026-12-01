namespace API_Management.Models
{
    public class ProductPaginationDTO
    {
        public int? TotalProductCount { get; set; }

        public IEnumerable<ProductDTO> Products { get; set; }
    

    }
}
