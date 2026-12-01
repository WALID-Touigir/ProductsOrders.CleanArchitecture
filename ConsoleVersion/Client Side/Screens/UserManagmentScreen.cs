using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.JWT;
using ClientSideManagment.Products.Interface;
using ClientSideManagment.UIHelpers;
using ClientSideManagment.User.Models;
using ClientSideManagment.UserManagement.Interface;

namespace ClientSideManagment.Screens
{
    public class UserManagmentScreen
    {

        private readonly IUserManagement _userManagement;

        public UserManagmentScreen(IUserManagement userManagement)
        {
            _userManagement = userManagement;
        }

        public async Task ShowAll()
        {
            ConsoleUI.Header("All Users");
            
            var result = await _userManagement.GetAllUsers();

            if (result.Success)
            {
                foreach (var user in result.Data)
                    ConsoleUI.PrintUser(user);
            }
            else
                ConsoleUI.HandleResult<List<UserDTO>>(result, result.Message);


        }

    }
}
