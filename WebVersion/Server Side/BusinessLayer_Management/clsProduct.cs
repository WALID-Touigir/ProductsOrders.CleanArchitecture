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
        public async Task<(int TotalCount, List<Product> Products)> GetProductsPage(int pageNumber, int pageSize)
        {
            return await _productData.GetProductsPage(pageNumber,pageSize);
        }

        public async Task<Summary> GetProductsSummary()
        {
            return await _productData.GetProducsSummary();
        }

        /// <summary>
        /// if the Product with the param ID Exist this method update the object info according to it and return true else return false.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns>returns true if the Product exist, else false.</returns>
        public async Task<bool> GetProductByID(int ID)
        {
            
            Product product = await _productData.GetProductByID(ID);

            if (product != null)
            {
                this.ProductID = product.ProductID;
                this.Name = product.Name;
                this.Price = product.Price;
                this.Stock = product.Stock;

                _Mode = enMode.Update;

                return true;
            }
            else
                return false;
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
