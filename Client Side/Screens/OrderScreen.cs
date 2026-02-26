using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Products.Interface;
using ClientSideManagment.Products;
using ClientSideManagment.UIHelpers;
using ClientSideManagment.Orders.Interface;
using ClientSideManagment.Orders;
using ClientSideManagment.JWT;

namespace ClientSideManagment.Screens
{
    internal class OrderScreen
    {
        private readonly IOrder _OrderApi;

        public OrderScreen(IOrder orderApi)
        {
            _OrderApi = orderApi;
        }

        
        
        public async Task ShowAll()
        {
            ConsoleUI.Header("All Orders");


            var result = await _OrderApi.GetAllOrders();

            if (!result.Success)
            {
                ConsoleUI.Error(result.Message);
            }
            else
            foreach (var order in result.Data)
                ConsoleUI.PrintOrder(order);

        }

       

        public async Task ShowAllMyOrders()
        {
            ConsoleUI.Header("All My Orders");

            var result = await _OrderApi.GetAllMyOrders();

            if (!result.Success)
            {
                ConsoleUI.Error(result.Message);
            } else
            foreach (var order in result.Data)
                ConsoleUI.PrintOrder(order);

        }

        public async Task AddNewOrder()
        {
            Console.Clear();
            ConsoleUI.Header("Add New Order");


            OrderDTO order = ConsoleUI.ReadNewOrderInfo();

            if (!InputReader.Confirm("Are you sure you want to Add This Order ? "))
            {
                return;
            }

            var result = await _OrderApi.AddNewOrder(order);

            if (result.Success)
                Console.WriteLine("Order Added Successfulyy with ID = "+ result.Data);
            else
                Console.WriteLine(result.Message);

        }
        public async Task UpdateOrder()
        {
            Console.Clear();
            ConsoleUI.Header("Update Order");

            

            Result<OrderDTO> order;
            while (true)
            {
                int id = InputReader.ReadInt("Enter Order ID: ");
                order = await _OrderApi.GetOrderByID(id);

                if (order.Success)
                    break;
                else
                {
                    Console.WriteLine(order.Message);
                    return;
                }
            }
            ConsoleUI.PrintOrder(order.Data);

            if (!InputReader.Confirm("\nAre you sure you want to Update This Order ? "))
                return;
            

            var newOrderInfo = ConsoleUI.ReadOrderInfo();
            newOrderInfo.ID = order.Data.ID.Value;

            var result = await _OrderApi.UpdateOrder(newOrderInfo);


            if(result.Success)
            {
                ConsoleUI.ShowResult(result, "Order Updated successfully");
            }
            else
                ConsoleUI.HandleResult<OrderDTO>(result, result.Message);

        }

        public async Task FindOrder()
        {
            Console.Clear();
            ConsoleUI.Header("Find Order");
            Result<OrderDTO> order;
            while (true)
            {
                int id = InputReader.ReadInt("Enter Order ID: ");
                order = await _OrderApi.GetOrderByID(id);

                if (order.Success)
                    break;
                else
                {
                    Console.WriteLine(order.Message);
                    return;
                }
            }

            if (order.Success)
            {
                ConsoleUI.PrintOrder(order.Data);
            }
            else
                ConsoleUI.HandleResult<OrderDTO>(order, order.Message);

        }

        public async Task DeleteOrder()
        {
            Console.Clear();
            ConsoleUI.Header("Delete Order");



            Result<OrderDTO> order;
            while (true)
            {
                int id = InputReader.ReadInt("Enter a Order ID: ");
                order = await _OrderApi.GetOrderByID(id);

                if (order.Success)
                    break;
                else
                {
                    Console.WriteLine(order.Message);
                    return;
                }
            }

            ConsoleUI.PrintOrder(order.Data);

            if (!InputReader.Confirm("\nAre you sure you want to Delete This Order ? "))
            {
                return;
            }

            var result = await _OrderApi.DeleteOrder(order.Data.ID.Value);

            if (result.Success)
            {
                ConsoleUI.ShowResult(result, "Order Deleted successfully");
            }
            else
                ConsoleUI.HandleResult<bool>(result, result.Message);


        }


    }
}
