using System.ComponentModel.DataAnnotations;

namespace DienMayStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        public string PhoneNumber { get; set; } = "";

        [Required]
        public string ShippingAddress { get; set; } = "";

        public string? Note { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = "";

        public string OrderStatus { get; set; } = "Chờ xác nhận";

        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}