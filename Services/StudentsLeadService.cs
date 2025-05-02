using InternifyWebAPI.Models;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;


namespace WebAPIApplication.Service
{
    public class StudentsLeadService : IStudentsLeadService
    {
        private readonly StudentsLeadDbContext _context;

        public StudentsLeadService(StudentsLeadDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentsLead>> GetAllAsync()
        {
            return await _context.StudentsLeads
                .FromSqlRaw("EXEC GetStudentsLead")
                .ToListAsync();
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
            var result = await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC SaveStudentsLead @FirstName={student.FirstName}, @LastName={student.LastName}, @PhoneNumber={student.PhoneNumber}, @Email={student.Email}, @Profession={student.Profession}, @College={student.College}, @Stream={student.Stream} ,@IdToReturn={student.ID}");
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
