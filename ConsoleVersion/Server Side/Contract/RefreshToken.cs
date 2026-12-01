using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class RefreshToken
    {
        public int UserID {  get; set; }
        public string refreshToken { get; set; }
        public DateTime expiresAt { get; set; }


    }
}
