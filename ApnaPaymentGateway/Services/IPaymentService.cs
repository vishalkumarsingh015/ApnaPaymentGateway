using ApnaPaymentGateway.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApnaPaymentGateway.Services
{
    public interface IPaymentService
    {
        Task<RazorpayOrderResponse?> CreateOrderAsync(decimal amount, string receipt);
        bool VerifySignature(string orderId, string paymentId, string signature);
    }
}
