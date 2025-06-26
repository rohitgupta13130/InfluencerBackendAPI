using InternifyWebAPI.Models;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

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
            Log.Information("Create method called in CoursesController");
            try
            {
                var result = await _service.AddAsync(courses);
                if (result > 0)
                {
                    Log.Information("Course created successfull");
                    return Ok();
                }
                Log.Warning("Failed to create course");   
                return BadRequest();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Create method");
             //   await _logService.SaveLogs("Create", nameof(Courses), "CoursesController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while creating the course.");
            }
           
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Log.Information("GetAll method called in CoursesController");
            try
            {
                var courses = await _service.GetAllAsync();
                Log.Information("Retrieved all courses successfully");
                return Ok(courses);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in GetAll method");
                await _logService.SaveLogs("GetAll", nameof(Courses), "CoursesController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while retrieving student leads.");
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Log.Information("GetById method called in CoursesController with ID: {Id}", id);

            try
            {
                var courses = await _service.GetByIdAsync(id);
                if (courses == null)
                {
                    Log.Warning("Course not found with ID: {Id}", id);
                    return NotFound();
                }
                Log.Information("Course retrieved successfully with ID: {Id}", id);   
                return Ok(courses);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in GetById method for ID: {Id}", id);
                await _logService.SaveLogs("GetById", nameof(Courses), "CoursesController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while retrieving the course. ");
            }

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Courses courses)
        {
            Log.Information("Update method called in CoursesController with ID: {Id}", id);

            if (id != courses.Id)
            {
                Log.Warning("Mismatched course ID in Update request. URL ID: {Id}, Body ID: {BodyId}", id, courses.Id);
                return BadRequest();
            }
            try
            {
                var result = await _service.UpdateAsync(courses);
                if (result > 0)
                {
                    Log.Information("Course updated successfully with ID: {Id}", id);
                    return Ok();
                }
                Log.Warning("Course not found for update with ID: {Id}", id);   
                return NotFound();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Update method for ID: {Id}", id);
                await _logService.SaveLogs("Update",nameof(Courses),"CoursesController",ex.Message,DateTime.Now);
                return StatusCode(500, "An error occurred while updating the course");

            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Log.Information("Delete method called in CoursesController with ID: {Id}", id);
            try
            {
                var result = await _service.DeleteAsync(id);
                if (result > 0)
                {
                    Log.Information("Course deleted successfully with ID: {Id}", id);
                    return Ok();
                }
                Log.Warning("Course not found for deletion with ID: {Id}", id);    
                return NotFound();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Delete method for ID: {Id}", id);
                await _logService.SaveLogs("Delete", nameof(Courses), "CoursesController", ex.Message, DateTime.Now);
                return StatusCode(500, "An error occurred while deleting the course. ");
            }
           
        }
    }
}
