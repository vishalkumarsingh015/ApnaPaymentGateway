using System.ComponentModel.DataAnnotations;

namespace ApnaPaymentGateway.ViewModels
{
    public class CreatePaymentRequest
    {
        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        public string CustomerPhone { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal Amount { get; set; }
    }
}