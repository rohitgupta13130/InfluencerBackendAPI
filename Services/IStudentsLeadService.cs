using InternifyWebAPI.Models;

namespace WebAPIApplication.Service
{
    public interface IStudentsLeadService
    {
        Task<List<StudentsLead>> GetLeadsAsync();
        Task<StudentsLead> GetLeadAsync(int id);
        Task<int> CreateLeadAsync(StudentsLead lead);
        Task<int> UpdateLeadAsync(StudentsLead lead);
        Task<int> DeleteLeadAsync(int id);
    }

}
