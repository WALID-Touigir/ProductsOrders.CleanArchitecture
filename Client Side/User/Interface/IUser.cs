using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Orders;
using ClientSideManagment.User.Models;

namespace ClientSideManagment.User.Interface
{
    public interface IUser
    {
        Task<Result<TokenRespond>> TryToRefreshToken();
        Task<Result<TokenRespond>> Login(string UserName, string password);
        Task<Result<bool>> Logout();



    }
}
