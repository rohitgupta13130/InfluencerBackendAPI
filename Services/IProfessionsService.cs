using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public interface IProfessionsService
    {
      
        Task<IEnumerable<Professions>> GetAllAsync();
        Task<Professions> GetByIdAsync(int id);
        Task<int> AddAsync(Professions professions);
        Task<int> UpdateAsync(Professions professions);
        Task<int> DeleteAsync(int id);
    }
}
