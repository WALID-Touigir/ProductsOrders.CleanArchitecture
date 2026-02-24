using System.Linq;
using System.Security.Claims;
using API_Management.Models;
using BL_ProductsManagement;
using BusinessLayer_Management;
using Contract;
using DataAccess_Managment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Management.Controllers
{

    [ApiController]
    [Route("api/Orders")]
    [Authorize]
    public class OrderController : Controller
    {
        private clsOrder _BLorder;
        private readonly ILogger<OrderController> _logger;
        public OrderController(clsOrder order, ILogger<OrderController> logger)
        {
            _BLorder = order;
            _BLorder.Order = new Order();
            _BLorder.Product = new Product();


            _logger = logger;
        }

        private int GetJWTUserID()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int userId))
                return userId;
            return -1;

        }


        [HttpGet("All", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAllOrders()
        {
            var Orders = await _BLorder.GetAllOrdersWithProducts();

            IEnumerable<OrderDTO> dto = Orders.Select(order => new OrderDTO
            {
                ID = order.Order.ID,
                ProductID = order.Order.ProductID,
                Quantity = order.Order.Quantity,
                OrderDate = order.Order.OrderDate,
                ProductInfo = new ProductDTO
                {
                    ProductID = order.Order.ProductID,
                    Name = order.Product.Name,
                    Price = order.Product.Price,
                    Stock = order.Product.Stock
                }

            });

            if (dto.Any())
                return Ok(dto);
            else
                return NotFound("No Data Found");
        }




        [HttpGet("MyOrders", Name = "GetMyOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetMyOrders([FromServices] IAuthorizationService authorizationService)
        {
            var userId = GetJWTUserID();
            
            if(userId == -1)
                return StatusCode(500, "Internal server error");

            var Orders = await _BLorder.GetAllUserOrders(userId);
            if (Orders == null)
                return NotFound("No Data Found");



            IEnumerable<OrderDTO> dto = Orders.Select(order => new OrderDTO
            {
                ID = order.Order.ID,
                UserID = order.Order.UserID,
                ProductID = order.Order.ProductID,
                Quantity = order.Order.Quantity,
                OrderDate = order.Order.OrderDate,
                ProductInfo = new ProductDTO
                {
                    ProductID = order.Order.ProductID,
                    Name = order.Product.Name,
                    Price = order.Product.Price,
                    Stock = order.Product.Stock
                }

            });

            if (dto.Any())
                return Ok(dto);
            else
                return NotFound("No Data Found");
        }


        [HttpGet("{ID}", Name = "GetOrderByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderDTO>> GetOrderByID(int ID, [FromServices] IAuthorizationService authorizationService)
        {
            if (ID <= 0)
            {
                _logger.LogInformation("User with UserID : {UserID}, trying to access to a non existing order with OrderID :{OrserID}", _BLorder.Order.UserID,ID);
                return BadRequest($"Invalid ID {ID}");
            }

            bool IsFound = await this._BLorder.GetOrderByID(ID);
            
            if (IsFound)
            {

                //Only Admin or owner data can Access
                var success = await authorizationService.AuthorizeAsync(User, _BLorder.Order.UserID, "UserOwnerOrAdmin");

                if (!success.Succeeded)
                {
                    _logger.LogInformation("User with UserID : {UserID}, trying to access order with OrderID :{OrserID} , that doesn't belong to",
                    _BLorder.Order.UserID, _BLorder.Order.ID);
                    return StatusCode(403, "Access Forbidden");
                }

                OrderDTO orderDTO = new OrderDTO
                {
                    ID = _BLorder.Order.ID,
                    ProductID = _BLorder.Order.ProductID,
                    Quantity = _BLorder.Order.Quantity,
                    OrderDate = _BLorder.Order.OrderDate,
                    ProductInfo = new ProductDTO
                    {
                        ProductID = _BLorder.Order.ProductID,
                        Name = _BLorder.Product.Name,
                        Price = _BLorder.Product.Price,
                        Stock = _BLorder.Product.Stock
                    }

                };

                return Ok(orderDTO);
            }
            else
                return NotFound("Data was Not Found !");
        }




        [HttpDelete("{ID}", Name = "DeleteOrder")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteOrder(int ID, [FromServices] IAuthorizationService authorizationService)
        {
            if (ID < 0)
            {
                _logger.LogInformation("User with UserID : {UserID}, trying to delete order with OrderID :{OrserID} , with Invalid OrderID", _BLorder.Order.UserID, _BLorder.Order.ID);
                return BadRequest($"Invalid ID {ID}");
            }
            bool result = false;
            var IsFound = await _BLorder.GetOrderByID(ID);

            if (IsFound)
            {

                var success = await authorizationService.AuthorizeAsync(User, _BLorder.Order.UserID, "UserOwnerOrAdmin");

                if (!success.Succeeded)
                {
                    _logger.LogInformation("User with UserID : {UserID}, trying to Delete order with OrderID :{OrserID} , that doesn't belong to",
                    _BLorder.Order.UserID, _BLorder.Order.ID);
                    return StatusCode(403, "Access Forbidden");
                }
                    result = await _BLorder.Delete();
                if (result)
                {
                    _logger.LogInformation("User with UserID : {UserID}, Deleted order with OrderID :{OrserID} , Successfully",
                        _BLorder.Order.UserID, _BLorder.Order.ID);
                    return NoContent(); 
                }
                    else
                        return Conflict("Order cannot be deleted due to business constraints.");
              
            }

            return NotFound("Order Not Found");
        }





        [HttpPost(Name = "AddNewOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddNewOrder([FromBody] OrderDTO Order)
        {

            if (Order == null || Order.ProductInfo == null)
                return BadRequest("Order data is required");

            if (Order.ProductID <=0)
                return BadRequest("Product's Order is required");

            if (Order.Quantity < 0 || Order.OrderDate == null)
                return BadRequest("Invalid Order values");


            _BLorder.Order.ProductID = Order.ProductID.Value;
            _BLorder.Order.Quantity = Order.Quantity.Value;
            _BLorder.Order.OrderDate = Order.OrderDate.Value;

            _BLorder.Product.ProductID  = Order.ProductInfo.ProductID.Value;
            _BLorder.Product.Name = Order.ProductInfo.Name;
            _BLorder.Product.Price = Order.ProductInfo.Price.Value;
            _BLorder.Product.Stock = Order.ProductInfo.Stock.Value;

            if (await _BLorder.Save())
            {

                _logger.LogInformation("User with UserID : {UserID}, Add New order, Successefully.",_BLorder.Order.UserID);
                Order.ID = _BLorder.Order.ID;
                return CreatedAtRoute("GetProductByID", new { id = Order.ID }, Order);
            }

            _logger.LogInformation("User with UserID : {UserID}, Tried to Add New order, failed.", _BLorder.Order.UserID);
            return Conflict("Order cannot be Added due to business constraints.");
        }



        [HttpPut("{ID}", Name = "UpdateOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateOrder(int ID, [FromBody] OrderDTO requestedOrderDTO, [FromServices] IAuthorizationService authorizationService)
        {

            if (ID <= 0 || requestedOrderDTO.ID != ID)
            {
                return BadRequest($"Invalid ID {ID}");
            }


            bool IsFound = await _BLorder.GetOrderByID(ID);


            if (!IsFound)
                return NotFound("Order Not Found !");

            var success = await authorizationService.AuthorizeAsync(User, _BLorder.Order.UserID, "UserOwnerOrAdmin");

            if (!success.Succeeded)
            {

                var userId = GetJWTUserID();

                if (userId == -1)
                {
                    _logger.LogInformation("User with UserID : {UserID}, Tried to Update order with ID :{orderID} that is not belong to.", userId, ID);
                    return Forbid("This Content is Forbiden for you.");
                }else
                    _logger.LogInformation("Parsing UserID from JWT Failed, after User tried to Updaet order with ID : {orderID}do not belong to.", ID);
            }

            _BLorder.Order.ProductID = requestedOrderDTO.ProductID.Value;
            _BLorder.Order.Quantity = requestedOrderDTO.Quantity.Value;
            _BLorder.Order.OrderDate = requestedOrderDTO.OrderDate.Value;

            if (await _BLorder.Save())
            {
                _logger.LogInformation("User with UserID : {UserID}, Update order with Id = {orderID}, Successefully.", _BLorder.Order.UserID, _BLorder.Order.ID);
                return Ok(requestedOrderDTO);
            }

            _logger.LogInformation("User with UserID : {UserID}, Tried to Add New order, failed.", _BLorder.Order.UserID);
            return Conflict("Order cannot be Updated due to business constraints.");
        }



    }
}
