using System.Data;
using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
            using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.SaveProfession"; // Stored Procedure name
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    var parameters = new[]
                    {       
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
                return professions.Id;
            }
        }

        public async Task<int> DeleteAsync(int id)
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
            }

            return result;
        }


        public async Task<List<Professions>> GetAllAsync()
        {
            var professions = new List<Professions>();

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
            }

            return professions;
        }


        public async Task<Professions> GetByIdAsync(int id)
        {
            Professions profession = null;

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
            }

            return profession;
        }


        public async Task<int> UpdateAsync(Professions professions)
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
                return professions.Id;
            }
        }

    }
}
