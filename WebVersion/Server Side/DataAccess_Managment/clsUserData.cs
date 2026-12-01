using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Contract;

namespace DataAccess_Managment
{
    public class clsUserData
    {
        private readonly string _connString;

        public clsUserData(string connString)
        {
            _connString = connString;
        }

        public async Task<int> AddNewUser(User user)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_AddUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@HashedPassword", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role);

                // Output parameter to get the inserted UserID
                SqlParameter outputId = new SqlParameter("@UserID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputId);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return (int)(outputId.Value ?? -1);
            }
        }

        public async Task<bool> UpdateUser(User user)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", user.ID);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@HashedPassword", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role);

                await con.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
        }

        public async Task<bool> DeleteUser(int userID)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                await con.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
        }

        public async Task<User> GetUserByID(int userID)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_GetUserByID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                await con.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new User
                        {
                            ID = Convert.ToInt32(reader["UserID"]),
                            UserName = reader["UserName"].ToString(),
                            Password = reader["HashedPassword"].ToString(),
                            Role = reader["Role"].ToString()
                        };
                    }
                }
            }
            return null;
        }
        public async Task<User> GetUserByUserName(string UserName)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_GetUserByUserName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", UserName);

                await con.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new User
                        {
                            ID = Convert.ToInt32(reader["UserID"]),
                            UserName = reader["UserName"].ToString(),
                            Password = reader["HashedPassword"].ToString(),
                            Role = reader["Role"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public async Task<List<User>> GetAllUsers()
        {
            List<User> list = new List<User>();

            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllUsers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new User
                        {
                            ID = Convert.ToInt32(reader["UserID"]),
                            UserName = reader["UserName"].ToString(),
                            Password = reader["HashedPassword"].ToString(),
                            Role = reader["Role"].ToString()
                        });
                    }
                }
            }

            return list;
        }


        public async Task<bool> RevokeToken(int ID)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("SP_RevokeRefreshTokens", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", ID);


                var returnParam = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int)
                {
                    Direction = System.Data.ParameterDirection.ReturnValue
                };
                cmd.Parameters.Add(returnParam);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return (int)returnParam.Value >0;
            }
        }


        public async Task<bool> SetRefreshToken(RefreshToken refreshToken)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_SetRefreshToken", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", refreshToken.UserID);
                cmd.Parameters.AddWithValue("@TokenHash", refreshToken.refreshToken);
                cmd.Parameters.AddWithValue("@ExpiresAt", refreshToken.expiresAt);

                await con.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
        }


        public async Task<bool> isRefreshTokenValid(int ID)
        {
            using (SqlConnection con = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_isRefreshTokenValid", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", ID);


                var returnParam = new SqlParameter("@ReturnVal", System.Data.SqlDbType.Int)
                {
                    Direction = System.Data.ParameterDirection.ReturnValue
                };
                cmd.Parameters.Add(returnParam);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                int result = (int)returnParam.Value;
                return result == 1;
            }
        }

        public async Task<string?> GetValidRefreshToken(int userId)
        {
            await using var con = new SqlConnection(_connString);
            await using var cmd = new SqlCommand("sp_GetValidRefreshToken", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@UserID", userId);

            await con.OpenAsync();
            var token = await cmd.ExecuteScalarAsync();

            return token as string;
        }

    }
}