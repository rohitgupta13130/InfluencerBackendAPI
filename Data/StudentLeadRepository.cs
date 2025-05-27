using InternifyWebAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebAPIApplication.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace InternifyWebAPI.Data
{
    public class StudentLeadRepository : IStudentLeadRepository
    {
        private readonly StudentsLeadDbContext _context;
        public StudentLeadRepository(StudentsLeadDbContext context)
        {
            _context = context;
        }

        //AddAsync

        public async Task<int> AddAsync(StudentsLead lead)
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
                        new SqlParameter("@FirstName", lead.FirstName ?? (object)DBNull.Value),
                        new SqlParameter("@LastName", lead.LastName ?? (object)DBNull.Value),
                        new SqlParameter("@PhoneNumber", lead.PhoneNumber ?? (object)DBNull.Value),
                        new SqlParameter("@Email", lead.Email ?? (object)DBNull.Value),
                        new SqlParameter("@CollegeName", lead.CollegeName ?? (object)DBNull.Value),
                        new SqlParameter("@ProfessionId", lead.ProfessionId),
                        new SqlParameter("@ChossedPlan", lead.ChossedPlan)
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
               return lead.Id;
            }
        }


        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<StudentsLead>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<StudentsLead> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(StudentsLead studentLead)
        {
            throw new NotImplementedException();
        }
    }
}
