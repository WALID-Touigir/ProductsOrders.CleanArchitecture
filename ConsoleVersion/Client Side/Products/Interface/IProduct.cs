using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ClientSideManagment.ConsoleApp;

namespace ClientSideManagment.Products.Interface
{
    public interface IProduct 
    {
        Task<Result<List<ProductDTO>>> GetAllProducts();
        Task<Result<ProductDTO>> GetProductByID(int ID);
        Task<Result<int>> AddNewProduct(ProductDTO product);
        Task<Result<ProductDTO>> UpdateProduct(ProductDTO product);
        Task<Result<bool>> DeleteProduct(int ID);
        Task<Result<bool>> UpdateProductStock(int ID, int Stock);



    }
}
