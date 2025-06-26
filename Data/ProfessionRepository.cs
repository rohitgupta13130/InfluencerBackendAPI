using System.Data;
using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Data
{
    public class ProfessionRepository : IProfessionRepository
    {
        private readonly StudentsLeadDbContext _context;

        public ProfessionRepository(StudentsLeadDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(Professions professions)
        {
            Log.Information("AddAsync method called for Professions");
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveProfession"; // Stored Procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Define input parameters
                        var parameters = new[]
                        {
                            new SqlParameter("@Id", professions.Id),
                            new SqlParameter("@ProfessionName", professions.ProfessionName ?? (object)DBNull.Value),
                        };

                        // Define output parameter
                        var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.AddRange(parameters);
                        command.Parameters.Add(outputParam);

                        await command.ExecuteNonQueryAsync();
                        professions.Id = (int)(outputParam.Value ?? 0);
                    }

                    await connection.CloseAsync();
                    Log.Information("Profession added successfully: {@Profession}", professions);
                    return professions.Id;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in AddAsync for Professions");
                throw;
            }
        }


        public async Task<int> DeleteAsync(int id)
        {
            Log.Information("DeleteAsync method called for ID: {Id}", id);
            try
            {
                int result = 0;

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.DeleteProfession"; // Your stored procedure name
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
                    Log.Information("Profession deleted successfully. ID: {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in DeleteAsync for ID: {Id}", id);
                throw;

            }
            
        }


        public async Task<List<Professions>> GetAllAsync()
        {
            Log.Information("GetAllAsync method called");
            var professions = new List<Professions>();

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetProfession"; // Replace with your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var profession = new Professions
                                {
                                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    ProfessionName = reader["ProfessionName"]?.ToString()
                                    // Add other properties as needed
                                };

                                professions.Add(profession);
                            }
                        }
                    }

                    await connection.CloseAsync();
                    Log.Information("Total {Count} profession retrieved", professions.Count);
                }

                return professions;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetAllAsync");
                throw;

            }
          
        }


        public async Task<Professions> GetByIdAsync(int id)
        {
            Log.Information("GetByIdAsync method called for ID: {Id}", id);
            Professions profession = null;

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetProfession"; // Replace with your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        var parameter = command.CreateParameter();
                        parameter.ParameterName = "@Id";
                        parameter.Value = id;
                        command.Parameters.Add(parameter);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                profession = new Professions
                                {
                                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    ProfessionName = reader["ProfessionName"]?.ToString()
                                    // Add more fields as per your Professions model and SP result
                                };
                            }
                        }
                    }

                    await connection.CloseAsync();
                    if (profession != null)
                        Log.Information("Profession retrieved: {@Profession}", profession);
                    else
                        Log.Warning("No Profession found for ID: {Id}", id);
                }

                return profession;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetByIdAsync for ID: {Id}", id);
                throw;
            }
            
        }


        public async Task<int> UpdateAsync(Professions professions)
        {
            Log.Information("UpdateAsync method called for ID: {Id}", professions.Id);
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveProfession"; // Use your actual stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        var parameters = new[]
                        {
                        new SqlParameter("@Id", professions.Id), // Ensure ID is passed for update
                        new SqlParameter("@ProfessionName", professions.ProfessionName ?? (object)DBNull.Value),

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
                    Log.Information("Profession updated successfully: {@Profession}", professions);
                    return professions.Id;
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in UpdateAsync for ID: {Id}", professions.Id);
                throw;
            }
        } 

    }
}
