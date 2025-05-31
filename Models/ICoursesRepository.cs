namespace InternifyWebAPI.Models
{
    public interface ICoursesRepository
    {
        Task<Courses> GetByIdAsync(int id);
        Task<List<Courses>> GetAllAsync();
        Task<int> AddAsync(Courses courses);
        Task<int> UpdateAsync(Courses courses);
        Task<int> DeleteAsync(int id);
    }
}
