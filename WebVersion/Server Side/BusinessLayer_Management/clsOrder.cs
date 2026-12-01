using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using BL_ProductsManagement;
using Contract;
using DataAccess_Managment;

namespace BusinessLayer_Management
{
    public class clsOrder : OrderWithProductDTO
    {
        enum enMode { AddNew, Update }
        enMode _Mode;

        private readonly clsOrderData _orderData;
        private readonly clsProductData _productData;

        public clsOrder(string connString)
        {
            _orderData = new clsOrderData(connString);
            _productData = new clsProductData(connString);
            _Mode = enMode.AddNew;
        }


        public async Task<(int, int)> GetOrdersSummary(int userID)
        {
            return await _orderData.GetOrdersSummary(userID);
        }
        public async Task<List<OrderWithProductDTO>> GetAllOrdersWithProducts()
        {
            return await _orderData.GetAllOrdersWithProducts();
        }
        public async Task<List<OrderWithProductDTO>> GetAllUserOrders(int userID)
        {
            return await _orderData.GetAllUserOrders(userID);
        }
        public async Task<List<Order>> GetAllOrders()
        {
            return await _orderData.GetAllOrders();
        }

        /// <summary>
        /// If the OrderInfo with the param ID Exist this method update the object info according to it and return true, else return false.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns>returns true if the Order exist, else false.</returns>
        public async Task<bool> GetOrderByID(int ID)
        {

            OrderWithProductDTO orderInfo = await _orderData.GetOrderInfoByID(ID);

            if(orderInfo!= null && orderInfo.Order != null && orderInfo.Product != null)
            {
                this.Order = orderInfo.Order;
                this.Product = orderInfo.Product;

                _Mode = enMode.Update;
                return true;
            }

            _Mode = enMode.AddNew;

            return false;
        }
        private async Task<bool> AddNewOrder()
        {

            if (this.Order.ProductID < 0 || this.Order.UserID < 0)
            {
                return false;
            }

            var stock = await _productData.GetProductByID(Order.ProductID);

            if (this.Order.Quantity > stock.Stock)
                return false;
            


            this.Order.ID = await _orderData.AddNewOrder(GetOrderInfo());
            if (this.Order.ID != -1)
                return true;
            else
                return false;

        }

        private async Task<bool> UpdateOrder()
        {

            if (this.Product == null || this.Order.ID == -1 || this.Product.ProductID == -1 || this.Order.ProductID < 0 || this.Order.UserID < 0)
                return false;
            

            if(string.IsNullOrEmpty(Product.Name) || Product.Stock <0 )
                return false;

            if (this.Order.Quantity > this.Product.Stock)
                return false;

            bool result = await _orderData.UpdateOrder(GetOrderInfo());

            return result;
        }
        private Order GetOrderInfo()
        {
            return new Order
            {
                ID = Order.ID,
                UserID = Order.UserID,
                ProductID = Order.ProductID,
                Quantity = Order.Quantity,
                OrderDate = Order.OrderDate
            };
        }

        private void ResetDataFromMemory()
        {
            Order = new Order();
            Product = new Product();
            _Mode = enMode.AddNew;

        }
        public async Task<bool> Delete()
        {
            var result = await _orderData.DeleteOrder(Order.ID);

            if (result == true)
            {

                ResetDataFromMemory();
                return true;

            }
            else
                return false;
        }
        public async Task<bool> Save()
        {
            bool flage = false;

            if(_Mode ==  enMode.AddNew)
            {
                flage = await AddNewOrder(); 
                _Mode = enMode.Update;
                return flage;
            }

            flage = await UpdateOrder();
              

            return flage;

        }




    }
}

