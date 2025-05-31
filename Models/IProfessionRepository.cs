namespace InternifyWebAPI.Models
{
    public interface IProfessionRepository
    {
        Task<Professions> GetByIdAsync(int id);
        Task<List<Professions>> GetAllAsync();
        Task<int> AddAsync(Professions professions);
        Task<int> UpdateAsync(Professions professions);
        Task<int> DeleteAsync(int id);
    }
}
