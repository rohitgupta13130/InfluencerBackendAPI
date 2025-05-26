
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Services
{
    public class LogService : ILogService
    {
        private readonly StudentsLeadDbContext _context;

        public LogService(StudentsLeadDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveLogs( string methodName, string className, string folderName, string errorMessage, DateTime createdDate , int logsIdToReturn=0)
        {
            int result = 0;

            
                result = await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Internify.savelog 
           
                @MethodName={methodName}, 
                @ClassName={className}, 
                @FolderName={folderName}, 
                @ErrorMessage={errorMessage}, 
                @CreatedDate={createdDate},
                @LogsIdToReturn={logsIdToReturn}
               
                  ");

              

            return result;
        }

    }
}
