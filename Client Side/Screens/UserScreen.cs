using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientSideManagment.JWT;
using ClientSideManagment.Orders.Orders_httpRequests;
using ClientSideManagment.UIHelpers;
using ClientSideManagment.User.Interface;
using ClientSideManagment.User.Models;

namespace ClientSideManagment.Screens
{
    public class UserScreen
    {
        IUser _User;
        public UserScreen(IUser user)
        {
            _User = user;
        }


        /// <summary>
        /// This Method login to the server and save tokens, and return true if the login success otherwise false.
        /// </summary>
        /// <returns>bolean</returns>
        public async Task<bool> login()
        {
            string userName = "", password = "";

            bool flag = true;
            do
            {
                Console.Clear();

                ConsoleUI.Header("Login Screen");

                Console.WriteLine("Enter Username : ");
                userName = Console.ReadLine();

                Console.WriteLine("Enter Password : ");
                password = Console.ReadLine();

                Console.WriteLine("==================================================");


                var result = await _User.Login(userName, password);
                flag = !result.Success;

                if (result.Success)
                {
                    if(result.Data != null)
                    {
                        Token.StoreTokensWithUserName(result.Data.accessToken, result.Data.refreshToken, userName);
                        return true;
                    }
                    else
                        return false;  // Log error Later
                }else
                {
                    Console.WriteLine(result.Message);
                    Console.WriteLine("Enter A key to try again.");
                    Console.ReadKey();

                }

            } while (flag);

            return false;
        }





        public async Task Logout()
        {

            var result = await _User.Logout();


            Token.logout();
            ConsoleUI.Header("Logged out Successfully !");

        }



    }
}
