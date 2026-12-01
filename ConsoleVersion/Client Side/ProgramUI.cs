using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using ClientSideManagment.Orders.Interface;
using ClientSideManagment.Orders.Orders_httpRequests;
using Microsoft.Extensions.Http;
using ClientSideManagment.Products.Interface;
using ClientSideManagment.Products_httpRequests;
using ClientSideManagment.Screens;
using ClientSideManagment.UIHelpers;
using ClientSideManagment.User.Interface;
using ClientSideManagment.User.User_httpRequests;
using ClientSideManagment.UserManagement.Interface;
using ClientSideManagment.UserManagement;


namespace ClientSideManagment
{

    public class ConsoleApp 
    {
        static ProductScreen product;
        static OrderScreen order;
        static UserScreen user;
        static UserManagmentScreen userManagment;

        static ServiceProvider serviceProvider;
        static async Task Main()
        {
            await setMiddleWare();

            await startTheApp();
        }

        private static async Task setMiddleWare()
        {
            var services = new ServiceCollection();

            services.AddTransient<AuthHandler>();

            services.AddHttpClient("ApiClient", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7265/api/");
            });

            // Register all APIs with typed HttpClient
            services.AddHttpClient<IUser, UserApi>(c =>
                c.BaseAddress = new Uri("https://localhost:7265/api/Auth/"))
                .AddHttpMessageHandler<AuthHandler>();

            services.AddHttpClient<IProduct, ProductApi>(c =>
                c.BaseAddress = new Uri("https://localhost:7265/api/Products/"))
                .AddHttpMessageHandler<AuthHandler>();

            services.AddHttpClient<IOrder, OrderApi>(c =>
                c.BaseAddress = new Uri("https://localhost:7265/api/Orders/"))
                .AddHttpMessageHandler<AuthHandler>();

            services.AddHttpClient<IUserManagement, UserManagementApi>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7265/api/Users/");
            }).AddHttpMessageHandler<AuthHandler>();


            // Build DI container
            serviceProvider = services.BuildServiceProvider();

        }


        private static async Task startTheApp()
        {
            var _User = serviceProvider.GetRequiredService<IUser>();
            var _Product = serviceProvider.GetRequiredService<IProduct>();
            var _Order = serviceProvider.GetRequiredService<IOrder>();
            var _UserManagent = serviceProvider.GetRequiredService<IUserManagement>();

            product = new ProductScreen(_Product);
            order = new OrderScreen(_Order);
            user = new UserScreen(_User);
            userManagment = new UserManagmentScreen(_UserManagent);

            await startApp();
            
        }

        static async Task startApp()
        {
            if (await user.login())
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
            Console.WriteLine("5) Browse Users");
            Console.WriteLine("6) Log Out");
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
                case 5:
                    {
                        await userManagment.ShowAll();

                        break;
                    } // later add all user managment
                case 6:
                    {
                        await user.Logout();

                        Console.Clear();
                        await startApp();
                        return;
                    }
                default:
                    {
                        break;
                    }
            }

            ConsoleUI.EnterAKeyToGoBack();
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

            ConsoleUI.EnterAKeyToGoBack();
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
            Console.WriteLine("5) Browse My Orders");
            Console.WriteLine("6) Return Back");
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
                case 5: // my orders
                    {
                        Console.Clear();
                        await order.ShowAllMyOrders();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }


            ConsoleUI.EnterAKeyToGoBack();
            Console.Clear();
            await showScreenOptions();
        }

    }
}