using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Products.Interface;
using ClientSideManagment.Products;
using static ClientSideManagment.ConsoleApp;

namespace ClientSideManagment.Products_httpRequests
{
    public class ProductApi : IProduct
    {

        static HttpClient _productsClient;
        public ProductApi(HttpClient http)
        {
            _productsClient = http;
        }

        public async Task<Result<List<ProductDTO>>> GetAllProducts()
        {

            var result = new Result<List<ProductDTO>>();
            try
            {
                var response = await _productsClient.GetAsync("All");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<List<ProductDTO>>();
                    result.Success = true;
                    result.Message = "Products Found .";
                    result.ErrorCode = Result<List<ProductDTO>>.enErrorCode.None;

                }
                else
                {
                    result.Success = false;
                    result.Message = "No Product Found !";
                    result.ErrorCode = Result<List<ProductDTO>>.enErrorCode.NotFound;

                }



            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "No Product Found.";
                result.ErrorCode = Result<List<ProductDTO>>.enErrorCode.ValidationFailed;

            }

            return result;

        }

        public async Task<Result<int>> AddNewProduct(ProductDTO product)
        {
            var result = new Result<int>();
            try
            {

                var response = await _productsClient.PostAsJsonAsync("", product);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadFromJsonAsync<ProductDTO>();

                    if (content != null && content.ProductID.HasValue)
                    {
                        result.Success = true;
                        result.Data = content.ProductID.Value;
                        result.Message = "Product created successfully.";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "Product creation failed: response content is empty.";
                        result.ErrorCode = Result<int>.enErrorCode.ValidationFailed;
                    }


                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    result.Success = false;
                    result.Data = -1;
                    result.Message = "Adding Product failed due to Invalid Access";
                    result.ErrorCode = Result<int>.enErrorCode.Forbidden;
                }
                else
                {
                    result.Success = false;
                    result.Message = $"Product creation failed: {response.ReasonPhrase}";
                    result.ErrorCode = Result<int>.enErrorCode.Conflict;
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Exception: {ex.Message}";
                result.ErrorCode = Result<int>.enErrorCode.ValidationFailed;
            }

            
                return result;

        }
        public async Task<Result<ProductDTO>> GetProductByID(int ID)
        {

            Result < ProductDTO > result = new Result<ProductDTO>();
            try
            {
                var response = await _productsClient.GetAsync($"{ID}");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<ProductDTO>();
                    result.Success = true;
                    result.Message = "Product Found .";
                    result.ErrorCode = Result<ProductDTO>.enErrorCode.None;

                }else
                {
                    result.Success = false;
                    result.Message = "Product Not Found !";
                    result.ErrorCode = Result<ProductDTO>.enErrorCode.NotFound;

                }



            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "No Product Found .";
                result.ErrorCode = Result<ProductDTO>.enErrorCode.ValidationFailed;

            }

            return result;

        }
        public async Task<Result<bool>> DeleteProduct(int ID)
        {
            Result<bool> result = new Result<bool>();


            try
            {
                var response = await _productsClient.DeleteAsync($"{ID}");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = true;
                    result.Success = true;
                    result.Message = "Product Deleted Successfuly .";
                    result.ErrorCode = Result<bool>.enErrorCode.None;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    result.Success = false;
                    result.Data = false;
                    result.Message = "Product Not Found !";
                    result.ErrorCode = Result<bool>.enErrorCode.NotFound;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    result.Success = false;
                    result.Data = false;
                    result.Message = "Deleting Product failed due to Bad Request";
                    result.ErrorCode = Result<bool>.enErrorCode.ValidationFailed;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    result.Success = false;
                    result.Data = false;
                    result.Message = "Deleting Product failed due to Invalid Access";
                    result.ErrorCode = Result<bool>.enErrorCode.Forbidden;
                }

            }
            catch (Exception ex)
            {
                result.Data = false;
                result.Success = false;
                result.Message = "deleting Product failed due to Conflict";
                result.ErrorCode = Result<bool>.enErrorCode.Conflict;
            }

            return result;


        }
        public async Task<Result<ProductDTO>> UpdateProduct(ProductDTO product)
        {
            Result<ProductDTO> result = new Result<ProductDTO>();

            try
            {
                var response = await _productsClient.PutAsJsonAsync<ProductDTO>($"{product.ProductID}",product);

                if(response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<ProductDTO>();
                    result.Success= true;
                    result.Message = "Product Updated Successfuly .";
                    result.ErrorCode = Result<ProductDTO>.enErrorCode.None;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    result.Success = false;
                    result.Message = "Product Not Found !";
                    result.ErrorCode = Result<ProductDTO>.enErrorCode.NotFound;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    result.Success = false;
                    result.Message = "Updating Product failed due to Bad Request";
                    result.ErrorCode = Result<ProductDTO>.enErrorCode.ValidationFailed;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    result.Success = false;
                    result.Data = null;
                    result.Message = "Updating Product failed due to Invalid Access";
                    result.ErrorCode = Result<ProductDTO>.enErrorCode.Forbidden;
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Updating Product failed due to Conflict";
                result.ErrorCode = Result<ProductDTO>.enErrorCode.Conflict;
            }

            return result;

        }

        public async Task<Result<bool>> UpdateProductStock(int ID, int Stock)
        {
            Result<bool> result = new Result<bool>();

            try
            {
                var response = await _productsClient.PutAsJsonAsync($"{ID}/Stock", Stock );

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<bool>();
                    result.Success = true;
                    result.Message = "Product Stock Updated Successfuly .";
                    result.ErrorCode = Result<bool>.enErrorCode.None;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    result.Success = false;
                    result.Message = "Product Not Found !";
                    result.ErrorCode = Result<bool>.enErrorCode.NotFound;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    result.Success = false;
                    result.Message = "Updating Product Stock failed due to Bad Request";
                    result.ErrorCode = Result<bool>.enErrorCode.ValidationFailed;
                }

                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    result.Success = false;
                    result.Data = false;
                    result.Message = "Updating Product Stock failed due to Invalid Access";
                    result.ErrorCode = Result<bool>.enErrorCode.Forbidden;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Updating Product Stock failed due to Conflict";
                result.ErrorCode = Result<bool>.enErrorCode.Conflict;
            }

            return result;

        }



    }
}
