using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPIApplication.Service;
using Serilog;

namespace WebAPIApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsLeadController : ControllerBase
    {
        private IConfiguration _config;
        private readonly IStudentsLeadService _service;
        private readonly ILogService _logService;

        public StudentsLeadController(IStudentsLeadService service, IConfiguration configuration, ILogService logService)
        {
            _service = service;
            _config = configuration;
            _logService = logService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Log.Information("StudentsLeadController - GetAll method called");
            try
            {
                var students = await _service.GetLeadsAsync();
                Log.Information("StudentsLeadController - GetAll retrieved {Count} records", students.Count());
                return Ok(students);
            }
            catch (Exception ex)
            {
                Log.Error("Error in GetAll: {Error}", ex.Message);
                await _logService.SaveLogs("GetAll", nameof(StudentsLead), "StudentsLeadController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while retrieving student leads.");
            }
        }

        


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Log.Information("StudentsLeadController - GetById method called with id: {Id}", id);
            var student = await _service.GetLeadAsync(id);
            if (student == null)
            {
                Log.Warning("StudentsLeadController - GetById: No record found with id {Id}", id);
                return NotFound();
            }
            Log.Information("StudentsLeadController - GetById successful for id: {Id}", id);
            return Ok(student);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentsLead student)
        {
            Log.Information("StudentsLeadController - Create method called");
            try
            {
                var result = await _service.CreateLeadAsync(student);

                string api = "http://localhost:3000/users/profile";

                HttpClient client = new HttpClient();

                var response = client.GetAsync(api).Result;

                if (response == null)
                {
                    Log.Warning("StudentsLeadController - Create: External API response was null");
                    return NotFound();
                }
                else

                if (result > 0)
                {
                    Log.Information("StudentsLeadController - Create successful");
                    return Ok();
                }
                Log.Warning("StudentsLeadController - Create failed");
                return BadRequest();

            }
            catch (Exception ex)
            {
                Log.Error("StudentsLeadController - Create encountered an error: {Error}", ex.Message);
                await _logService.SaveLogs("Create", nameof(StudentsLead), "StudentsLeadController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while creating student lead.");
            }
          
         }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentsLead student)
        {
            Log.Information("StudentsLeadController - Update method called for id: {Id}", id);
            if (id != student.Id)
            {
                Log.Warning("StudentsLeadController - Update failed: id mismatch (id: {Id}, student.Id: {StudentId})", id, student.Id);
                return BadRequest();
            }
                

            var result = await _service.UpdateLeadAsync(student);
            if (result > 0)
            {
                Log.Information("StudentsLeadController - Update successful for id: {Id}", id);
                return Ok();
            }
            Log.Warning("StudentsLeadController - Update failed: No record found with id: {Id}", id);
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Log.Information("StudentsLeadController - Delete method called for id: {Id}", id);
            var result = await _service.DeleteLeadAsync(id);
            if (result > 0)
            {
                Log.Information("StudentsLeadController - Delete successful for id: {Id}", id);
                return Ok();
            }
            Log.Warning("StudentsLeadController - Delete failed: No record found with id: {Id}", id);
            return NotFound();
        }
    }

}
