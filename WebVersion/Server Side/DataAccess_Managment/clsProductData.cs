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
        public async Task<(int TotalCount, List<Product> Products)> GetProductsPage(int pageNumber, int pageSize)
        {
            List<Product> products = new List<Product>();
            int totalCount = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("SP_GetProductsPage", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@PageNumber", SqlDbType.Int).Value = pageNumber;
                    command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        // First result set: TotalCount
                        if (await reader.ReadAsync())
                        {
                            totalCount = reader.GetInt32(
                                reader.GetOrdinal("TotalCount"));
                        }

                        if (await reader.NextResultAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                products.Add(new Product
                                {
                                    ProductID = reader.GetInt32(reader.GetOrdinal("Id")),

                                    Name = reader.GetString(reader.GetOrdinal("Name")),

                                    Price = Convert.ToDouble(reader.GetDecimal(
                                            reader.GetOrdinal("Price"))),

                                    Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogEvent.LogEvent(ex.Message);
            }

            return (totalCount, products);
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

        public async Task<Summary> GetProducsSummary()
        {
            var summary = new Summary();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetSummary", conn))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        SqlDataReader reader = await command.ExecuteReaderAsync();

                        if (reader.Read())
                        {

                            summary.TotalProducts = reader.GetInt32(reader.GetOrdinal("TotalProducts"));
                            summary.LowStock = reader.GetInt32(reader.GetOrdinal("LowStock"));
                            summary.MediumStock = reader.GetInt32(reader.GetOrdinal("MediumStock"));
                            summary.HighStock = reader.GetInt32(reader.GetOrdinal("HighStock"));

                        }
                        return summary;
                    }
                    ;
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
