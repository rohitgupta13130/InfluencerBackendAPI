using System.Data;
using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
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
            Log.Information("AddAsync method called for Courses");
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveCourses"; // Stored Procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Define input parameters
                        var parameters = new[]
                        {
                            new SqlParameter("@Id", courses.Id),
                            new SqlParameter("@CourseName", courses.CourseName ?? (object)DBNull.Value),
                            new SqlParameter("@Amount", courses.Amount)
                        };

                        // Define output parameter
                        var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.AddRange(parameters);
                        command.Parameters.Add(outputParam);

                        await command.ExecuteNonQueryAsync();
                        courses.Id = (int)(outputParam.Value ?? 0);
                    }

                    await connection.CloseAsync();
                    Log.Information("Course added successfully: {@Course}", courses);
                    return courses.Id;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in AddAsync for Courses");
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
                    Log.Information("Courses deleted successfully. ID: {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in DeleteAsync for ID: {Id}", id);
                throw;
            }
            
        }

        public async Task<List<Courses>> GetAllAsync()
        {
            Log.Information("GetAllAsync method called");
            var courses = new List<Courses>();

            try
            {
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
                                    CourseName = reader["CourseName"]?.ToString(),
                                    Amount = reader["Amount"] !=DBNull.Value ? Convert.ToInt32(reader["Id"]):0
                                    // Add other properties as needed
                                };

                                courses.Add(courselst);
                            }
                        }
                    }

                    await connection.CloseAsync();
                    Log.Information("Total {count} courses retrived", courses.Count);
                }

                return courses;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetAllAsync");
                throw;
            }
           
        }

        public async Task<Courses> GetByIdAsync(int id)
        {
            Log.Information("GetByIdAsync method called for ID: {Id}", id);
            Courses courses = null;

            try
            {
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
                                courses = new Courses();
                                courses.Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0;
                                courses.CourseName = reader["CourseName"]?.ToString();
                                courses.Amount = reader["Amount"] != DBNull.Value ? Convert.ToInt32(reader["Amount"]) : 0;
                                // Add more fields as per your Professions model and SP result
                            }
                        }

                        
                    }

                    await connection.CloseAsync();
                    if (courses != null)
                        Log.Information("courses retrieved: {@Courses}", courses);
                    else
                        Log.Warning("No courses found for ID: {Id}", id);
                }

                return courses;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetByIdAsync for ID: {Id}", id);
                throw;
            }
            
        }

        public async Task<int> UpdateAsync(Courses courses)
        {
            Log.Information("UpdateAsync method called for ID: {Id}", courses.Id);
            try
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
                    Log.Information("Courses updated succesfully: {@Courses}", courses);
                    return courses.Id;
                }
            }
            catch(Exception ex)
            {
                Log.Error(ex, "Error occurred in UpdateAsync for ID: {Id}", courses.Id);
                throw;
            }
           
        }
    }
}
