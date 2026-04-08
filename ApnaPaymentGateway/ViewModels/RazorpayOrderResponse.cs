namespace ApnaPaymentGateway.ViewModels
{
    public class RazorpayOrderResponse
    {
        public string id { get; set; } = string.Empty;
        public string entity { get; set; } = string.Empty;
        public int amount { get; set; }
        public int amount_paid { get; set; }
        public int amount_due { get; set; }
        public string currency { get; set; } = string.Empty;
        public string receipt { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
    }
}