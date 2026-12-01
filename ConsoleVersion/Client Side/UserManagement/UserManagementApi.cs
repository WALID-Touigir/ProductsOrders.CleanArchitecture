using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ClientSideManagment.User.Models;
using ClientSideManagment.UserManagement.Interface;

namespace ClientSideManagment.UserManagement
{
    public class UserManagementApi : IUserManagement
    {

        private readonly HttpClient _UserClient;
        public UserManagementApi(HttpClient httpClient)
        {
            _UserClient = httpClient;

        }

        public async Task<Result<List<UserDTO>>> GetAllUsers()
        {
            var result = new Result<List<UserDTO>>();
            try
            {
                var response = await _UserClient.GetAsync("All");

                if (response.IsSuccessStatusCode)
                {
                    result.Data = await response.Content.ReadFromJsonAsync<List<UserDTO>>();
                    result.Success = true;
                    result.Message = "Users Found.";
                    result.ErrorCode = Result<List<UserDTO>>.enErrorCode.None;

                }
                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    result.Data = new List<UserDTO>();
                    result.Success = false;
                    result.Message = "You Don't Have Access To this Data.";
                    result.ErrorCode = Result<List<UserDTO>>.enErrorCode.Forbidden;
                }
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {

                    result.Success = false;
                    result.Message = "You don't have access to this Data!";
                    result.ErrorCode = Result<List<UserDTO>>.enErrorCode.NotFound;

                }



            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error.";
                result.ErrorCode = Result<List<UserDTO>>.enErrorCode.NotFound;

            }

            return result;
        }
    }
}
