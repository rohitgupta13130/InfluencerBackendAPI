using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Data;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Data
{
    public class OrderStatusRepository : IOrderStatusRepository
    {
        private readonly StudentsLeadDbContext _context;

        public OrderStatusRepository(StudentsLeadDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(OrderStatus orderStatus)
        {
            Log.Information("AddAsync method called");
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveOrderStatus"; // Stored Procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        var parameters = new[]
                        {
                            new SqlParameter("@Id", orderStatus.OrderId),
                            new SqlParameter("@State", orderStatus.State),
                            new SqlParameter("@transactionId", orderStatus.TransactionId ?? (object)DBNull.Value),
                            new SqlParameter("@Amount", orderStatus.Amount ?? (object)DBNull.Value),

                        };

                        var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.Add(outputParam);
                        command.Parameters.AddRange(parameters);

                        await command.ExecuteNonQueryAsync();
                        orderStatus.OrderId = (int)(outputParam.Value ?? 0);
                    }

                    await connection.CloseAsync();
                    Log.Information("Order added successfully: {@Order}", orderStatus);
                    return orderStatus.OrderId;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in AddAsync");
                throw;
            }
        }


        public async Task<int> DeleteAsync(int id)
        {
            Log.Information("DeleteAsync method called for ID:{Id}", id);
            try
            {
                int result = 0;

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.DeleteOrderStatus"; // Your stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the ID parameter
                        var parameter = command.CreateParameter();
                        parameter.ParameterName = "@Id";
                        parameter.Value = id;
                        command.Parameters.Add(parameter);

                        // Execute the stored procedure and return the number of affected rows
                        result = await command.ExecuteNonQueryAsync();
                    }

                    await connection.CloseAsync();
                    Log.Information("OrdersStatus deleted successfully. ID: {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in DeleteAsync for ID: {Id}", id);
                throw;
            }
        }


        public async Task<List<OrderStatus>> GetAllAsync()
        {
            Log.Information("GetAllAsync method called");
            var orders = new List<OrderStatus>();

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetOrderStatus"; // Replace with your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var orderlst = new OrderStatus
                                {
                                    OrderId = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    State = reader["State"]?.ToString(),
                                    TransactionId = reader["TransactionId"]?.ToString(),
                                    Amount = reader["Amount"]?.ToString()
                                    // Add other properties as needed
                                };

                                orders.Add(orderlst);
                            }
                        }
                    }

                    await connection.CloseAsync();
                    Log.Information("Total {count} orders retrived", orders.Count);
                }

                return orders;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetAllAsync");
                throw;
            }
        }


        public async Task<OrderStatus> GetByIdAsync(int id)
        {
            Log.Information("GetByIdAsync method called for ID: {Id}", id);
            OrderStatus orderStatus = null;

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetOrderStatus"; // Replace with your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        var parameter = command.CreateParameter();
                        parameter.ParameterName = "@Id";
                        parameter.Value = id;
                        command.Parameters.Add(parameter);

                        using (var reader = await command.ExecuteReaderAsync())
                        {

                            if (await reader.ReadAsync())
                            {
                                orderStatus = new OrderStatus();
                                orderStatus.OrderId = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0;
                                orderStatus.State = reader["State"]?.ToString();
                                orderStatus.TransactionId = reader["TransactionId"]?.ToString();
                                orderStatus.Amount = reader["Amount"]?.ToString();

                                // Add more fields as per your Professions model and SP result
                            }
                        }


                    }

                    await connection.CloseAsync();
                    if (orderStatus != null)
                        Log.Information("orders retrieved: {@Orders}", orderStatus);
                    else
                        Log.Warning("No orders found for ID: {Id}", id);
                }

                return orderStatus;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetByIdAsync for ID: {Id}", id);
                throw;
            }
        }

        public async Task<int> UpdateAsync(OrderStatus orderStatus)
        {
            Log.Information("UpdateAsync method called for ID: {Id}", orderStatus.OrderId);
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveOrderStatus"; // Use your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        var parameters = new[]
                        {
                            new SqlParameter("@Id", orderStatus.OrderId),
                            new SqlParameter("@State", orderStatus.State),
                            new SqlParameter("@transactionId", orderStatus.TransactionId ?? (object)DBNull.Value),
                            new SqlParameter("@Amount", orderStatus.Amount ?? (object)DBNull.Value),
                        };

                        var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.Add(outputParam);
                        command.Parameters.AddRange(parameters);

                        await command.ExecuteNonQueryAsync();
                    }

                    await connection.CloseAsync();
                    Log.Information("Courses updated succesfully: {@Courses}", orderStatus);
                    return orderStatus.OrderId;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in UpdateAsync for ID: {Id}", orderStatus.OrderId);
                throw;
            }

        }
    }
}
