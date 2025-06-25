using InternifyWebAPI.Models;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _service;

        public OrdersController(IOrdersService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Orders orders)
        {
            Log.Information("Create method called in OrdersController");

            if (!ModelState.IsValid)
            {
                Log.Warning("Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.AddAsync(orders);
                if (result > 0)
                {
                    Log.Information("Orders created successfull");
                    return Ok();
                }
                Log.Warning("Failed to create orders");
                return BadRequest();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Create method");

                return StatusCode(500, "An error occurred while creating the orders.");
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Log.Information("GetAll method called in OrdersController");
            try
            {
                var courses = await _service.GetAllAsync();
                Log.Information("Retrieved all Orders successfully");
                return Ok(courses);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in GetAll method");

                return StatusCode(500, "An error occurred while retrieving orders.");
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Log.Information("GetById method called in OrdersController with ID: {Id}", id);

            try
            {
                var orders = await _service.GetByIdAsync(id);
                if (orders == null)
                {
                    Log.Warning("Orders not found with ID: {Id}", id);
                    return NotFound();
                }
                Log.Information("Orders retrieved successfully with ID: {Id}", id);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in GetById method for ID: {Id}", id); 
                return StatusCode(500, "An error occurred while retrieving the orders. ");
            }

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Orders orders)
        {
            Log.Information("Update method called in OrdersController with ID: {Id}", id);

            if (id != orders.Id)
            {
                Log.Warning("Mismatched orders ID in Update request. URL ID: {Id}, Body ID: {BodyId}", id, orders.Id);
                return BadRequest();
            }
            try
            {
                var result = await _service.UpdateAsync(orders);
                if (result > 0)
                {
                    Log.Information("Orders updated successfully with ID: {Id}", id);
                    return Ok();
                }
                Log.Warning("Orders not found for update with ID: {Id}", id);
                return NotFound();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Update method for ID: {Id}", id);
                return StatusCode(500, "An error occurred while updating the orders");

            }

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Log.Information("Delete method called in OrdersController with ID: {Id}", id);
            try
            {
                var result = await _service.DeleteAsync(id);
                if (result > 0)
                {
                    Log.Information("Orders deleted successfully with ID: {Id}", id);
                    return Ok();
                }
                Log.Warning("Orders not found for deletion with ID: {Id}", id);
                return NotFound();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Delete method for ID: {Id}", id);              
                return StatusCode(500, "An error occurred while deleting the orders. ");
            }

        }

    }
}
