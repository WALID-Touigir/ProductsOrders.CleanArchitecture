using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Products;
using static ClientSideManagment.ConsoleApp;

namespace ClientSideManagment.Orders.Interface
{
    public interface IOrder
    {
        Task<Result<List<OrderDTO>>> GetAllOrders();
        Task<Result<List<OrderDTO>>> GetAllMyOrders();
        Task<Result<OrderDTO>> GetOrderByID(int ID);
        Task<Result<int>> AddNewOrder(OrderDTO product);
        Task<Result<OrderDTO>> UpdateOrder(OrderDTO product);
        Task<Result<bool>> DeleteOrder(int ID);



    }
}
