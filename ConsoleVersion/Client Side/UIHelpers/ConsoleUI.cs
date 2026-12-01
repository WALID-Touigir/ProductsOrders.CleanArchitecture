using ClientSideManagment.Orders;
using ClientSideManagment.Products;
using ClientSideManagment.User.Models;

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

        public static void PrintNoAccess()
        {
            Console.WriteLine("You don't have Access.");
            Console.WriteLine("_______________________________");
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
            Console.WriteLine($"Date : " + order.OrderDate.Value.ToString("dd/MM/yyyy - HH:mm:ss"));
            Console.WriteLine("----------------------------------------");
        }
        public static void PrintUser(UserDTO user)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"ID: {user.ID}");
            Console.WriteLine($"UserName: {user.UserName}");
            Console.WriteLine($"Role: {user.Role}");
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


        public static OrderDTO ReadNewOrderInfo()
        {
            Console.WriteLine("Enter Order Info :");
            Console.WriteLine("--------------------");

            int productID = InputReader.ReadInt("Enter Product ID : ");
            int quantity = InputReader.ReadInt("Enter Product Quantity : ");
            Console.WriteLine("--------------------");

            return new OrderDTO { ID = -1, ProductID = productID, Quantity = quantity, OrderDate = DateTime.UtcNow };
        }

        public static void ShowResult<T>(Result<T> result, string successMessage)
        {
            if (result.Success)
                Console.WriteLine(successMessage);
            else
                Error(result.Message);
        }



        public static void HandleResult<T>(Result<T> result, string successMessage)
        {
            if (result.Success)
            {
                ConsoleUI.ShowResult(result, successMessage);
            }
            else
            {
                PrintTheCause(result.ErrorCode.Value);
            }
        }
        public static void PrintTheCause<T>(Result<T>.enErrorCode errorCode)
        {
            switch (errorCode)
            {
                case Result<T>.enErrorCode.NotFound:
                    ConsoleUI.Error("Product not found.");
                    break;

                case Result<T>.enErrorCode.Unauthorized:
                    ConsoleUI.Error("Unauthorized action.");
                    break;

                case Result<T>.enErrorCode.ValidationFailed:
                    ConsoleUI.Error("Invalid product data.");
                    break;

                case Result<T>.enErrorCode.Forbidden:
                    ConsoleUI.Error("You Don't have access.");
                    break;
                default:
                    ConsoleUI.Error("Unexpected error occurred.");
                    break;
            }
        }

    }

}
