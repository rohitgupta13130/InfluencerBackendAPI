using InternifyWebAPI.Models;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Services
{
    public class ProfessionsService : IProfessionsService
    {
        private readonly StudentsLeadDbContext _context;
        private readonly ILogService logService;

        public ProfessionsService(StudentsLeadDbContext context, ILogService logService)
        {
            _context = context;
            this.logService = logService;
        }

        public async Task<int> AddAsync(Professions professions)
        {
            int result = 0;

            try
            {
                result = await _context.Database.ExecuteSqlInterpolatedAsync(
               $@"EXEC Internify.SaveProfession 
               @ProfessionName={professions.ProfessionName} ,
               @IdToReturn={professions.Id}
              ");
            }
            catch (Exception ex)
            {
                await logService.SaveLogs(
                    "AddAsync",
                    nameof(Professions),
                    "ProfessionService",
                    ex.Message,
                    DateTime.Now
                );
            }

            return result;
        }


        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Professions>> GetAllAsync()
        {
            try
            {
                var professions = await _context.Professions
                    .FromSqlRaw("EXEC Internify.GetProfession")
                    .ToListAsync();

                return professions;
            }
            catch (Exception ex)
            {
                await logService.SaveLogs(
                    "GetAllAsync",
                    nameof(Professions),
                    "StudentsLeadService",
                    ex.Message,
                    DateTime.Now
                );

                return Enumerable.Empty<Professions>();
            }
        }


        public async Task<Professions> GetByIdAsync(int id)
        {
            var result = await _context.Professions
                .FromSqlInterpolated($"EXEC Internify.GetProfession @Id={id}")
                .ToListAsync();

            return result.FirstOrDefault();
        }



        public Task<int> UpdateAsync(Professions professions)
        {
            throw new NotImplementedException();
        }
    }
}
