using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientSideManagment.Products;
using ClientSideManagment.Products.Interface;
using ClientSideManagment.UIHelpers;

namespace ClientSideManagment.Screens
{
    public class ProductScreen
    {
        private readonly IProduct _productApi;

        public ProductScreen(IProduct productApi)
        {
            _productApi = productApi;
        }

        public async Task ShowAll()
        {
            ConsoleUI.Header("All Products");

            var result = await _productApi.GetAllProducts();

            if (!result.Success)
            {
                ConsoleUI.Error(result.Message);
                return;
            }

            foreach (var p in result.Data)
                ConsoleUI.PrintProduct(p);
            ConsoleUI.EnterAKeyToGoBack();
        }

        public async Task AddNewProduct()
        {
            Console.Clear();
            ConsoleUI.Header("Add New Product");

            ProductDTO product = ConsoleUI.ReadProductInfo();

            if (!InputReader.Confirm("Are you sure you want to Add This Product ? "))
                ConsoleUI.EnterAKeyToGoBack();

            var result = await _productApi.AddNewProduct(product);

            ConsoleUI.ShowResult(result, "Product added successfully");
            ConsoleUI.EnterAKeyToGoBack();
        }
        public async Task UpdateProduct()
        {
            Console.Clear();
            ConsoleUI.Header("Update Product");
            Result<ProductDTO> product;
            while (true)
            {
                int id = InputReader.ReadInt("Enter a Product ID: ");
                product = await _productApi.GetProductByID(id);

                if (product.Success)
                    break;
                else
                {
                    Console.WriteLine(product.Message);
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }
            ConsoleUI.PrintProduct(product.Data);

            if (!InputReader.Confirm("\nAre you sure you want to Update This Product ? "))
               ConsoleUI.EnterAKeyToGoBack();

            var newProductInfo = ConsoleUI.ReadProductInfo();
            newProductInfo.ProductID = product.Data.ProductID.Value;

            var result = await _productApi.UpdateProduct(newProductInfo);

            ConsoleUI.ShowResult(result, "Product Updated successfully");
            ConsoleUI.EnterAKeyToGoBack();

        }

        public async Task FindProduct()
        {
            Console.Clear();
            ConsoleUI.Header("Find Product");
            Result<ProductDTO> product;
            while (true)
            {
                int id = InputReader.ReadInt("Enter Product ID: ");
                product = await _productApi.GetProductByID(id);

                if (product.Success)
                    break;
                else
                {
                    Console.WriteLine(product.Message);
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }
            ConsoleUI.PrintProduct(product.Data);

            ConsoleUI.EnterAKeyToGoBack();
;
        }

        public async Task UpdateProductStock()
        {
            Console.Clear();
            ConsoleUI.Header("Update Product Stock");
            Result<ProductDTO> product;
            while (true)
            {
                int id = InputReader.ReadInt("Enter a Product ID: ");
                product = await _productApi.GetProductByID(id);

                if (product.Success)
                    break;
                else
                {
                    Console.WriteLine(product.Message);
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }

            if (!InputReader.Confirm("Are you sure you want to Update Stock of This Product ? "))
                ConsoleUI.EnterAKeyToGoBack();

            product.Data.Stock = InputReader.ReadInt("Enter the new Stock : ");
            

            var result = await _productApi.UpdateProductStock(product.Data.ProductID.Value, product.Data.Stock.Value);

            ConsoleUI.ShowResult(result, "Stock Updated successfully");
            ConsoleUI.EnterAKeyToGoBack();

        }

        public async Task DeleteProduct()
        {
            Console.Clear();
            ConsoleUI.Header("Delete Product");
            Result<ProductDTO> product;
            while (true)
            {
                int id = InputReader.ReadInt("Enter a Product ID: ");
                product = await _productApi.GetProductByID(id);

                if (product.Success)
                    break;
                else
                {
                    Console.WriteLine(product.Message);
                    ConsoleUI.EnterAKeyToGoBack();
                    return;
                }
            }

            ConsoleUI.PrintProduct(product.Data);

            if (!InputReader.Confirm("\nAre you sure you want to Delete This Product ? "))
                ConsoleUI.EnterAKeyToGoBack();

            var result = await _productApi.DeleteProduct(product.Data.ProductID.Value);
            ConsoleUI.ShowResult(result, "Product Deleted successfully");
            ConsoleUI.EnterAKeyToGoBack();


        }


    }
}
