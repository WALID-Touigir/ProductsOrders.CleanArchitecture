using System.Diagnostics;
using ClientSideManagment.Orders;
using ClientSideManagment.Orders.Interface;
using ClientSideManagment.Orders.Orders_httpRequests;
using ClientSideManagment.Products;
using ClientSideManagment.Products.Interface;
using ClientSideManagment.Products_httpRequests;
using ClientSideManagment.Screens;
using ClientSideManagment.UIHelpers;


namespace ClientSideManagment
{

    public class ConsoleApp 
    {
        static ProductScreen product;
        static OrderScreen order;
        static async Task Main()
        {
            IProduct _Product = new ProductApi();
            IOrder _Order = new OrderApi();


            product = new ProductScreen(_Product);
            order = new OrderScreen(_Order);

            await showScreenOptions();
        }

        static async Task showScreenOptions()
        {
            Console.Clear();


            Console.WriteLine("=========================================================================");
            Console.WriteLine("\t\tClient Side Managment");
            Console.WriteLine("=========================================================================");

            Console.WriteLine("1) Browse Products");
            Console.WriteLine("2) Browse Orders");
            Console.WriteLine("3) Manage Products");
            Console.WriteLine("4) Manage Orders");
            Console.WriteLine("=========================================================================");
            Console.Write("Enter Your Choice : ");

            int key;
            if (!int.TryParse(Console.ReadLine(), out key))
                key = 4;


            switch (key)
            {
                case 1:
                    {
                        await product.ShowAll();
                        break;
                    }
                case 2:
                    {
                        await order.ShowAll();
                        break;
                    }
                case 3:
                    {
                        await ManageProducts(product);
                        break;
                    }
                case 4:
                    {
                        await ManageOrders();

                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            Console.Clear();
            await showScreenOptions();

        }
        private static async Task ManageProducts(ProductScreen product)
        {
            Console.Clear();


            Console.WriteLine("=========================================================================");
            Console.WriteLine("\t\tProducts Managment ");
            Console.WriteLine("=========================================================================");

            Console.WriteLine("1) Add New Product");
            Console.WriteLine("2) Update Product");
            Console.WriteLine("3) Delete Product");
            Console.WriteLine("4) Find Product");
            Console.WriteLine("5) Update Stock");
            Console.WriteLine("6) Return Back");
            Console.WriteLine("=========================================================================");
            Console.Write("Enter Your Choice : ");


            int key = InputReader.ReadInt("Enter your choice : ");

            switch (key)
            {
                case 1:
                    {
                        Console.Clear();
                        await product.AddNewProduct();
                        break;
                    }
                case 2:
                    {
                        Console.Clear();
                        await product.UpdateProduct();

                        break;
                    }
                case 3:
                    {
                        Console.Clear();
                        await product.DeleteProduct();

                        break;
                    }
                case 4:
                    {
                        Console.Clear();
                        await product.FindProduct();
                        break;
                    }
                case 5:
                    {
                        Console.Clear();
                        await product.UpdateProductStock();

                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            Console.Clear();
            await showScreenOptions();

        }

        private static async Task ManageOrders()
        {
            Console.Clear();


            Console.WriteLine("=========================================================================");
            Console.WriteLine("\t\tManagment Orders");
            Console.WriteLine("=========================================================================");

            Console.WriteLine("1) Add New Order");
            Console.WriteLine("2) Update Order");
            Console.WriteLine("3) Delete Order");
            Console.WriteLine("4) Find Order");
            Console.WriteLine("5) Return Back");
            Console.WriteLine("=========================================================================");
            Console.Write("Enter Your Choice : ");


            int key;
            if (!int.TryParse(Console.ReadLine(), out key))
                key = -1;

            switch (key)
            {
                case 1:
                    {
                        Console.Clear();
                        await order.AddNewOrder();
                        break;
                    }
                case 2:
                    {
                        Console.Clear();
                        await order.UpdateOrder();

                        break;
                    }
                case 3:
                    {
                        Console.Clear();
                        await order.DeleteOrder();
                        break;
                    }
                case 4:
                    {
                        Console.Clear();
                        await order.FindOrder();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }


            Console.Clear();
            await showScreenOptions();
        }

    }
}