namespace InternifyWebAPI.Models
{
    public interface IOrdersRepository
    {
        
        Task<Orders> GetByIdAsync(int id);
        Task<List<Orders>> GetAllAsync();
        Task<int> AddAsync(Orders orders);
        Task<int> UpdateAsync(Orders orders);
        Task<int> DeleteAsync(int id);
    }
}
