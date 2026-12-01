using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.Orders.Interface;

namespace ClientSideManagment.Orders.Orders_httpRequests
{
    internal class OrderApi : IOrder
    {

        static HttpClient _ordersClient;
        public OrderApi(HttpClient http)
        {

            _ordersClient = http;


        }

        public async Task<Result<List<OrderDTO>>> GetAllOrders()
        {
            var result = new Result<List<OrderDTO>>();

            try
            {
                var response = await _ordersClient.GetAsync("All");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<OrderDTO>>();

                    result.Data = data ?? new List<OrderDTO>();
                    result.Success = true;
                    result.Message = "Orders Found.";
                    result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.None;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    result.Success = false;
                    result.Message = "No Orders Found.";
                    result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.NotFound;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    result.Success = false;
                    result.Message = "Unauthorized.";
                    result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.Unauthorized;
                }
                else
                {
                    result.Success = false;
                    result.Message = $"Server error: {response.StatusCode}";
                    result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.ServerError;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.Conflict;
            }

            return result;
        }
        public async Task<Result<List<OrderDTO>>> GetAllMyOrders()
        {

            var result = new Result<List<OrderDTO>>();
            try
            {
                var response = await _ordersClient.GetAsync("MyOrders");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<List<OrderDTO>>();
                    result.Success = true;
                    result.Message = "Orders Found .";
                    result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.None;

                }
                else
                {
                    result.Success = false;
                    result.Message = "No Order Found !";
                    result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.NotFound;

                }



            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "No Order Found.";
                result.ErrorCode = Result<List<OrderDTO>>.enErrorCode.ValidationFailed;

            }

            return result;

        }

        public async Task<Result<int>> AddNewOrder(OrderDTO order)
        {
            var result = new Result<int>();
            try
            {

                var response = await _ordersClient.PostAsJsonAsync("", order);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadFromJsonAsync<OrderDTO>();

                    if (content != null && content.ID.HasValue)
                    {
                        result.Success = true;
                        result.Data = content.ID.Value;
                        result.Message = "Order created successfully.";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "Order creation failed: response content is empty.";
                        result.ErrorCode = Result<int>.enErrorCode.ValidationFailed;
                    }


                }
                else
                {
                    result.Success = false;
                    result.Message = $"Order creation failed: {response.ReasonPhrase}";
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
        public async Task<Result<OrderDTO>> GetOrderByID(int ID)
        {

            Result<OrderDTO> result = new Result<OrderDTO>();
            try
            {
                var response = await _ordersClient.GetAsync($"{ID}");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<OrderDTO>();
                    result.Success = true;
                    result.Message = "Order Found.";
                    result.ErrorCode = Result<OrderDTO>.enErrorCode.None;

                }
                else
                {
                    result.Success = false;
                    result.Message = "Order Not Found !";
                    result.ErrorCode = Result<OrderDTO>.enErrorCode.NotFound;

                }



            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Order Not Found .";
                result.ErrorCode = Result<OrderDTO>.enErrorCode.ValidationFailed;

            }

            return result;

        }
        public async Task<Result<bool>> DeleteOrder(int ID)
        {
            Result<bool> result = new Result<bool>();


            try
            {
                var response = await _ordersClient.DeleteAsync($"{ID}");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = true;
                    result.Success = true;
                    result.Message = "Order Deleted Successfuly .";
                    result.ErrorCode = Result<bool>.enErrorCode.None;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    result.Success = false;
                    result.Data = false;
                    result.Message = "Order Not Found !";
                    result.ErrorCode = Result<bool>.enErrorCode.NotFound;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    result.Success = false;
                    result.Data = false;
                    result.Message = "Deleting Order failed due to Bad Request";
                    result.ErrorCode = Result<bool>.enErrorCode.ValidationFailed;
                }

            }
            catch (Exception ex)
            {
                result.Data = false;
                result.Success = false;
                result.Message = "deleting Order failed due to Conflict";
                result.ErrorCode = Result<bool>.enErrorCode.Conflict;
            }

            return result;


        }
        public async Task<Result<OrderDTO>> UpdateOrder(OrderDTO order)
        {
            Result<OrderDTO> result = new Result<OrderDTO>();

            try
            {
                var response = await _ordersClient.PutAsJsonAsync<OrderDTO>($"{order.ID}", order);

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<OrderDTO>();
                    result.Success = true;
                    result.Message = "Order Updated Successfuly .";
                    result.ErrorCode = Result<OrderDTO>.enErrorCode.None;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    result.Success = false;
                    result.Message = "Order Not Found !";
                    result.ErrorCode = Result<OrderDTO>.enErrorCode.NotFound;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    result.Success = false;
                    result.Message = "Updating Order failed due to Bad Request";
                    result.ErrorCode = Result<OrderDTO>.enErrorCode.ValidationFailed;
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Updating Order failed due to Conflict";
                result.ErrorCode = Result<OrderDTO>.enErrorCode.Conflict;
            }

            return result;

        }
    }
}
