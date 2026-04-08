using ApnaPaymentGateway.Services;
using ApnaPaymentGateway.ViewModels;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;


namespace ApnaPaymentGateway.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly RazorpaySettings _settings;

        public PaymentService(HttpClient httpClient, IOptions<RazorpaySettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<RazorpayOrderResponse?> CreateOrderAsync(decimal amount, string receipt)
        {
            var authToken = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{_settings.KeyId}:{_settings.KeySecret}")
            );

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", authToken);

            var payload = new
            {
                amount = (int)(amount * 100),
                currency = _settings.Currency,
                receipt = receipt
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.razorpay.com/v1/orders", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseString = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<RazorpayOrderResponse>(responseString);
        }

        public bool VerifySignature(string orderId, string paymentId, string signature)
        {
            var payload = $"{orderId}|{paymentId}";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.KeySecret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

            return generatedSignature == signature;
        }
    }
}