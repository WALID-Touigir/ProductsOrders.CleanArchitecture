using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using ClientSideManagment;
using ClientSideManagment.JWT;
using ClientSideManagment.Products;
using ClientSideManagment.User.Interface;
using ClientSideManagment.User.Models;

namespace ClientSideManagment.User.User_httpRequests
{
    public class UserApi : IUser
    {

        private readonly HttpClient _UserClient;
        public UserApi(HttpClient httpClient)
        {
            _UserClient = httpClient;
        }
        public async Task<Result<TokenRespond>> Login(string UserName, string password)
        {
            var result = new Result<TokenRespond>();



            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(password))
            {
                result.Message = "Invalid Login Data.";
                result.Success = false;
                result.ErrorCode = Result<TokenRespond>.enErrorCode.ValidationFailed;
                return result;
            }

            var loginData = new
            {
                userName = UserName,
                Password = password
            };

            var response = await _UserClient.PostAsJsonAsync("login" , loginData);

            if (!response.IsSuccessStatusCode)
            {
                result.Message = response.ReasonPhrase;
                result.Success = false;
                result.ErrorCode = Result<TokenRespond>.enErrorCode.Conflict;
                return result;
            }

            var tokens = await response.Content.ReadFromJsonAsync<TokenRespond>();

            result.Message = "Loged Successfully";
            result.Success = true;
            result.ErrorCode = Result<TokenRespond>.enErrorCode.None;
            result.Data = tokens;
            return result;

        }
        public async Task<Result<TokenRespond>> TryToRefreshToken()
        {

            var result = new Result<TokenRespond>();

            if (string.IsNullOrEmpty(Token.UserName) || string.IsNullOrEmpty(Token.RefreshToken))
            {
                result.Message = "Invalid Data.";
                result.Success = false;
                result.ErrorCode = Result<TokenRespond>.enErrorCode.ValidationFailed;
                return result;
            }

            var tokenRequest = new TokenRequest
            {
                userName = Token.UserName,
                refreshToken = Token.RefreshToken
            };

            var response = await _UserClient.PostAsJsonAsync("RefreshToken", tokenRequest);
            if (!response.IsSuccessStatusCode)
            {
                result.Message = response.ReasonPhrase;
                result.Success = false;
                result.ErrorCode = Result<TokenRespond>.enErrorCode.Conflict;
                return result;
            }

            var tokens = await response.Content.ReadFromJsonAsync<TokenRespond>();

            result.Message = "Tokens refreshed Successfully";
            result.Success = true;
            result.ErrorCode = Result<TokenRespond>.enErrorCode.None;
            result.Data = tokens;
            return result;

        }





        public async Task<Result<bool>> Logout()
        {
            var result = new Result<bool>();



            var logoutData = new TokenRequest
            {
                userName = Token.UserName,
                refreshToken = Token.RefreshToken
            };

            var response = await _UserClient.PostAsJsonAsync("logout", logoutData);

            if (response.IsSuccessStatusCode)
            {
                result.Message = "Loged Successfully";
                result.Success = true;
                result.ErrorCode = Result<bool>.enErrorCode.None;
                result.Data = true;
            }
            else
            {

                result.Message = await response.Content.ReadAsStringAsync();
                result.Success = false;
                result.ErrorCode = Result<bool>.enErrorCode.Conflict;
                result.Data = false;

            }
            
            return result;
        }


    }
}
