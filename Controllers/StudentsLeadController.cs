using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using WebAPIApplication.Service;

namespace WebAPIApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsLeadController : ControllerBase
    {
        private readonly IStudentsLeadService _service;

        public StudentsLeadController(IStudentsLeadService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentsLead student)
        {
            var result = await _service.AddAsync(student);
            if (result > 0)
                return Ok();
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentsLead student)
        {
            if (id != student.ID)
                return BadRequest();

            var result = await _service.UpdateAsync(student);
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
