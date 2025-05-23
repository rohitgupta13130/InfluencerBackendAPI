using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public interface ILogService
    {
       // Task SaveLogs(int id, string methodName, string className, string folderName, string errorMessage, DateTime createdDate);
        Task<int> SaveLogs(string methodName, string className, string folderName, string errorMessage, DateTime createdDate , int logsIdToReturn =0 );
    }
}
