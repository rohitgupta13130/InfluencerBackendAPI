namespace InternifyWebAPI.Models
{
    public interface IOrderStatusRepository
    {
        Task<OrderStatus> GetByIdAsync(int id);
        Task<List<OrderStatus>> GetAllAsync();
        Task<int> AddAsync(OrderStatus orderStatus);
        Task<int> UpdateAsync(OrderStatus orderStatus);
        Task<int> DeleteAsync(int id);
    }
}
