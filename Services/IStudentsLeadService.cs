using InternifyWebAPI.Models;

namespace WebAPIApplication.Service
{
    public interface IStudentsLeadService
    {
        Task<IEnumerable<StudentsLead>> GetAllAsync();
        Task<StudentsLead> GetByIdAsync(int id);
        Task<int> AddAsync(StudentsLead student);
        Task<int> UpdateAsync(StudentsLead student);
        Task<int> DeleteAsync(int id);
       
    }

}
