using System.Security.Claims;
using API_Management.Models;
using BL_ProductsManagement;
using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Management.Controllers
{
    [ApiController]
    [Route("api/Products")]
    [Authorize]

    public class ProductController : Controller
    {
        private clsProduct _product;
        private readonly ILogger<ProductController> _logger;

        public ProductController(clsProduct product, ILogger<ProductController> logger)
        {
            _product = product;
            _logger = logger;
        }

        private int GetJWTUserID()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int userId))
                return userId;
            return -1;

        }

        [HttpGet("ProductsPage", Name = "GetProductsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<IEnumerable<ProductPaginationDTO>> > GetProductsPage(int pageNumber, int pageSize)
        {
            if(pageNumber == null || pageNumber <= 0 || pageSize == null || pageSize <= 0)
            {
                BadRequest("Invalid Data.");
            }

            var response = await _product.GetProductsPage(pageNumber, pageSize);


            IEnumerable<ProductDTO> dto = response.Products.Select(p => new ProductDTO
            {
                ProductID = p.ProductID,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock

            });

            var productPagination = new ProductPaginationDTO();
            productPagination.Products = dto;
            productPagination.TotalProductCount = response.TotalCount;

            return Ok(productPagination);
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

            bool IsFound = await _product.GetProductByID(ID);
            
            if(IsFound)
            {
                ProductDTO orderDTO =  new ProductDTO
                {
                    ProductID = _product.ProductID,
                    Name =  _product.Name,
                    Price = _product.Price,
                    Stock = _product.Stock
                };

                return Ok(orderDTO);
            }
            else
            {

                var userId = GetJWTUserID();

                if (userId != -1)
                    _logger.LogInformation("User with Id : {userID}, look for an existing product ID : {productID}", userId, ID);
                return NotFound("No data was Found !");
            }
        }




        [HttpGet("summary" ,Name = "GetProductsSummary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SummaryDTO>> GetProductsSummary()
        {

            var summary = await _product.GetProductsSummary();

            if (summary!= null )
            {
                

                return Ok(new SummaryDTO { TotalProducts= summary.TotalProducts,
                    LowStock = summary.LowStock, MediumStock = summary.MediumStock,HighStock = summary.HighStock});
            }
            else
            {
                return NotFound("No data was Found !");
            }
        }



        [HttpDelete("{ID}", Name = "DeleteProduct")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int ID)
        {
            if (ID < 0)
            {
                return BadRequest($"Invalid ID {ID}");
            }
            bool IsDeleted = false;
            bool IsFound = await _product.GetProductByID(ID);

            if (IsFound)
            {
                IsDeleted = await _product.Delete();
                if (IsDeleted)
                {

                    var userId = GetJWTUserID();

                    if (userId != -1)
                    {
                        _logger.LogInformation("Admin with ID : {userID}, delete order with ID : {orserID}", userId, ID);
                        return NoContent();
                    }
                }
                else
                    return Conflict("Product cannot be deleted due to business constraints.");
            }

            return NotFound("Product couldn't Found");

        }





        [HttpPost(Name = "AddProduct")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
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


            var userId = GetJWTUserID();

            if (userId != -1) // SYS should know who added Product otherwise do not added it 
            {
                if (await _product.Save())
                {
                    product.ProductID = _product.ProductID;
                    _logger.LogError("Product with productID :{pID}, Added Successfully by UserID : {userID}", _product.ProductID, userId);

                    return CreatedAtRoute("GetProductByID", new { id = _product.ProductID }, product);
                }
                else
                    _logger.LogError("Adding New product with ID :{pID}, Failed by UserID :{userID} ", _product.ProductID, userId);

            }
            else
                _logger.LogError("Failed to Parse UserID from JWT to reley it with the log of the Added productID :{pID} ", _product.ProductID);
                
                return Conflict("Product cannot be Added due to business constraints.");
        }



        [HttpPut("{ID}",Name = "UpdateProduct")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int ID, [FromBody] ProductDTO product, [FromServices] IAuthorizationService authorizationService)
        {

            if (product == null)
                return BadRequest("Product data is required");

            if (product.ProductID != ID)
                return BadRequest("ID mismatch");

            if (string.IsNullOrWhiteSpace(product.Name))
                return BadRequest("Product name is required");

            if (product.Price < 0 || product.Stock < 0 || ID < 0)
                return BadRequest("Invalid product values");

            var IsFound = await _product.GetProductByID(ID);


            if (!IsFound)
                return NotFound("Product Not Found !");

            _product.Name = product.Name;
            _product.Price = product.Price.Value;
            _product.Stock = product.Stock.Value;

            var userId = GetJWTUserID();

            if (userId != -1)
            {
                if (await _product.Save())
                {
                    _logger.LogError("Updating product with ID :{pID}, Succeeded by UserID :{userID} ", _product.ProductID, userId);
                    return Ok(product);
                }
                else
                    _logger.LogError("Updating product with ID :{pID}, Failed by UserID :{userID} ", _product.ProductID, userId);
            }
            else
                _logger.LogError("Failed to Parse UserID from JWT to reley it with the log of the Update productID :{pID} ", _product.ProductID);

            return Conflict("Product cannot be Updated due to business constraints.");
        }





        [HttpPut("{ID}/Stock", Name = "UpdateStock")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStock(int ID, [FromBody] int Stock)
        {

            if (Stock <0)
                return BadRequest("Stock data Invalid");

            bool IsFound = await _product.GetProductByID(ID);

            if (!IsFound)
            {
                return NotFound("Product Not Found !");

            }

            _product.Stock = Stock;

            var userId = GetJWTUserID();

            if (userId != -1)
            {
                if (await _product.Save())
                {
                    _logger.LogError("Updating Stock of Product with ID :{pID}, Succeeded by UserID :{userID} ", _product.ProductID, userId);
                    return Ok(true);
                }
                else
                    _logger.LogError("Updating Stock of Product with ID :{pID}, Failed by UserID :{userID} ", _product.ProductID, userId);
            }
            else
                _logger.LogError("Failed to Parse UserID from JWT to reley it with the log of the Update Stock of productID :{pID} ", _product.ProductID);

            return Conflict("Stock Product cannot be Updated due to business constraints.");
        }



    }
}
