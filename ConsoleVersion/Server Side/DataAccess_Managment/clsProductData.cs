using Contract;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;


namespace DataAccess_Managment
{
    public class clsProductData
    {
        private readonly string _connectionString;
        
        public clsProductData(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async  Task<List<Product>> GetAllProducts()
        {
            List<Product> ProductList = new List<Product>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetAllProducts", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        while (await reader.ReadAsync())
                        {
                            ProductList.Add(new Product
                            { 
                                ProductID = reader.GetInt32(reader.GetOrdinal("Id")), 
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Price = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("Price"))),
                                Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
                            });
                        }
                    }
                };
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }
            
            return ProductList;
        }
        public async Task<Product> GetProductByID(int ID)
        {
            var product = new Product();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("select * from product where ID = @ID", conn))
                    {
                        command.Parameters.AddWithValue("@ID", ID);

                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        if (reader.Read())
                        {
                            product = new Product
                            {
                                ProductID = reader.GetInt32(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Price = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("Price"))),
                                Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
                            };
                        }
                        return product;
                    };
                }
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return null;
        }
        public async Task<int> AddNewProduct(Product product)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_AddNewProduct", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("Name",product.Name);
                        command.Parameters.AddWithValue("Price",product.Price);
                        command.Parameters.AddWithValue("Stock",product.Stock);

                        var outputParam = new SqlParameter("ID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);

                        await conn.OpenAsync();
                        await command.ExecuteNonQueryAsync();

                        return (int)outputParam.Value;
                    }
                };
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return -1;
        }
        public async Task<bool> UpdateProduct(Product product)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_UpdateProduct", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("ID", product.ProductID);
                        command.Parameters.AddWithValue("Name", product.Name);
                        command.Parameters.AddWithValue("Price", product.Price);
                        command.Parameters.AddWithValue("Stock", product.Stock);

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
        public async Task<bool> DeleteProduct(int ID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_DeleteProduct", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("ID", ID);

                        await conn.OpenAsync();
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        
                        return rowsAffected != 0;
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
