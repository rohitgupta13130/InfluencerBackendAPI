using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public class OrderStatusService : IOrderStatusService
    {
        private readonly IOrderStatusRepository _repository;

        public OrderStatusService(IOrderStatusRepository repository)
        {
        
            _repository = repository;
        }
        public async Task<int> AddAsync(OrderStatus orderStatus) => await _repository.AddAsync(orderStatus);
        public async Task<int> DeleteAsync(int id) => await _repository.DeleteAsync(id);
        public async Task<IEnumerable<OrderStatus>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<OrderStatus> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
        public async Task<int> UpdateAsync(OrderStatus orderStatus) => await _repository.UpdateAsync(orderStatus);
       
    }
}
