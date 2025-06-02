using InternifyWebAPI.Models;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICoursesService _service;
        private readonly ILogService _logService;
        private readonly IConfiguration _configuration;

        public CoursesController(ICoursesService service, ILogService logService, IConfiguration configuration)
        {
            _service = service;
            _logService = logService;
            _configuration = configuration;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Courses courses)
        {
            var result = await _service.AddAsync(courses);
            if (result > 0)
                return Ok();
            return BadRequest();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            try
            {
                var courses = await _service.GetAllAsync();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                await _logService.SaveLogs(

                    "GetAll",
                    nameof(Professions),
                    "ProfessionsController",
                    ex.Message,
                    DateTime.Now
                );
                return StatusCode(500, "An error occurred while retrieving student leads.");
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var courses = await _service.GetByIdAsync(id);
            if (courses == null)
                return NotFound();
            return Ok(courses);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Courses courses)
        {
            if (id != courses.Id)
                return BadRequest();

            var result = await _service.UpdateAsync(courses);
            if (result > 0)
                return Ok();
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result > 0)
                return Ok();
            return NotFound();
        }
    }
}
