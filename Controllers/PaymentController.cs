using InternifyWebAPI.Data;
using InternifyWebAPI.DTOs;
using InternifyWebAPI.Enum;
using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class PaymentController : ControllerBase
    {
        private readonly IOrdersRepository _ordersRepository;
        private readonly IOrderStatusRepository _orderStatusRepository;
        private readonly IStudentLeadRepository _studentLeadRepository;

        public PaymentController(IOrdersRepository ordersRepository , IOrderStatusRepository orderStatusRepository , IStudentLeadRepository studentLeadRepository)
        {
            _ordersRepository = ordersRepository;
            _orderStatusRepository = orderStatusRepository;
            _studentLeadRepository = studentLeadRepository;
        }

        /// <summary>
        /// PhonePe Order Status Callback / Polling API
       
        [HttpPost("phonepe/status")]
        public async Task<IActionResult> PhonePeOrderStatus(
        [FromBody] PhonePeOrderStatusResponse response,
        [FromQuery] int studentLeadId,
        [FromQuery] int planName
        )
        {
            if (response == null)
                return BadRequest("Invalid PhonePe response");

            //  Validate StudentLead
            //var studentLead = await _studentLeadRepository.GetByIdAsync(studentLeadId);
            //if (studentLead == null)
            //    return NotFound("StudentLead not found");


            //  Save into Orders table
            var order = new Orders
            {
                StudentLeadId = studentLeadId,
                PaymentStatus = response.State,
                TransactionId = response.OrderId,
                //ChoosedPlan = studentLead.ChossedPlan.ToString()
                ChoosedPlan = (PlanType)Convert.ToInt32(planName)

            };

            await _ordersRepository.AddAsync(order);

            //  Save into OrderStatus table
            var orderStatus = new OrderStatus
            {
            
                State = response.State,
                TransactionId = response.OrderId,
                Amount = response.Amount
            };

            await _orderStatusRepository.AddAsync(orderStatus);

            //  Business Response
            return Ok(new
            {
                message = "Payment status processed successfully",
                orderId = response.OrderId,
                paymentStatus = response.State,
                studentLeadId = studentLeadId,
               // choosedPlan = studentLead.ChossedPlan
            });
        }

    }

}
