using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientSideManagment.User.Models
{
    public class TokenRequest
    {
        public string refreshToken { get; set; } = string.Empty;
        public string userName { get; set; } = string.Empty;

        
    }
}
