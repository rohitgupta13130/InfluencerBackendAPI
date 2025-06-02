using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InternifyWebAPI.Services;
using Serilog;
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
            Log.Information("GetAll Method Called");
            try
            {
                var profession = await _service.GetAllAsync();
                Log.Information("GetAll Method Executed Successfully");
                return Ok(profession);
            }
            catch (Exception ex)
            {
                Log.Error("Exception in GetAll : {Message}", ex.Message);
                await _logService.SaveLogs("GetAll", nameof(Professions), "ProfessionsController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while retrieving student leads.");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Log.Information("GetById Method Called with ID: {Id}", id);
            var profession = await _service.GetByIdAsync(id);
            if (profession == null)
            {
                Log.Warning("Profession not found with ID:{Id}", id);
                return NotFound();
            }

            Log.Information("GetById Method Executed Successfully for ID: {Id}", id);
            return Ok(profession);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Professions profession)
        {
            Log.Information("Create Method Called");
            var result = await _service.AddAsync(profession);
            if (result > 0)
            {
                Log.Information("Create Method Executed Successfully");
                return Ok();
            }
            Log.Warning("Create Method Failed to Add Profession");    
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Professions profession)
        {
            Log.Information("Update Method Called with ID: {Id}", id);
            if (id != profession.Id)
            {
                Log.Warning("Update Failed: ID Mismatch {UrlId}, Body: {BodyId})", id, profession.Id);
                return BadRequest();
            }
               

            var result = await _service.UpdateAsync(profession);
            if (result > 0)
            {
                Log.Information("Update Method Executed Successfully for ID: {Id}", id);
                return Ok();
            }
            Log.Warning("Update Failed: Profession Not Found for ID: {Id}", id);   
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Log.Information("Delete Method called with ID: {Id}", id);
            var result = await _service.DeleteAsync(id);
            if (result > 0)
            {
                Log.Information("Delete Method Executed Successfully for ID: {Id}", id);
                return Ok();
            }
            Log.Warning("Delete Failed: Profession Not Found for ID: {Id}", id);   
            return NotFound();
        }
    }
}
