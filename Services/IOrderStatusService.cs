using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public interface IOrderStatusService
    {
        Task<IEnumerable<OrderStatus>> GetAllAsync();
        Task<OrderStatus> GetByIdAsync(int id);
        Task<int> AddAsync(OrderStatus orderStatus);
        Task<int> UpdateAsync(OrderStatus orderStatus);
        Task<int> DeleteAsync(int id);
    }
}
