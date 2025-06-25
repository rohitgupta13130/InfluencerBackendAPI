using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _repository;

        public OrdersService(IOrdersRepository ordersRepository)
        {
            _repository = ordersRepository;
        }

        public async Task<int> AddAsync(Orders orders) => await _repository.AddAsync(orders);
       
        public async Task<int> DeleteAsync(int id) => await _repository.DeleteAsync(id);

        public async Task<IEnumerable<Orders>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task<Orders> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
       
        public async Task<int> UpdateAsync(Orders orders) => await _repository.UpdateAsync(orders);
       
    }
}
