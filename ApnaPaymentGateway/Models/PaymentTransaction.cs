using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApnaPaymentGateway.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }

        [Required]
        public string OrderId { get; set; } = string.Empty;

        public string? RazorpayPaymentId { get; set; }

        public string? RazorpaySignature { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]   // 🔥 FIX
        public decimal Amount { get; set; }

        [Required]
        public string Currency { get; set; } = "INR";

        [Required]
        public string Status { get; set; } = "Created";

        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now; /*UtcNow*/
        public DateTime? PaidAt { get; set; }

       
 
    }
}