using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientSideManagment.JWT
{
    public static class Token
    {
        public static string AccessToken { get; set; } = string.Empty;
        public static string RefreshToken { get; set; } = string.Empty;
        public static string UserName { get; set; } = string.Empty;


        public static void StoreTokensWithUserName(string accessToken, string refreshToken, string userName)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            UserName = userName;
        }
        public static void logout()
        {
            AccessToken = "";
            RefreshToken = "";
            UserName = "";
        }
    }
}
