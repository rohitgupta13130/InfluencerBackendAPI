namespace InternifyWebAPI.Models
{
    public interface IStudentLeadRepository
    {
        Task<StudentsLead> GetByIdAsync(int id);
        Task<List<StudentsLead>> GetAllAsync();
        Task<int> AddAsync(StudentsLead studentLead);
        Task<int> UpdateAsync(StudentsLead studentLead);
        Task<int> DeleteAsync(int id);
    }
}
