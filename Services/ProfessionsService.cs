using InternifyWebAPI.Models;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;

namespace InternifyWebAPI.Services
{
    public class ProfessionsService : IProfessionsService
    {
        private readonly IProfessionRepository _repository;

        public ProfessionsService(IProfessionRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> AddAsync(Professions professions)  => await _repository.AddAsync(professions);
        public async  Task<int> DeleteAsync(int id) => await _repository.DeleteAsync(id);
        public async  Task<IEnumerable<Professions>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<Professions> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
        public async Task<int> UpdateAsync(Professions professions) => await _repository.UpdateAsync(professions);

    }

}
