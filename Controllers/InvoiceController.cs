using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        public InvoiceController() { }

        [HttpGet]
        public async Task<IActionResult> GenerateInvoice()
        {
            using HttpClient client = new HttpClient();

            var url = "https://anyapi.io/api/v1/invoice/generate" +
                      "?date=2024-06-17" +
                      "&number=SOME_STRING_VALUE" +
                      "&from=AnyAPI" +
                      "&from_address=SOME_STRING_VALUE" +
                      "&to=Acme%2C%20Corp" +
                      "&ship_to=SOME_STRING_VALUE" +
                      "&name=USB" +
                      "&unit_cost=50" +
                      "&quantity=2" +
                      "&logo=https%3A%2F%2Fanyapi.io%2Fassets%2Flogo.png" +
                      "&currency=SOME_STRING_VALUE" +
                      "&due_date=2020-09-17" +
                      "&tax=8" +
                      "&amount_paid=10" +
                      "&locale=en-us" +
                      "&notes=SOME_STRING_VALUE" +
                      "&apiKey=b2h6evv009jtfh8e5gsd9116a7rutck5mjpr709igs304k4uupqo";

            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                // Check if it's a PDF file
                if (response.Content.Headers.ContentType?.MediaType == "application/pdf")
                {
                    byte[] pdfBytes = await response.Content.ReadAsByteArrayAsync();
                    return File(pdfBytes, "application/pdf", "invoice.pdf");
                }

                // If JSON or other format
                string responseBody = await response.Content.ReadAsStringAsync();
                return Ok(responseBody);
            }
            catch (HttpRequestException e)
            {
                return StatusCode(500, $"Request error: {e.Message}");
            }
        }

    }
}
