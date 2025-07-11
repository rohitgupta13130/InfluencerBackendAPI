using InternifyWebAPI.Models;
using InternifyWebAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusController : ControllerBase
    {
        private readonly IOrderStatusService _service;

        public OrderStatusController(IOrderStatusService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderStatus orderStatus)
        {
            Log.Information("Create method called in OrderStatusController");


            try
            {
                var result = await _service.AddAsync(orderStatus);
                if (result > 0)
                {
                    Log.Information("OrderStatus created successfull");
                    return Ok();
                }
                Log.Warning("Failed to create orders");
                return BadRequest();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Create method");

                return StatusCode(500, "An error occurred while creating the orderStatus.");
            }

        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Log.Information("GetAll method called in OrderStatusController");
            try
            {
                var courses = await _service.GetAllAsync();
                Log.Information("Retrieved all OrderStatus successfully");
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
            Log.Information("GetById method called in OrderStatusController with ID: {Id}", id);

            try
            {
                var orders = await _service.GetByIdAsync(id);
                if (orders == null)
                {
                    Log.Warning("OrderStatus not found with ID: {Id}", id);
                    return NotFound();
                }
                Log.Information("OrderStatus retrieved successfully with ID: {Id}", id);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in GetById method for ID: {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the orderStatus. ");
            }

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderStatus orderStatus)
        {
            Log.Information("Update method called in OrderStatusController with ID: {Id}", id);

            if (id != orderStatus.Id)
            {
                Log.Warning("Mismatched orderStatus ID in Update request. URL ID: {Id}, Body ID: {BodyId}", id, orderStatus.Id);
                return BadRequest();
            }
            try
            {
                var result = await _service.UpdateAsync(orderStatus);
                if (result > 0)
                {
                    Log.Information("OrderStatus updated successfully with ID: {Id}", id);
                    return Ok();
                }
                Log.Warning("OrderStatus not found for update with ID: {Id}", id);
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
            Log.Information("Delete method called in OrderStatusController with ID: {Id}", id);
            try
            {
                var result = await _service.DeleteAsync(id);
                if (result > 0)
                {
                    Log.Information("OrderStatus deleted successfully with ID: {Id}", id);
                    return Ok();
                }
                Log.Warning("OrderStatus not found for deletion with ID: {Id}", id);
                return NotFound();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception occurred in Delete method for ID: {Id}", id);
                return StatusCode(500, "An error occurred while deleting the orderStatus. ");
            }

        }

    }
}
