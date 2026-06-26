using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace CountryCrud.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private const string KeyId = "rzp_test_T5pjpgQNPRC1Ce";
        private const string KeySecret = "KX6ssYWUswMQxoWzr52UnwyN";
        private readonly HttpClient _httpClient;

        public PaymentController()
        {
            _httpClient = new HttpClient();
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
        {
            var authHeaderValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{KeyId}:{KeySecret}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeaderValue);

            var payload = new
            {
                amount = request.Amount * 100,
                currency = "INR",
                receipt = $"receipt_country_{request.CountryId}"
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://api.razorpay.com/v1/orders", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { message = "Failed to create order on Razorpay", details = errorMsg });
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);
            var orderId = doc.RootElement.GetProperty("id").GetString();

            return Ok(new { orderId = orderId });
        }




        [HttpPost("verify")]
        public IActionResult VerifyPayment([FromBody] PaymentVerificationRequest request)
        {
            var data = request.OrderId + "|" + request.PaymentId;
            var keyBytes = Encoding.UTF8.GetBytes(KeySecret);
            var dataBytes = Encoding.UTF8.GetBytes(data);

            using var hmac = new HMACSHA256(keyBytes);
            var hashBytes = hmac.ComputeHash(dataBytes);


            var generatedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            if (generatedSignature == request.Signature)
            {
                return Ok(new { success = true, message = "Payment verified successfully" });
            }

            return BadRequest(new { success = false, message = "Signature verification failed" });
        }
    }

















   
    public class OrderRequest
    {
        public int CountryId { get; set; }
        public int Amount { get; set; }
    }

    public class PaymentVerificationRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }
}
