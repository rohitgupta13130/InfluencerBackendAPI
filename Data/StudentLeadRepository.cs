using InternifyWebAPI.Enum;
using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Data;
using WebAPIApplication.Data;



namespace InternifyWebAPI.Data
{
    public class StudentLeadRepository : IStudentLeadRepository
    {
        private readonly ApplicationDbContext _context;
        public StudentLeadRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //AddAsync

       
        public async Task<int> AddAsync(StudentsLead lead)
        {
            Log.Information("AddAsync method called");
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveStudentsLead"; // Stored Procedure name
                        command.CommandType = CommandType.StoredProcedure;


                    // Add parameters
                    var parameters = new[]
                    {
                            new SqlParameter("@ID", lead.Id ),
                            new SqlParameter("@FirstName", lead.FirstName ?? (object)DBNull.Value),
                            new SqlParameter("@LastName", lead.LastName ?? (object)DBNull.Value),
                            new SqlParameter("@PhoneNumber", lead.PhoneNumber ?? (object)DBNull.Value),
                            new SqlParameter("@Email", lead.Email ?? (object)DBNull.Value),
                            new SqlParameter("@College", lead.CollegeName ?? (object)DBNull.Value),
                            new SqlParameter("@Profession", lead.ProfessionId),
                            //new SqlParameter("@ChoosedPlan", lead.ChossedPlan)
                            new SqlParameter("@ChoosedPlan", (int)lead.ChossedPlan)
                           
                    };

                        var outputParam = new SqlParameter("@IDToReturn", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.Add(outputParam);

                        command.Parameters.AddRange(parameters);


                    await command.ExecuteNonQueryAsync();
                    lead.Id = (int)outputParam.Value;
                }

                    await connection.CloseAsync();
                    Log.Information("Lead added successfully: {@Lead}", lead);
                    return lead.Id;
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
            Log.Information("DeleteAsync method called for ID: {Id}", id);
            try
            {
                int result = 0;

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.DeleteStudentsLead"; // Your SP name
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
                    Log.Information("Lead deleted successfully. ID: {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in DeleteAsync for ID: {Id}", id);
                throw;
            }
           
        }


        public async Task<List<StudentsLead>> GetAllAsync()
        {
            Log.Information("GetAllAsync method called");
            var leads = new List<StudentsLead>();
            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetStudentsLead"; // Your stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var lead = new StudentsLead
                                {
                                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    FirstName = reader["FirstName"]?.ToString(),
                                    LastName = reader["LastName"]?.ToString(),
                                    PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                    Email = reader["Email"]?.ToString(),
                                    CollegeName = reader["College"]?.ToString(),
                                    ProfessionId = reader["Profession"] != DBNull.Value ? Convert.ToInt32(reader["Profession"]) : 0,
                                    //ChossedPlan = reader["ChoosedPlan"] != DBNull.Value ? Convert.ToInt32(reader["ChoosedPlan"]) : 0
                                    ChossedPlan = reader["ChoosedPlan"] != DBNull.Value ? (PlanType)Convert.ToInt32(reader["ChoosedPlan"]) : PlanType.None

                                };

                                leads.Add(lead);
                            }
                        }
                    }

                    await connection.CloseAsync();
                    Log.Information("Total {Count} leads retrieved", leads.Count);
                }

                return leads;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetAllAsync");
                throw;
            }
           
        }


        public async Task<StudentsLead> GetByIdAsync(int id)
        {
            Log.Information("GetByIdAsync method called for ID: {Id}", id);
            StudentsLead lead = null;

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.GetStudentsLead"; // Assuming you have this SP
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the ID parameter
                        var parameter = command.CreateParameter();
                        parameter.ParameterName = "@Id";
                        parameter.Value = id;
                        command.Parameters.Add(parameter);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                lead = new StudentsLead
                                {
                                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    FirstName = reader["FirstName"]?.ToString(),
                                    LastName = reader["LastName"]?.ToString(),
                                    PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                    Email = reader["Email"]?.ToString(),
                                    CollegeName = reader["College"]?.ToString(),
                                    ProfessionId = reader["Profession"] != DBNull.Value ? Convert.ToInt32(reader["Profession"]) : 0,
                                    // ChossedPlan = reader["ChoosedPlan"] != DBNull.Value ? Convert.ToInt32(reader["ChoosedPlan"]) : 0
                                    ChossedPlan = reader["ChoosedPlan"] != DBNull.Value ? (PlanType)Convert.ToInt32(reader["ChoosedPlan"]): PlanType.None

                                };
                            }
                        }
                    }

                    await connection.CloseAsync();
                    if (lead != null)
                        Log.Information("Lead retrieved: {@Lead}", lead);
                    else
                        Log.Warning("No lead found for ID: {Id}", id);
                }

                return lead;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetByIdAsync for ID: {Id}", id);
                throw;
            }
            
        }


        public async Task<int> UpdateAsync(StudentsLead studentLead)
        {
            Log.Information("UpdateAsync method called for ID: {Id}", studentLead.Id);

            try
            {
                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "internify.SaveStudentsLead"; // Update stored procedure name
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        var parameters = new[]
                        {
                        new SqlParameter("@Id", studentLead.Id), // Ensure ID is passed for update
                        new SqlParameter("@FirstName", studentLead.FirstName ?? (object)DBNull.Value),
                        new SqlParameter("@LastName", studentLead.LastName ?? (object)DBNull.Value),
                        new SqlParameter("@PhoneNumber", studentLead.PhoneNumber ?? (object)DBNull.Value),
                        new SqlParameter("@Email", studentLead.Email ?? (object)DBNull.Value),
                        new SqlParameter("@College", studentLead.CollegeName ?? (object)DBNull.Value),
                        new SqlParameter("@Profession", studentLead.ProfessionId),
                        //new SqlParameter("@ChoosedPlan", studentLead.ChossedPlan)
                        new SqlParameter("@ChoosedPlan", (int)studentLead.ChossedPlan)
                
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
                    Log.Information("Lead updated successfully: {@Lead}", studentLead);
                    return studentLead.Id;
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in UpdateAsync for ID: {Id}", studentLead.Id);
                throw;
            }
        }

    }
}
