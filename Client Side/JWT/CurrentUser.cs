using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientSideManagment.JWT
{
    public static class CurrentUser
    {

        public  static int ID { get; set; }
        public static string UserName { get; set; }
        public static string Role { get; set; }

        public static bool IsAdmine()
        {
            return CurrentUser.Role == "Admin";
        }


    }
}
