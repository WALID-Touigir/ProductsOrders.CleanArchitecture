using System.Linq;
using Contract;
using DataAccess_Managment;

namespace BL_ProductsManagement
{
    public class clsProduct : Product
    {
        enum enMode { AddNew , Update}

        enMode _Mode;

        private readonly clsProductData _productData;

        public clsProduct(string connString)
        {
            _productData = new clsProductData(connString);
             this.ProductID = -1;
            _Mode = enMode.AddNew;
        }

        private clsProduct(clsProductData productData, int productID, string name, double price, int stock)
        {

            _productData = productData;
            this.ProductID = productID;
            this.Name = name;
            this.Price = price;
            this.Stock = stock;

            _Mode = enMode.Update;


        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _productData.GetAllProducts();
        }


        public async Task<clsProduct> GetProductByID(int ID)
        {
            
            Product product = await _productData.GetProductByID(ID);

            if (product != null)
                return new clsProduct(_productData, product.ProductID,product.Name, product.Price, product.Stock);
            else
                return null;
        }


        private async Task<bool> AddNewProduct()
        {

            if(this.Price < 0 || this.Stock < 0 || string.IsNullOrEmpty(this.Name))
            {
                clsLogEvent.LogEvent("AddNew fct BL");
                return false;
            }

            this.ProductID = await _productData.AddNewProduct(new Product { ProductID = this.ProductID, Name = this.Name, Price = this.Price, Stock = this.Stock });

            if (this.ProductID != -1)
                return true;
            else
                return false;
        }



        private async Task<bool> UpdateProduct()
        {

            if (this.ProductID == -1 || string.IsNullOrEmpty(this.Name) || Stock <0)
            {
                return false;
            }

            return await _productData.UpdateProduct(new Product { ProductID = this.ProductID, Name = this.Name, Price = this.Price, Stock = this.Stock });
        }


        private void ResetDataFromMemory()
        {
            this.ProductID = -1;
            this.Name = "";
            this.Price = - 1; 
            this.Stock = - 1;

            _Mode = enMode.AddNew;

        }
        public async Task<bool> Delete()
        {
            var result =  await _productData.DeleteProduct(this.ProductID);

            if(result == true)
            {
                ResetDataFromMemory();
                return true;

            }else
                return false;
        }

        public async Task<bool> Save()
        {
            bool flage = false;
            switch (_Mode)
            {
                case enMode.AddNew:
                {
                    flage = await AddNewProduct();
                    _Mode = enMode.Update;
                    break;
                }
                case enMode.Update:
                {
                    flage = await UpdateProduct();
                    break;
                }
            }

            return flage;

        }


    }
}
