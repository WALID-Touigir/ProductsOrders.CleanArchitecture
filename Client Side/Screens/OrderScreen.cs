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
                return;
            }

            foreach (var order in result.Data)
                ConsoleUI.PrintOrder(order);
            ConsoleUI.EnterAKeyToGoBack();

        }

        public async Task AddNewOrder()
        {
            Console.Clear();
            ConsoleUI.Header("Add New Order");

            OrderDTO order = ConsoleUI.ReadOrderInfo();

            if (!InputReader.Confirm("Are you sure you want to Add This Order ? "))
                ConsoleUI.EnterAKeyToGoBack();

            var result = await _OrderApi.AddNewOrder(order);

            if (result.Success)
                Console.WriteLine("Order Added Successfulyy with ID = "+ result.Data);
            else
                Console.WriteLine(result.Message);
            ConsoleUI.EnterAKeyToGoBack();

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
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }
            ConsoleUI.PrintOrder(order.Data);

            if (!InputReader.Confirm("\nAre you sure you want to Update This Order ? "))
                ConsoleUI.EnterAKeyToGoBack();

            var newOrderInfo = ConsoleUI.ReadOrderInfo();
            newOrderInfo.ID = order.Data.ID.Value;

            var result = await _OrderApi.UpdateOrder(newOrderInfo);

            ConsoleUI.ShowResult(result, "Order Updated successfully");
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
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }
            ConsoleUI.PrintOrder(order.Data);

            ConsoleUI.EnterAKeyToGoBack();
      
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
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }

            ConsoleUI.PrintOrder(order.Data);

            if (!InputReader.Confirm("\nAre you sure you want to Delete This Order ? "))
                ConsoleUI.EnterAKeyToGoBack();

            var result = await _OrderApi.DeleteOrder(order.Data.ID.Value);

            ConsoleUI.ShowResult(result, "Order Deleted successfully");
            ConsoleUI.EnterAKeyToGoBack();

        }


    }
}
