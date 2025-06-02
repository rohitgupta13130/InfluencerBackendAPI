using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionsController : ControllerBase
    {
        private readonly IProfessionsService _service;
        private readonly ILogService _logService;
        private readonly IConfiguration _configuration;

        public ProfessionsController(IProfessionsService professions, ILogService logService, IConfiguration configuration)
        {
            _service = professions;
            _logService = logService;
            _configuration = configuration;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var profession = await _service.GetAllAsync();
                return Ok(profession);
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
            var profession = await _service.GetByIdAsync(id);
            if (profession == null)
                return NotFound();
            return Ok(profession);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Professions profession)
        {
            var result = await _service.AddAsync(profession);
            if (result > 0)
                return Ok();
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Professions profession)
        {
            if (id != profession.Id)
                return BadRequest();

            var result = await _service.UpdateAsync(profession);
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
