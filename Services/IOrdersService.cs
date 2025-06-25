using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public interface IOrdersService
    {
      
        Task<IEnumerable<Orders>> GetAllAsync();
        Task<Orders> GetByIdAsync(int id);
        Task<int> AddAsync(Orders orders);
        Task<int> UpdateAsync(Orders orders);
        Task<int> DeleteAsync(int id);
    }
}
