using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPIApplication.Service;

namespace WebAPIApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsLeadController : ControllerBase
    {
        private IConfiguration _config;
        private readonly IStudentsLeadService _service;
        private readonly ILogService _logService;

        public StudentsLeadController(IStudentsLeadService service, IConfiguration configuration)
        {
            _service = service;
            _config = configuration;

        public StudentsLeadController(IStudentsLeadService service ,ILogService logService)
        {
            _service = service;
            _logService = logService;

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var students = await _service.GetLeadsAsync();
            return Ok(students);

            try
            {
                var students = await _service.GetAllAsync();
                return Ok(students);
            }
            catch (Exception ex)
            {
                await _logService.SaveLogs(
                    
                    "GetAll",
                    nameof(StudentsLead),
                    "StudentsLeadController",
                    ex.Message,
                    DateTime.Now
                );
                return StatusCode(500, "An error occurred while retrieving student leads.");
            }

        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetLeadAsync(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentsLead student)
        {
            var result = await _service.CreateLeadAsync(student);

            string api = "http://localhost:3000/users/profile";

            HttpClient client = new HttpClient();

            var response = client.GetAsync(api).Result;

            if(response == null)
                return NotFound();
            else

            if (result > 0)
                return Ok();
            return BadRequest();
         }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentsLead student)
        {
            if (id != student.Id)
                return BadRequest();

            var result = await _service.UpdateLeadAsync(student);
            if (result > 0)
                return Ok();
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteLeadAsync(id);
            if (result > 0)
                return Ok();
            return NotFound();
        }
    }

}
