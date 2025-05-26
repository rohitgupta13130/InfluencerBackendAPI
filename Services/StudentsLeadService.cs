using System.Data;
using InternifyWebAPI.Models;
using InternifyWebAPI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;


namespace WebAPIApplication.Service
{
    public class StudentsLeadService : IStudentsLeadService
    {
        private readonly StudentsLeadDbContext _context;
        private readonly ILogService logService;

        public StudentsLeadService(StudentsLeadDbContext context ,ILogService logService)
        {
            _context = context;
            this.logService = logService;
        }

        public async Task<IEnumerable<StudentsLead>> GetAllAsync()
        {
            try
            {
                return await _context.StudentsLeads
                    .FromSqlRaw("EXEC Internify.GetStudentsLead")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await logService.SaveLogs(
                    
                    "GetAllAsync",
                    nameof(StudentsLead),
                    "StudentsLeadService",
                    ex.Message,
                    DateTime.Now
                );
                return Enumerable.Empty<StudentsLead>();
            }
        }


        public async Task<StudentsLead> GetByIdAsync(int id)
        {
            var result = await _context.StudentsLeads
                .FromSqlInterpolated($"EXEC GetStudentsLead @Id={id}")
                .ToListAsync();
            return result.FirstOrDefault();
        }

        public async Task<int> AddAsync(StudentsLead student)
        {
            int result = 0;

            try
            {
                result = await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Internify.SaveStudentsLead 
                @FirstName={student.FirstName}, 
                @LastName={student.LastName}, 
                @PhoneNumber={student.PhoneNumber}, 
                @Email={student.Email}, 
                @Profession={student.Profession}, 
                @College={student.College}, 
                @Stream={student.Stream}, 
                @IdToReturn={student.ID}");
            }
            catch (Exception ex)
            {
                await logService.SaveLogs(
                    
                    "AddAsync",
                    nameof(StudentsLead),
                    "StudentsLeadService",
                    ex.Message,
                    DateTime.Now
                );
            }

            return result;
        }


        public async Task<int> UpdateAsync(StudentsLead student)
        {
            var result = await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC SaveStudentsLead @ID={student.ID}, @FirstName={student.FirstName}, @LastName={student.LastName}, @PhoneNumber={student.PhoneNumber}, @Email={student.Email}, @Profession={student.Profession}, @College={student.College}, @Stream={student.Stream} ,@IdToReturn={student.ID}");
            return result;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var result = await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC DeleteStudentsLead @ID={id}");
            return result;
        }

      
    }


}
