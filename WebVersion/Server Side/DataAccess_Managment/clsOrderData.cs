using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contract;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DataAccess_Managment
{
    public class clsOrderData
    {
        private readonly string _connectionString;
        public clsOrderData(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<(int, int)> GetOrdersSummary(int userID)
        {
            int totalOrders = 0, myOrders = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_OrdersSummary", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@userID", userID);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            totalOrders = reader.GetInt32(reader.GetOrdinal("totalOrders"));
                            myOrders = reader.GetInt32(reader.GetOrdinal("myOrders"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return (totalOrders, myOrders);
        }

        public async Task<List<OrderWithProductDTO>> GetAllOrdersWithProducts()
        {
            var Orders= new List<OrderWithProductDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetAllOrders", conn)) // orders inner join Products in DB
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        while (await reader.ReadAsync())
                        {
                            Orders.Add(new OrderWithProductDTO
                            {
                                Order = new Order
                                {
                                    ID = reader.GetInt32(reader.GetOrdinal("Id")),
                                    UserID = reader.GetInt32(reader.GetOrdinal("UserId")),
                                    ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"))
                                },

                                Product = new Product
                                {
                                    ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                    Name = reader.GetString(reader.GetOrdinal("Name")),
                                    Price = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("price"))),
                                    Stock = reader.GetInt32(reader.GetOrdinal("stock"))


                                }
                            });
                        }
                    }
                }
                ;
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return Orders;
        }
        
        public async Task<List<Order>> GetAllOrders()
        {
            List<Order> Orders = new List<Order>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("select * from orders", conn))
                    {

                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        while (await reader.ReadAsync())
                        {
                            Orders.Add(new Order
                            {
                                ID = reader.GetInt32(reader.GetOrdinal("Id")),
                                UserID = reader.GetInt32(reader.GetOrdinal("UserId")),
                                ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"))
                            });
                        }
                    }
                }
                ;
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return Orders;
        }


        public async Task<List<OrderWithProductDTO>> GetAllUserOrders(int ID)
        {
            var Orders = new List<OrderWithProductDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetAllUserOrders", conn))
                    {

                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("UserId", ID);
                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        while (await reader.ReadAsync())
                        {
                            Orders.Add(new OrderWithProductDTO
                            {
                                Order = new Order
                                {
                                    ID = reader.GetInt32(reader.GetOrdinal("Id")),
                                    UserID = reader.GetInt32(reader.GetOrdinal("UserId")),
                                    ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"))
                                },

                                Product = new Product
                                {
                                    ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                    Name = reader.GetString(reader.GetOrdinal("Name")),
                                    Price = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("price"))),
                                    Stock = reader.GetInt32(reader.GetOrdinal("stock"))


                                }
                            });
                        }
                    }
                }
                ;
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return Orders;
        }

        public async Task<OrderWithProductDTO> GetOrderInfoByID(int ID)
        {
            var order = new OrderWithProductDTO();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetOrderInfoByID", conn))
                    {
                        command.Parameters.Add("@Id", SqlDbType.Int).Value = ID;

                        command.CommandType = CommandType.StoredProcedure;
                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        while( await reader.ReadAsync())
                        {
                            order = new OrderWithProductDTO
                                    {
                                        Order = new Order
                                        {
                                            ID = reader.GetInt32(reader.GetOrdinal("Id")),
                                            UserID = reader.GetInt32(reader.GetOrdinal("UserId")),
                                            ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                            OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"))
                                        },

                                        Product = new Product
                                        {
                                            ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                            Name = reader.GetString(reader.GetOrdinal("Name")),
                                            Price = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("price"))),
                                            Stock = reader.GetInt32(reader.GetOrdinal("stock"))


                                        }
                                    };
                        }
                        return order;
                    };
                }
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return null;
        }

        public async Task<int> AddNewOrder(Order orderInfo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_AddNewOrder", conn)) // it use a transaction to reduce stock
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("ProductID", orderInfo.ProductID);
                        command.Parameters.AddWithValue("UserId", orderInfo.UserID);
                        command.Parameters.AddWithValue("Quantity", orderInfo.Quantity);
                        command.Parameters.AddWithValue("OrderDate", orderInfo.OrderDate);

                        var outputParr = new SqlParameter("ID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParr);

                        await conn.OpenAsync();
                        await command.ExecuteNonQueryAsync();

                        return (int)outputParr.Value;
                    }
                }
                ;
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);

            }

            return -1;
        }
        public async Task<bool> DeleteOrder(int ID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_DeleteOrder", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("ID", ID);

                        await conn.OpenAsync();
                        int rowsAffected = await command.ExecuteNonQueryAsync();

                        return rowsAffected != 0;
                    }
                };
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return false;
        }
        public async Task<bool> UpdateOrder(Order orderInfo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_UpdateOrder", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("ID", orderInfo.ID);
                        command.Parameters.AddWithValue("ProductID", orderInfo.ProductID);
                        command.Parameters.AddWithValue("Quantity", orderInfo.Quantity);
                        command.Parameters.AddWithValue("OrderDate", orderInfo.OrderDate);

                        await conn.OpenAsync();
                        await command.ExecuteNonQueryAsync();

                        return true;
                    }
                }
                ;
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return false;
        }



    }
}
