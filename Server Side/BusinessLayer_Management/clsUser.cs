using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract;
using DataAccess_Managment;

namespace BusinessLayer_Management
{
    public class clsUser
    {
        public User user = new User();

        private readonly clsUserData _userData;

        enum enMode { AddNew, Update }
        enMode _Mode = enMode.AddNew;

        public clsUser(string connString)
        {
            _userData = new clsUserData(connString);
            _Mode = enMode.AddNew;
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _userData.GetAllUsers();
        }

        public async Task<bool> GetUserByID(int userID)
        {
            user = await _userData.GetUserByID(userID);
            if (user != null)
            {
                _Mode = enMode.Update;
                return true;
            }
            else
                return false;
        }

        public async Task<bool> GetUserByUserName(string UserName)
        {
            user = await _userData.GetUserByUserName(UserName);
            if (user != null)
            {
                _Mode = enMode.Update;
                return true;
            }
            else
                return false;
        }

        private async Task<bool> AddNewUser()
        {
            // Basic validation
            if (string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.Password) || string.IsNullOrEmpty(user.Role))
            {
                clsLogEvent.LogEvent("AddNewUser validation failed in BL");
                return false;
            }

            this.user.ID= await _userData.AddNewUser(user);

            return user.ID != -1;
        }

        private async Task<bool> UpdateUser()
        {
            if (this.user.ID == -1 || string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.Role))
            {
                return false;
            }

            return await _userData.UpdateUser(user);
        }

        private void ResetDataFromMemory()
        {
            user.ID = -1;
            user.UserName = "";
            user.Password = "";
            user.Role = "";

            _Mode = enMode.AddNew;
        }

        public async Task<bool> Delete()
        {
            var result = await _userData.DeleteUser(user.ID);
            if (result)
            {
                ResetDataFromMemory();
                return true;
            }
            else
                return false;
        }

        public async Task<bool> Save()
        {
            bool flag = false;
            switch (_Mode)
            {
                case enMode.AddNew:
                    flag = await AddNewUser();
                    if (flag) _Mode = enMode.Update;
                    break;
                case enMode.Update:
                    flag = await UpdateUser();
                    break;
            }

            return flag;
        }


        public async Task<bool> RevokeToken()
        {
            return await _userData.RevokeToken(user.ID);
        }

        public async Task<bool> SetRefreshToken(string token, DateTime expirationDay)
        {
            await RevokeToken(); // for now supporting Just one User Per session 
            return await _userData.SetRefreshToken(new RefreshToken 
            {
                UserID = user.ID,
                refreshToken = token,
                expiresAt = expirationDay
            });
        }

        public async Task<bool> isRefreshTokenValid()
        {
            return await _userData.isRefreshTokenValid(user.ID);
        }

        public async Task<string> GetValidRefreshToken()
        {
            return await _userData.GetValidRefreshToken(user.ID);
        }


    }
}