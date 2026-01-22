using System.Linq;
using API_Management.Models;
using BL_ProductsManagement;
using BusinessLayer_Management;
using Contract;
using DataAccess_Managment;
using Microsoft.AspNetCore.Mvc;

namespace API_Management.Controllers
{

    [ApiController]
    [Route("api/Orders")]
    public class OrderController : Controller
    {
        private clsOrder _BLorder;

        public OrderController(clsOrder order)
        {
            _BLorder = order;
            _BLorder.Order = new Order();
            _BLorder.Product = new Product();
        }



        [HttpGet("All", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
                return Ok();
        }


        [HttpGet("{ID}", Name = "GetOrderByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OrderDTO>> GetOrderByID(int ID)
        {
            if (ID <= 0)
            {
                return BadRequest($"Invalid ID {ID}");
            }

            var order = await _BLorder.GetOrderByID(ID);

            if (order != null)
            {
                OrderDTO orderDTO = new OrderDTO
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

                };

                return Ok(orderDTO);
            }
            else
                return NotFound("Data was Not Found !");
        }




        [HttpDelete("{ID}", Name = "DeleteOrder")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteOrder(int ID)
        {
            if (ID < 0)
            {
                return BadRequest($"Invalid ID {ID}");
            }
            bool result = false;
            var order = await _BLorder.GetOrderByID(ID);

            if (order != null)
            {
                result = await order.Delete();
                if (result)
                    return NoContent();
                else
                    return Conflict("Order cannot be deleted due to business constraints.");

            }

            return NotFound("Order Not Found");
        }





        [HttpPost(Name = "AddNewOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddNewOrder([FromBody] OrderDTO Order)
        {

            if (Order == null)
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
                Order.ID = _BLorder.Order.ID;
                return CreatedAtRoute("GetProductByID", new { id = Order.ID }, Order);
            }

            return Conflict("Order cannot be Added due to business constraints.");
        }



        [HttpPut("{ID}", Name = "UpdateOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateOrder(int ID, [FromBody] OrderDTO requestedOrderDTO)
        {

            if (ID <= 0 || requestedOrderDTO.ID != ID)
            {
                return BadRequest($"Invalid ID {ID}");
            }


            clsOrder UpdatedOrder = await _BLorder.GetOrderByID(ID);


            if (UpdatedOrder == null)
                return NotFound("Order Not Found !");

            UpdatedOrder.Order.ProductID = requestedOrderDTO.ProductID.Value;
            UpdatedOrder.Order.Quantity = requestedOrderDTO.Quantity.Value;
            UpdatedOrder.Order.OrderDate = requestedOrderDTO.OrderDate.Value;

            if (await UpdatedOrder.Save())
            {
                return Ok(requestedOrderDTO);
            }

            return Conflict("Order cannot be Updated due to business constraints.");
        }



    }
}
