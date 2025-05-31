using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public interface ICoursesService
    {
        Task<IEnumerable<Courses>> GetAllAsync();
        Task<Courses> GetByIdAsync(int id);
        Task<int> AddAsync(Courses courses);
        Task<int> UpdateAsync(Courses courses);
        Task<int> DeleteAsync(int id);
    }
}
