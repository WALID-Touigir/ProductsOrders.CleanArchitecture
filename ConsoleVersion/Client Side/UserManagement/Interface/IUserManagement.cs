using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.User.Models;

namespace ClientSideManagment.UserManagement.Interface
{
    public interface IUserManagement // later add all user managment
    {
        Task<Result<List<UserDTO>>> GetAllUsers();
    }
}
