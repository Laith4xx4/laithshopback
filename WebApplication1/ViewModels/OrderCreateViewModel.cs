namespace WebApplication1.ViewModels
{
    public class OrderCreateViewModel
    {
        public int UserId { get; set; }
        public string OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string ShippingAddress { get; set; }
        public string BillingAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string Notes { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public List<PaymentCreateViewModel> Payments { get; set; } = new List<PaymentCreateViewModel>();
        public List<OrderDetailCreateViewModel> OrderDetails { get; set; } = new List<OrderDetailCreateViewModel>();
    }
}
