using System.Data;
using InternifyWebAPI.Models;
using InternifyWebAPI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebAPIApplication.Data;


namespace WebAPIApplication.Service
{
    public class StudentsLeadService : IStudentsLeadService
    {
        private readonly IStudentLeadRepository _repository;

        public StudentsLeadService(IStudentLeadRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentsLead>> GetLeadsAsync() => await _repository.GetAllAsync();
        public async Task<StudentsLead> GetLeadAsync(int id) => await _repository.GetByIdAsync(id);
        public async Task<int> CreateLeadAsync(StudentsLead lead) => await _repository.AddAsync(lead);
        public async Task<int> UpdateLeadAsync(StudentsLead lead) => await _repository.UpdateAsync(lead);
        public async Task<int> DeleteLeadAsync(int id) => await _repository.DeleteAsync(id);
    }
}
