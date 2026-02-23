using InternifyWebAPI.Enum;
using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Data;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Data
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly ApplicationDbContext _context;

        public OrdersRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //public async Task<int> AddAsync(Orders orders)
        //{
        //    Log.Information("AddAsync method called");
        //    try
        //    {
        //        using (var connection = _context.Database.GetDbConnection())
        //        {
        //            await connection.OpenAsync();

        //            using (var command = connection.CreateCommand())
        //            {
        //                command.CommandText = "internify.SaveOrders"; // Stored Procedure name
        //                command.CommandType = CommandType.StoredProcedure;

        //                // Add parameters
        //                var parameters = new[]
        //                {
        //                    new SqlParameter("@Id", orders.Id),
        //                    new SqlParameter("@StudentLeadId", orders.StudentLeadId),
        //                    new SqlParameter("@PaymentStatus", orders.PaymentStatus ?? (object)DBNull.Value),
        //                    new SqlParameter("@TransactionId", orders.TransactionId ?? (object)DBNull.Value),
        //                    new SqlParameter("@ChoosedPlan", orders.ChoosedPlan ?? (object)DBNull.Value)
        //                };

        //                var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
        //                {
        //                    Direction = ParameterDirection.Output
        //                };

        //                command.Parameters.Add(outputParam);
        //                command.Parameters.AddRange(parameters);

        //                await command.ExecuteNonQueryAsync();
        //                orders.Id = (int)(outputParam.Value ?? 0);
        //            }

        //            await connection.CloseAsync();
        //            Log.Information("Order added successfully: {@Order}", orders);
        //            return orders.Id;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(ex, "Error occurred in AddAsync");
        //        throw;
        //    }
        //}

        public async Task<int> AddAsync(Orders orders)
        {
            Log.Information("AddAsync method called");

            try
            {
                var connection = _context.Database.GetDbConnection();

                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.SaveOrders";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@Id", orders.Id));
                    command.Parameters.Add(new SqlParameter("@StudentLeadId", orders.StudentLeadId));
                    command.Parameters.Add(new SqlParameter("@PaymentStatus", orders.PaymentStatus ?? (object)DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@TransactionId", orders.TransactionId ?? (object)DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@ChoosedPlan", (int)orders.ChoosedPlan));


                    var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(outputParam);

                    await command.ExecuteNonQueryAsync();

                    orders.Id = outputParam.Value != DBNull.Value
                        ? Convert.ToInt32(outputParam.Value)
                        : 0;
                }

                await connection.CloseAsync();

                Log.Information("Order added successfully: {@Order}", orders);
                return orders.Id;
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
                        command.CommandText = "internify.DeleteOrders"; // Your stored procedure name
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
                    Log.Information("Orders deleted successfully. ID: {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in DeleteAsync for ID: {Id}", id);
                throw;
            }
        }

        public async Task<List<Orders>> GetAllAsync()
        {
            Log.Information("GetAllAsync method called");
            var orders = new List<Orders>();

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetOrders"; // Replace with your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var orderlst = new Orders
                                {
                                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    StudentLeadId = reader["StudentLeadId"] != DBNull.Value ? Convert.ToInt32(reader["StudentLeadId"]) : 0,
                                    PaymentStatus = reader["PaymentStatus"]?.ToString(),
                                    TransactionId = reader["TransactionId"]?.ToString(),
                                    ChoosedPlan = reader["ChoosedPlan"] != DBNull.Value ? (PlanType)Convert.ToInt32(reader["ChoosedPlan"]): PlanType.None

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

        public async Task<Orders> GetByIdAsync(int id)
        {
            Log.Information("GetByIdAsync method called for ID: {Id}", id);
            Orders orders = null;

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetOrders"; // Replace with your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        var parameter = command.CreateParameter();
                        parameter.ParameterName = "@Id";
                        parameter.Value = id;
                        command.Parameters.Add(parameter);

                        using (var reader = await command.ExecuteReaderAsync())
                        {

                            if (await reader.ReadAsync())
                            {
                                orders = new Orders();
                                orders.Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0;
                                orders.StudentLeadId = reader["StudentLeadId"] != DBNull.Value ? Convert.ToInt32(reader["StudentLeadId"]) : 0;
                                orders.PaymentStatus = reader["PaymentStatus"]?.ToString();
                                orders.TransactionId = reader["TransactionId"]?.ToString();
                                orders.ChoosedPlan = reader["ChoosedPlan"] != DBNull.Value ? (PlanType)Convert.ToInt32(reader["ChoosedPlan"]) : PlanType.None;

                                // Add more fields as per your Professions model and SP result
                            }
                        }


                    }

                    await connection.CloseAsync();
                    if (orders != null)
                        Log.Information("orders retrieved: {@Orders}", orders);
                    else
                        Log.Warning("No orders found for ID: {Id}", id);
                }

                return orders;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetByIdAsync for ID: {Id}", id);
                throw;
            }
        }

        public async Task<int> UpdateAsync(Orders orders)
        {
            Log.Information("UpdateAsync method called for ID: {Id}", orders.Id);
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveOrders"; // Use your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        var parameters = new[]
                        {
                           new SqlParameter("@Id", orders.Id == 0 ? (object)DBNull.Value : orders.Id),
                            new SqlParameter("@StudentLeadId", orders.StudentLeadId==0 ?(object)DBNull.Value : orders.StudentLeadId),
                            new SqlParameter("@PaymentStatus", orders.PaymentStatus ?? (object)DBNull.Value),
                            new SqlParameter("@TransactionId", orders.TransactionId ?? (object)DBNull.Value),
                            new SqlParameter("@ChoosedPlan", (int)orders.ChoosedPlan)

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
                    Log.Information("Courses updated succesfully: {@Courses}", orders);
                    return orders.Id;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in UpdateAsync for ID: {Id}", orders.Id);
                throw;
            }

        }
    }
    
}
