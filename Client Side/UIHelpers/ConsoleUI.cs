using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Products;
using ClientSideManagment.Orders;

namespace ClientSideManagment.UIHelpers
{
    public static class ConsoleUI
    {
        public static void Header(string title)
        {
            Console.Clear();
            Console.WriteLine("======================================================");
            Console.WriteLine($"\t\t{title}");
            Console.WriteLine("======================================================");
        }

        public static void Error(string message)
        {
            Console.WriteLine($"{message}");
        }
        public static void EnterAKeyToGoBack()
        {
            Console.WriteLine("Enter A Key To Go Back : ");
            Console.ReadKey();
        }

        public static void PrintProduct(ProductDTO p)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"ID: {p.ProductID}");
            Console.WriteLine($"Name: {p.Name}");
            Console.WriteLine($"Price: {p.Price}");
            Console.WriteLine($"Stock: {p.Stock}");
            Console.WriteLine("----------------------------------------");
        }


        public static void PrintOrder(OrderDTO order)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"ID: {order.ID}");
            Console.WriteLine($"ProductID: {order.ProductID}");
            Console.WriteLine($"Product Name: {order.ProductInfo.Name}");
            Console.WriteLine($"Quantity: {order.Quantity}");
            Console.WriteLine($"Date : "+ order.OrderDate.Value.ToString("dd/MM/yyyy - HH:mm:ss"));
            Console.WriteLine("----------------------------------------");
        }

        public static ProductDTO ReadProductInfo()
        {
            Console.WriteLine("Enter Product Info :");
            Console.WriteLine("--------------------");

            string ProductName = InputReader.ReadString("Enter Product Name: ");
            double ProductPrice = InputReader.ReadDouble("Enter Product Price: ");
            int ProductStock = InputReader.ReadInt("Enter Product Stock: ");
            Console.WriteLine("--------------------");

            return new ProductDTO { Name = ProductName, Price = ProductPrice, Stock = ProductStock };
        }


        public static OrderDTO ReadOrderInfo()
        {
            Console.WriteLine("Enter Order Info :");
            Console.WriteLine("--------------------");

            int OrderID = InputReader.ReadInt("Order ID : ");
            int productID = InputReader.ReadInt("Enter Product ID : ");
            int quantity = InputReader.ReadInt("Enter Product Quantity : ");
            Console.WriteLine("--------------------");

            return new OrderDTO { ID = OrderID, ProductID = productID, Quantity = quantity, OrderDate = DateTime.UtcNow };
        }

        public static void ShowResult<T>(Result<T> result, string successMessage)
        {
            if (result.Success)
                Console.WriteLine(successMessage);
            else
                Error(result.Message);
        }
    }

}
