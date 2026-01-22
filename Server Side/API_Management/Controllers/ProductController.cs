using API_Management.Models;
using Microsoft.AspNetCore.Mvc;
using BL_ProductsManagement;
using Contract;

namespace API_Management.Controllers
{
    [ApiController]
    [Route("api/Products")]
    public class ProductController : Controller
    {
        private clsProduct _product;

        public ProductController(clsProduct product)
        {
            _product = product;
        }


        [HttpGet("All", Name = "GetAllProducts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<ProductDTO>> >GetAllProducts()
        {
            var products = await _product.GetAllProducts();

            IEnumerable<ProductDTO> dto = products.Select(p => new ProductDTO
            {
                ProductID = p.ProductID,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock

            });

            return Ok(dto);
        }


        [HttpGet("{ID}", Name = "GetProductByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDTO>> GetProductByID(int ID)
        {
            if(ID <= 0)
            {
                return BadRequest($"Invalid ID {ID}");
            }

            var product = await _product.GetProductByID(ID);
            
            if(product != null)
            {
                ProductDTO orderDTO =  new ProductDTO
                {
                    ProductID = product.ProductID,
                    Name = product.Name,
                    Price = product.Price,
                    Stock = product.Stock
                };

                return Ok(orderDTO);
            }
            else
                return NotFound("No data was Found !");
        }




        [HttpDelete("{ID}", Name = "DeleteProduct")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteProduct(int ID)
        {
            if (ID < 0)
            {
                return BadRequest($"Invalid ID {ID}");
            }
            bool result = false;
            clsProduct product = await _product.GetProductByID(ID);

            if (product != null)
            {
                result = await product.Delete();
                if(result) 
                    return NoContent();
                else
                    return Conflict("Product cannot be deleted due to business constraints.");
            }

            return NotFound("Product couldn't Found");

        }





        [HttpPost(Name = "AddProduct")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddProduct([FromBody] ProductDTO product)
        {

            if (product == null)
                return BadRequest("Product data is required");

            if (string.IsNullOrWhiteSpace(product.Name))
                return BadRequest("Product name is required");

            if (product.Price <= 0 || product.Stock < 0)
                return BadRequest("Invalid product values");


            _product.Name = product.Name;
            _product.Price = product.Price.Value;
            _product.Stock = product.Stock.Value;

            if (await _product.Save())
            {
                product.ProductID = _product.ProductID;
                return CreatedAtRoute("GetProductByID",new { id = _product.ProductID }, product);
            }

            return Conflict("Product cannot be Added due to business constraints.");
        }



        [HttpPut("{ID}",Name = "UpdateProduct")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateProduct(int ID, [FromBody] ProductDTO product)
        {

            if (product == null)
                return BadRequest("Product data is required");

            if (product.ProductID != ID)
                return BadRequest("ID mismatch");

            if (string.IsNullOrWhiteSpace(product.Name))
                return BadRequest("Product name is required");

            if (product.Price < 0 || product.Stock < 0 || ID < 0)
                return BadRequest("Invalid product values");

            var _prod = await _product.GetProductByID(ID);


            if (_prod == null)
                return NotFound("Product Not Found !");

            _prod.Name = product.Name;
            _prod.Price = product.Price.Value;
            _prod.Stock = product.Stock.Value;



            if (await _prod.Save())
            {
                return Ok(product);
            }

            return Conflict("Product cannot be Updated due to business constraints.");
        }





        [HttpPut("{ID}/Stock", Name = "UpdateStock")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateStock(int ID, [FromBody] int Stock)
        {

            if (Stock <0)
                return BadRequest("Stock data Invalid");

            clsProduct product = await _product.GetProductByID(ID);

            if (product == null)
            {
                return NotFound("Product Not Found !");

            }

            product.Stock = Stock;

            if (await product.Save())
            {
                return Ok(true);
            }

            return Conflict("Stock Product cannot be Updated due to business constraints.");
        }








    }
}
