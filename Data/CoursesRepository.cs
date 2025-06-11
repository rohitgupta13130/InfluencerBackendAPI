using System.Data;
using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Data
{
    public class CoursesRepository : ICoursesRepository
    {
        private readonly StudentsLeadDbContext _context;

        public CoursesRepository(StudentsLeadDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(Courses courses)
        {
            
            using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.savecourses"; // Stored Procedure name
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    var parameters = new[]
                    {
                            new SqlParameter("@CourseName", courses.CourseName ?? (object)DBNull.Value),
                           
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
                return courses.Id;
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
                    command.CommandText = "internify.DeleteCourses"; // Your stored procedure name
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

        public async Task<List<Courses>> GetAllAsync()
        {
            var courses = new List<Courses>();

            using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.getcourses"; // Replace with your actual stored procedure name
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var courselst = new Courses
                            {
                                Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                CourseName = reader["CourseName"]?.ToString()
                                // Add other properties as needed
                            };

                           courses.Add(courselst);
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return courses;
        }

        public async Task<Courses> GetByIdAsync(int id)
        {
            Courses courses = null;

            using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.GetCourses"; // Replace with your actual stored procedure name
                    command.CommandType = CommandType.StoredProcedure;

                    var parameter = command.CreateParameter();
                    parameter.ParameterName = "@Id";
                    parameter.Value = id;
                    command.Parameters.Add(parameter);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            courses = new Courses
                            {
                                Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                CourseName = reader["CourseName"]?.ToString(),
                                Amount = reader["Amount"] != DBNull.Value ? Convert.ToInt32(reader["Amount"]) : 0,
                                // Add more fields as per your Professions model and SP result
                            };
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return courses;
        }

        public async Task<int> UpdateAsync(Courses courses)
        {
            using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "internify.SaveCourses"; // Use your actual stored procedure name
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    var parameters = new[]
                    {
                new SqlParameter("@Id", courses.Id), // Ensure ID is passed for update
                new SqlParameter("@CourseName", courses.CourseName ?? (object)DBNull.Value),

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
                return courses.Id;
            }
        }
    }
}
