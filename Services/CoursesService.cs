using InternifyWebAPI.Models;

namespace InternifyWebAPI.Services
{
    public class CoursesService : ICoursesService
    {
        private readonly ICoursesRepository _repository;

        public CoursesService(ICoursesRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> AddAsync(Courses courses) => await _repository.AddAsync(courses) ;
        public async Task<int> DeleteAsync(int id) => await _repository.DeleteAsync(id);
        public async Task<IEnumerable<Courses>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<Courses> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
        public async Task<int> UpdateAsync(Courses courses)=> await _repository.UpdateAsync( courses);
       
    }
}
