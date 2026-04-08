using ApnaPaymentGateway.Data;
using ApnaPaymentGateway.Models;
using ApnaPaymentGateway.Services;
using ApnaPaymentGateway.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


namespace YourProjectName.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ApplicationDbContext _context;
        private readonly RazorpaySettings _razorpaySettings;

        public PaymentController(
            IPaymentService paymentService,
            ApplicationDbContext context,
            IOptions<RazorpaySettings> razorpaySettings)
        {
            _paymentService = paymentService;
            _context = context;
            _razorpaySettings = razorpaySettings.Value;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CreatePaymentRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(CreatePaymentRequest model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var receipt = "rcpt_" + Guid.NewGuid().ToString("N")[..10];

            var order = await _paymentService.CreateOrderAsync(model.Amount, receipt);

            if (order == null)
            {
                TempData["Error"] = "Order creation failed. Check Razorpay keys.";
                return View("Index", model);
            }

            var transaction = new PaymentTransaction
            {
                OrderId = order.id,
                Amount = model.Amount,
                Currency = order.currency,
                Status = "Created",
                CustomerName = model.CustomerName,
                CustomerEmail = model.CustomerEmail,
                CustomerPhone = model.CustomerPhone,
                Notes = receipt
            };

            _context.PaymentTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            ViewBag.RazorpayKey = _razorpaySettings.KeyId;
            ViewBag.OrderId = order.id;
            ViewBag.Amount = order.amount;
            ViewBag.Currency = order.currency;
            ViewBag.Name = model.CustomerName;
            ViewBag.Email = model.CustomerEmail;
            ViewBag.Phone = model.CustomerPhone;

            return View("Checkout");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(PaymentVerifyRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.razorpay_order_id) ||
                string.IsNullOrWhiteSpace(model.razorpay_payment_id) ||
                string.IsNullOrWhiteSpace(model.razorpay_signature))
            {
                return RedirectToAction("Failed");
            }

            var transaction = await _context.PaymentTransactions
                .FirstOrDefaultAsync(x => x.OrderId == model.razorpay_order_id);

            if (transaction == null)
                return RedirectToAction("Failed");

            var isValid = _paymentService.VerifySignature(
                model.razorpay_order_id,
                model.razorpay_payment_id,
                model.razorpay_signature);

            if (!isValid)
            {
                transaction.Status = "Failed";
                transaction.RazorpayPaymentId = model.razorpay_payment_id;
                transaction.RazorpaySignature = model.razorpay_signature;

                await _context.SaveChangesAsync();
                return RedirectToAction("Failed");
            }

            transaction.Status = "Paid";
            transaction.RazorpayPaymentId = model.razorpay_payment_id;
            transaction.RazorpaySignature = model.razorpay_signature;
            transaction.PaidAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Success", new { orderId = transaction.OrderId });
        }

        [HttpGet]
        public async Task<IActionResult> Success(string orderId)
        {
            var transaction = await _context.PaymentTransactions
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            return View(transaction);
        }

        [HttpGet]
        public IActionResult Failed()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var payments = await _context.PaymentTransactions
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(payments);
        }
    }
}