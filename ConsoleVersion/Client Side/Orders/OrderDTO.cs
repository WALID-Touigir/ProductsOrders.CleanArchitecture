using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Products;

namespace ClientSideManagment.Orders
{

    public class OrderDTO
    {

        public int? ID { get; set; }
        public int? ProductID { get; set; }
        public int? Quantity { get; set; }
        public DateTime? OrderDate { get; set; }
        public ProductDTO? ProductInfo { get; set; }
    }
}
